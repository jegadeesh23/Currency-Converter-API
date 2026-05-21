using CurrencyConverterAPI.Middleware;
using CurrencyConverterAPI.Services;
using CurrencyConverterAPI.Services.Interfaces;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile(
        "exchangeRates.json",
        optional: false,
        reloadOnChange: true);

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.File(
    "Logs/log-.txt",
    rollingInterval: RollingInterval.Day,
    retainedFileCountLimit: 7,
    outputTemplate:
    "{Timestamp:yyyy-MM-dd HH:mm:ss} " +
    "[{Level:u3}] " +
    "[CorrelationId: {CorrelationId}] " +
    "{Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ICurrencyService, CurrencyService>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    const string headerName = "X-Correlation-ID";

    if (!context.Request.Headers.TryGetValue(
        headerName,
        out var correlationId))
    {
        correlationId = Guid.NewGuid().ToString();
    }

    context.Response.Headers[headerName] =
        correlationId;

    using (Serilog.Context.LogContext.PushProperty(
        "CorrelationId",
        correlationId.ToString()))
    {
        await next();
    }
});

app.UseSerilogRequestLogging();

app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();

app.UseSwaggerUI();

app.MapControllers();

app.Run();