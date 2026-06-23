
using System;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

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
    .Enrich.WithProperty("Application", "GatewayService")
    .WriteTo.Console()
    .WriteTo.File(Path.Combine(logDirectory, "gateway_log.txt"), rollingInterval: RollingInterval.Day)
	.WriteTo.Seq(Environment.GetEnvironmentVariable("SeqSettings__ServerUrl") ?? "http://localhost:5341")
    .CreateLogger();

builder.Host.UseSerilog();

// Add YARP Reverse Proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.Use((context, next) =>
{
    context.Request.Headers["X-Gateway-Secret"] = "ShopEasySecret2026!";
    return next();
});

app.UseRouting();

// Map YARP Reverse Proxy endpoints
app.MapReverseProxy();

app.Run();
