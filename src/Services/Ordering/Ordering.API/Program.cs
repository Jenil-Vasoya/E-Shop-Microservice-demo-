using ShopEasy.Shared.Exceptions;
using System;
using System.IO;
using System.Text;
using System.Reflection;
using System.Linq;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Ordering.Domain.Interfaces;
using Ordering.Application.Interfaces;
using Ordering.Application.Services;
using Ordering.Infrastructure.Data;
using Ordering.Infrastructure.Repositories;
using Ordering.Infrastructure.Messaging;
using Ordering.Infrastructure.Grpc;
using Ordering.Infrastructure.Consumers;
using MassTransit;
using Ordering.API.Middleware;
using Polly;
using OpenTelemetry.Metrics;

// Load .env file variables into environment
var envDirectory = new DirectoryInfo(Directory.GetCurrentDirectory());
while (envDirectory != null && !File.Exists(Path.Combine(envDirectory.FullName, ".env")))
{
    envDirectory = envDirectory.Parent;
}
if (envDirectory != null)
{
    foreach (var line in File.ReadAllLines(Path.Combine(envDirectory.FullName, ".env")))
    {
        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
        var parts = line.Split('=', 2);
        if (parts.Length == 2)
        {
            Environment.SetEnvironmentVariable(parts[0].Trim(), parts[1].Trim());
        }
    }
}

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
var logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "logs");
if (!Directory.Exists(logDirectory))
{
    Directory.CreateDirectory(logDirectory);
}
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.WithProperty("Application", "OrderingService")
    .WriteTo.Console()
    .WriteTo.File(Path.Combine(logDirectory, "ordering_log.txt"), rollingInterval: RollingInterval.Day)
	.WriteTo.Seq(Environment.GetEnvironmentVariable("SeqSettings__ServerUrl") ?? "http://localhost:5341")
    .CreateLogger();

builder.Host.UseSerilog();

// Add Controllers with Validation Behavior
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value != null && e.Value.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(e => new ValidationErrorField(x.Key, e.ErrorMessage)))
                .ToList();

            throw new AppException("Validation failed", errors);
        };
    });

// Add OpenTelemetry Metrics
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddPrometheusExporter());

// Configure HttpContextAccessor for JWT forwarding
builder.Services.AddHttpContextAccessor();

// Configure Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection string not found.");
builder.Services.AddDbContext<OrderingDbContext>(options =>
    options.UseNpgsql(connectionString, o => o.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(30), errorCodesToAdd: null)));

// Add Repositories
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Add Services
builder.Services.AddScoped<IOrderService, OrderService>();

// Add MassTransit
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PaymentProcessedConsumer>();
    x.AddConsumer<DeliveryStatusUpdatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitUri = builder.Configuration["RabbitMQ:Uri"] ?? "amqp://guest:guest@localhost:5672";
        cfg.Host(new Uri(rabbitUri));

        cfg.ReceiveEndpoint("ordering.queue", e =>
        {
            e.ConfigureConsumer<PaymentProcessedConsumer>(context);
            e.ConfigureConsumer<DeliveryStatusUpdatedConsumer>(context);
        });
    });
});

builder.Services.AddScoped<IEventPublisher, MassTransitEventPublisher>();

// Add gRPC Client for Product Service with Polly resilience
builder.Services.AddGrpcClient<Product.Grpc.ProductGrpc.ProductGrpcClient>(options =>
{
    options.Address = new Uri(builder.Configuration["Services:ProductGrpcUrl"] ?? "http://localhost:5012");
})
.AddTransientHttpErrorPolicy(policy =>
    policy.WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt - 1))))
.AddTransientHttpErrorPolicy(policy =>
    policy.CircuitBreakerAsync(5, TimeSpan.FromSeconds(30)));
builder.Services.AddScoped<IProductClient, ProductClient>();

// Add gRPC Client for Cart Service with Polly resilience
builder.Services.AddGrpcClient<Cart.Grpc.CartGrpc.CartGrpcClient>(options =>
{
    options.Address = new Uri(builder.Configuration["Services:CartGrpcUrl"] ?? "http://localhost:5013");
})
.AddTransientHttpErrorPolicy(policy =>
    policy.WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt - 1))))
.AddTransientHttpErrorPolicy(policy =>
    policy.CircuitBreakerAsync(5, TimeSpan.FromSeconds(30)));
builder.Services.AddScoped<ICartClient, CartClient>();


// Add Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "ShopEasy.Gateway",
        ValidAudience = builder.Configuration["JwtSettings:Audience"] ?? "ShopEasy.Services",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            builder.Configuration["JwtSettings:Secret"] ?? "SuperSecretKeyThatIsAtLeast32CharactersLongAndSecure!!"))
    };
});

// Add Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Ordering.Domain.Constants.AuthPolicies.RequireAdminRole, 
        policy => policy.RequireRole(Ordering.Domain.Constants.Roles.Admin));
});

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Ordering Service API", Version = "v1" });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            Array.Empty<string>()
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString, name: "ordering-db")
    .AddRabbitMQ(setup =>
    {
        var rabbitUri = builder.Configuration["RabbitMQ:Uri"] ?? "amqp://guest:guest@localhost:5672";
        setup.ConnectionUri = new Uri(rabbitUri);
    }, name: "ordering-rabbitmq");

var app = builder.Build();

// Global Exception Handler
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.UseMiddleware<GatewayOnlyMiddleware>();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ordering Service API v1");
        c.RoutePrefix = "swagger";
        c.EnableTryItOutByDefault();
        c.DisplayRequestDuration();
    });
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ordering Service API v1");
        c.RoutePrefix = "swagger";
        c.EnableTryItOutByDefault();
        c.DisplayRequestDuration();
    });
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Health checks
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = _ => true
});

app.MapPrometheusScrapingEndpoint();

app.Run();
