using Smartwyre.DeveloperTest.Strategies;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Strategies;

public class FixedRateRebateStrategyTests
{
    [Fact]
    public void IsValid_WhenAllConditionsAreMet_ReturnsTrue()
    {
        // Arrange
        var strategy = new FixedRateRebateStrategy();
        var rebate = new Rebate { Percentage = 10m };
        var product = new Product
        {
            Price = 100m,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };
        var request = new CalculateRebateRequest { Volume = 5m };

        // Act
        var result = strategy.IsValid(rebate, product, request);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValid_WhenPercentageIsZero_ReturnsFalse()
    {
        // Arrange
        var strategy = new FixedRateRebateStrategy();
        var rebate = new Rebate { Percentage = 0m };  // Zero percentage
        var product = new Product
        {
            Price = 100m,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };
        var request = new CalculateRebateRequest { Volume = 5m };

        // Act
        var result = strategy.IsValid(rebate, product, request);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValid_WhenPriceIsZero_ReturnsFalse()
    {
        // Arrange
        var strategy = new FixedRateRebateStrategy();
        var rebate = new Rebate { Percentage = 10m };
        var product = new Product
        {
            Price = 0m,  // Zero price
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };
        var request = new CalculateRebateRequest { Volume = 5m };

        // Act
        var result = strategy.IsValid(rebate, product, request);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CalculateRebate_CalculatesCorrectly()
    {
        // Arrange
        var strategy = new FixedRateRebateStrategy();
        var rebate = new Rebate { Percentage = 10m };
        var product = new Product { Price = 100m };
        var request = new CalculateRebateRequest { Volume = 5m };

        // Act
        // Expected: 100 * 10 * 5 = 5000
        var result = strategy.CalculateRebate(rebate, product, request);

        // Assert
        Assert.Equal(5000m, result);
    }
}