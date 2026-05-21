using CurrencyConverterAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {
        private readonly ICurrencyService _currencyService;

        public CurrencyController(ICurrencyService currencyService)
        {
            _currencyService = currencyService;
        }

        [HttpGet]
        public IActionResult Convert(
            [FromQuery] string sourceCurrency,
            [FromQuery] string targetCurrency,
            [FromQuery] decimal amount)
        {
            var result = _currencyService.Convert(
                sourceCurrency,
                targetCurrency,
                amount);

            return Ok(result);
        }
    }
}
