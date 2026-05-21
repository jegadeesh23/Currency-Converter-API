namespace CurrencyConverterAPI.Models
{
    public class ExchangeRateOptions
    {
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }
}
