using Smartwyre.DeveloperTest.Strategies;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Strategies;

public class AmountPerUomStrategyTests
{
    [Fact]
    public void IsValid_WhenAllConditionsAreMet_ReturnsTrue()
    {
        // Arrange
        var strategy = new AmountPerUomStrategy();
        var rebate = new Rebate { Amount = 10m };
        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.AmountPerUom
        };
        var request = new CalculateRebateRequest { Volume = 5m };

        // Act
        var result = strategy.IsValid(rebate, product, request);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValid_WhenAmountIsZero_ReturnsFalse()
    {
        // Arrange
        var strategy = new AmountPerUomStrategy();
        var rebate = new Rebate { Amount = 0m };  // Zero amount
        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.AmountPerUom
        };
        var request = new CalculateRebateRequest { Volume = 5m };

        // Act
        var result = strategy.IsValid(rebate, product, request);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValid_WhenVolumeIsZero_ReturnsFalse()
    {
        // Arrange
        var strategy = new AmountPerUomStrategy();
        var rebate = new Rebate { Amount = 10m };
        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.AmountPerUom
        };
        var request = new CalculateRebateRequest { Volume = 0m };  // Zero volume

        // Act
        var result = strategy.IsValid(rebate, product, request);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CalculateRebate_CalculatesCorrectly()
    {
        // Arrange
        var strategy = new AmountPerUomStrategy();
        var rebate = new Rebate { Amount = 10m };
        var product = new Product();
        var request = new CalculateRebateRequest { Volume = 7m };

        // Act
        // Expected: 10 * 7 = 70
        var result = strategy.CalculateRebate(rebate, product, request);

        // Assert
        Assert.Equal(70m, result);
    }
}