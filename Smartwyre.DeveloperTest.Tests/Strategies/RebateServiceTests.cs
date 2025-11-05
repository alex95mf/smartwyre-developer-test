using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Strategies;
using Smartwyre.DeveloperTest.Types;
using System.Collections.Generic;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Services;

/// <summary>
/// Tests for RebateService using Moq to mock dependencies
/// This demonstrates proper unit testing with dependency injection
/// </summary>
public class RebateServiceTests
{
    [Fact]
    public void Calculate_WhenRebateIsNull_ReturnsFailure()
    {
        // Arrange
        var rebateStoreMock = new Mock<IRebateDataStore>();
        var productStoreMock = new Mock<IProductDataStore>();

        rebateStoreMock.Setup(x => x.GetRebate(It.IsAny<string>())).Returns((Rebate)null);
        productStoreMock.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product());

        var strategies = new List<IIncentiveCalculationStrategy>
        {
            new FixedCashAmountStrategy()
        };

        var service = new RebateService(rebateStoreMock.Object, productStoreMock.Object, strategies);
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "R1",
            ProductIdentifier = "P1"
        };

        // Act
        var result = service.Calculate(request);

        // Assert
        Assert.False(result.Success);
    }

    [Fact]
    public void Calculate_WhenProductIsNull_ReturnsFailure()
    {
        // Arrange
        var rebateStoreMock = new Mock<IRebateDataStore>();
        var productStoreMock = new Mock<IProductDataStore>();

        rebateStoreMock.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate());
        productStoreMock.Setup(x => x.GetProduct(It.IsAny<string>())).Returns((Product)null);

        var strategies = new List<IIncentiveCalculationStrategy>
        {
            new FixedCashAmountStrategy()
        };

        var service = new RebateService(rebateStoreMock.Object, productStoreMock.Object, strategies);
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "R1",
            ProductIdentifier = "P1"
        };

        // Act
        var result = service.Calculate(request);

        // Assert
        Assert.False(result.Success);
    }

    [Fact]
    public void Calculate_WithValidFixedCashAmount_ReturnsSuccess()
    {
        // Arrange
        var rebateStoreMock = new Mock<IRebateDataStore>();
        var productStoreMock = new Mock<IProductDataStore>();

        var rebate = new Rebate
        {
            Identifier = "R1",
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 100m
        };
        var product = new Product
        {
            Identifier = "P1",
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };

        rebateStoreMock.Setup(x => x.GetRebate("R1")).Returns(rebate);
        productStoreMock.Setup(x => x.GetProduct("P1")).Returns(product);

        var strategies = new List<IIncentiveCalculationStrategy>
        {
            new FixedCashAmountStrategy(),
            new FixedRateRebateStrategy(),
            new AmountPerUomStrategy()
        };

        var service = new RebateService(rebateStoreMock.Object, productStoreMock.Object, strategies);
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "R1",
            ProductIdentifier = "P1",
            Volume = 10m
        };

        // Act
        var result = service.Calculate(request);

        // Assert
        Assert.True(result.Success);
        rebateStoreMock.Verify(x => x.StoreCalculationResult(rebate, 100m), Times.Once);
    }

    [Fact]
    public void Calculate_WithInvalidIncentive_ReturnsFailure()
    {
        // Arrange
        var rebateStoreMock = new Mock<IRebateDataStore>();
        var productStoreMock = new Mock<IProductDataStore>();

        var rebate = new Rebate
        {
            Identifier = "R1",
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 0m  // Invalid amount
        };
        var product = new Product
        {
            Identifier = "P1",
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };

        rebateStoreMock.Setup(x => x.GetRebate("R1")).Returns(rebate);
        productStoreMock.Setup(x => x.GetProduct("P1")).Returns(product);

        var strategies = new List<IIncentiveCalculationStrategy>
        {
            new FixedCashAmountStrategy()
        };

        var service = new RebateService(rebateStoreMock.Object, productStoreMock.Object, strategies);
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "R1",
            ProductIdentifier = "P1"
        };

        // Act
        var result = service.Calculate(request);

        // Assert
        Assert.False(result.Success);
        rebateStoreMock.Verify(x => x.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }
}