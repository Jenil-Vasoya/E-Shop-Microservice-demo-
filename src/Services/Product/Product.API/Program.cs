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
using Product.Domain.Interfaces;
using Product.Application.Interfaces;
using Product.Application.Services;
using Product.Infrastructure.Data;
using Product.Infrastructure.Repositories;
using Product.Infrastructure.Messaging;
using MassTransit;
using Product.API.Middleware;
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

// Configure Kestrel to support HTTP/1 on port 5002 (Web API) and HTTP/2 on port 5012 (gRPC)
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5002, listenOptions =>
    {
        listenOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1;
    });
    options.ListenAnyIP(5012, listenOptions =>
    {
        listenOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2;
    });
});

// Configure Serilog
var logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "logs");
if (!Directory.Exists(logDirectory))
{
    Directory.CreateDirectory(logDirectory);
}
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.WithProperty("Application", "ProductService")
    .WriteTo.Console()
    .WriteTo.File(Path.Combine(logDirectory, "product_log.txt"), rollingInterval: RollingInterval.Day)
	.WriteTo.Seq(Environment.GetEnvironmentVariable("SeqSettings__ServerUrl") ?? "http://localhost:5341")
    .CreateLogger();

builder.Host.UseSerilog();

// Add gRPC Services
builder.Services.AddGrpc();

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

// Configure Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection string not found.");
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseNpgsql(connectionString, o => o.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(30), errorCodesToAdd: null)));

// Add Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// Add Services
builder.Services.AddScoped<Product.Application.Interfaces.IProductService, Product.Application.Services.ProductService>();
builder.Services.AddScoped<Product.Application.Interfaces.ICategoryService, Product.Application.Services.CategoryService>();

// Add MassTransit
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitUri = builder.Configuration["RabbitMQ:Uri"] ?? "amqp://guest:guest@localhost:5672";
        cfg.Host(new Uri(rabbitUri));
    });
});

builder.Services.AddScoped<IEventPublisher, MassTransitEventPublisher>();

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(IProductService).Assembly);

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
    options.AddPolicy(Product.Domain.Constants.AuthPolicies.RequireAdminRole, 
        policy => policy.RequireRole(Product.Domain.Constants.Roles.Admin));
});

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Product Service API", Version = "v1" });
    
    // Add Bearer Token authentication to Swagger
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

    // Set XML comments path
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString, name: "catalog-db")
    .AddRabbitMQ(setup =>
    {
        var rabbitUri = builder.Configuration["RabbitMQ:Uri"] ?? "amqp://guest:guest@localhost:5672";
        setup.ConnectionUri = new Uri(rabbitUri);
    }, name: "catalog-rabbitmq");

var app = builder.Build();

// Global exception handling
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.UseMiddleware<GatewayOnlyMiddleware>();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Service API v1");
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
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Service API v1");
        c.RoutePrefix = "swagger";
        c.EnableTryItOutByDefault();
        c.DisplayRequestDuration();
    });
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGrpcService<Product.API.Services.ProductGrpcService>();

// Health checks
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = _ => true
});

app.MapPrometheusScrapingEndpoint();

app.Run();
