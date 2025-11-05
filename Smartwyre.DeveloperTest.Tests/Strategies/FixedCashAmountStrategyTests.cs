using Smartwyre.DeveloperTest.Strategies;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Strategies;

/// <summary>
/// Unit tests for FixedCashAmountStrategy
/// Tests validation and calculation logic
/// </summary>
public class FixedCashAmountStrategyTests
{
    [Fact]
    public void IsValid_WhenProductSupportsIncentiveAndAmountIsValid_ReturnsTrue()
    {
        // Arrange
        var strategy = new FixedCashAmountStrategy();
        var rebate = new Rebate { Amount = 100m };
        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };
        var request = new CalculateRebateRequest();

        // Act
        var result = strategy.IsValid(rebate, product, request);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValid_WhenProductDoesNotSupportIncentive_ReturnsFalse()
    {
        // Arrange
        var strategy = new FixedCashAmountStrategy();
        var rebate = new Rebate { Amount = 100m };
        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate  // Wrong type
        };
        var request = new CalculateRebateRequest();

        // Act
        var result = strategy.IsValid(rebate, product, request);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValid_WhenAmountIsZero_ReturnsFalse()
    {
        // Arrange
        var strategy = new FixedCashAmountStrategy();
        var rebate = new Rebate { Amount = 0m };  // Zero amount
        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };
        var request = new CalculateRebateRequest();

        // Act
        var result = strategy.IsValid(rebate, product, request);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CalculateRebate_ReturnsRebateAmount()
    {
        // Arrange
        var strategy = new FixedCashAmountStrategy();
        var rebate = new Rebate { Amount = 150.50m };
        var product = new Product();
        var request = new CalculateRebateRequest();

        // Act
        var result = strategy.CalculateRebate(rebate, product, request);

        // Assert
        Assert.Equal(150.50m, result);
    }
}