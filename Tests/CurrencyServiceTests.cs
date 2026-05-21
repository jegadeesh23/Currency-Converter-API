using FluentAssertions;
using Moq;
using Xunit;
using CurrencyConverterAPI.Services;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting;

namespace CurrencyConverterApi.Tests;

public class CurrencyServiceTests
{
    [Fact]
    public void Should_Convert_USD_TO_INR()
    {
        var logger =
            new Mock<ILogger<CurrencyService>>();

        var env =
            new Mock<IWebHostEnvironment>();

        env.Setup(x => x.ContentRootPath)
            .Returns(Directory.GetCurrentDirectory());

        File.WriteAllText(
            "exchangeRates.json",
            """
            {
              "USD_TO_INR": 74
            }
            """);

        var service = new CurrencyService(
            logger.Object,
            env.Object);

        var result = service.Convert(
            "USD",
            "INR",
            10);

        result.ConvertedAmount.Should().Be(740);
    }

    [Fact]
    public void Should_Throw_For_Invalid_Amount()
    {
        var logger =
            new Mock<ILogger<CurrencyService>>();

        var env =
            new Mock<IWebHostEnvironment>();

        env.Setup(x => x.ContentRootPath)
            .Returns(Directory.GetCurrentDirectory());

        var service = new CurrencyService(
            logger.Object,
            env.Object);

        Action action = () =>
            service.Convert("USD", "INR", 0);

        action.Should()
            .Throw<ArgumentException>();
    }
}