using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Strategies;
using Smartwyre.DeveloperTest.Types;
using System.Collections.Generic;
using System.Linq;

namespace Smartwyre.DeveloperTest.Services;

/// <summary>
/// Service responsible for calculating rebates
/// </summary>
public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IProductDataStore _productDataStore;
    private readonly Dictionary<IncentiveType, IIncentiveCalculationStrategy> _strategies;

    /// <summary>
    /// Constructor with Dependency Injection
    /// </summary>
    public RebateService(
        IRebateDataStore rebateDataStore,
        IProductDataStore productDataStore,
        IEnumerable<IIncentiveCalculationStrategy> strategies)
    {
        _rebateDataStore = rebateDataStore;
        _productDataStore = productDataStore;

        // Build a dictionary for O(1) strategy lookup by IncentiveType
        _strategies = strategies.ToDictionary(s => s.IncentiveType);
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        // Get rebate and product from data stores
        Rebate rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        Product product = _productDataStore.GetProduct(request.ProductIdentifier);

        // Early return if data not found
        if (rebate == null || product == null)
        {
            return new CalculateRebateResult { Success = false };
        }

        // Get the appropriate strategy for this incentive type
        if (!_strategies.TryGetValue(rebate.Incentive, out var strategy))
        {
            // No strategy registered for this incentive type
            return new CalculateRebateResult { Success = false };
        }

        // Validate using the strategy
        if (!strategy.IsValid(rebate, product, request))
        {
            return new CalculateRebateResult { Success = false };
        }

        // Calculate the rebate amount
        decimal rebateAmount = strategy.CalculateRebate(rebate, product, request);

        // Store the result
        _rebateDataStore.StoreCalculationResult(rebate, rebateAmount);

        return new CalculateRebateResult { Success = true };
    }
}