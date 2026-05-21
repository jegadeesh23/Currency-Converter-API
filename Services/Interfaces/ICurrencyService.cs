using CurrencyConverterAPI.Models;

namespace CurrencyConverterAPI.Services.Interfaces
{
    public interface ICurrencyService
    {
        ConvertResponse Convert(
        string sourceCurrency,
        string targetCurrency,
        decimal amount);
    }
}
