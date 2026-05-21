using CurrencyConverterAPI.Exceptions;
using CurrencyConverterAPI.Models;
using CurrencyConverterAPI.Services.Interfaces;
using System.Text.Json;

namespace CurrencyConverterAPI.Services;

public class CurrencyService : ICurrencyService
{
    private readonly ILogger<CurrencyService> _logger;
    private readonly IWebHostEnvironment _environment;

    private static readonly string[] SupportedCurrencies =
    {
        "USD",
        "INR",
        "EUR"
    };

    public CurrencyService(
        ILogger<CurrencyService> logger,
        IWebHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public ConvertResponse Convert(
        string sourceCurrency,
        string targetCurrency,
        decimal amount)
    {
        if (string.IsNullOrWhiteSpace(sourceCurrency))
            throw new ArgumentException(
                "Source currency is required");

        if (string.IsNullOrWhiteSpace(targetCurrency))
            throw new ArgumentException(
                "Target currency is required");

        if (amount <= 0)
            throw new ArgumentException(
                "Amount must be greater than zero");

        sourceCurrency = sourceCurrency.ToUpper();
        targetCurrency = targetCurrency.ToUpper();

        if (!SupportedCurrencies.Contains(sourceCurrency))
        {
            throw new UnsupportedCurrencyException(
                $"Unsupported source currency: {sourceCurrency}");
        }

        if (!SupportedCurrencies.Contains(targetCurrency))
        {
            throw new UnsupportedCurrencyException(
                $"Unsupported target currency: {targetCurrency}");
        }

        if (sourceCurrency == targetCurrency)
        {
            return new ConvertResponse
            {
                ExchangeRate = 1,
                ConvertedAmount = amount
            };
        }

        var rates = LoadRates();

        var key = $"{sourceCurrency}_TO_{targetCurrency}";

        if (!rates.TryGetValue(key, out decimal rate))
        {
            throw new UnsupportedCurrencyException(
                $"Exchange rate not configured for {key}");
        }

        var convertedAmount = amount * rate;

        _logger.LogInformation(
            "Currency converted successfully. Source: {Source}, Target: {Target}, Amount: {Amount}",
            sourceCurrency,
            targetCurrency,
            amount);

        return new ConvertResponse
        {
            ExchangeRate = rate,
            ConvertedAmount = Math.Round(convertedAmount, 2)
        };
    }

    private Dictionary<string, decimal> LoadRates()
    {
        var filePath = Path.Combine(
            _environment.ContentRootPath,
            "exchangeRates.json");

        var json = File.ReadAllText(filePath);

        var rates = JsonSerializer.Deserialize<
            Dictionary<string, decimal>>(json)!;

        foreach (var key in rates.Keys.ToList())
        {
            var envValue =
                Environment.GetEnvironmentVariable(key);

            if (!string.IsNullOrWhiteSpace(envValue)
                && decimal.TryParse(envValue, out decimal envRate))
            {
                rates[key] = envRate;
            }
        }

        return rates;
    }
}