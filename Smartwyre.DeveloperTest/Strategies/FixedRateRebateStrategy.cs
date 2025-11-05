using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Strategies;

/// <summary>
/// Strategy for Fixed Rate Rebate
/// Calculates a percentage of the total value (price * volume)
/// </summary>
public class FixedRateRebateStrategy : IIncentiveCalculationStrategy
{
    public IncentiveType IncentiveType => IncentiveType.FixedRateRebate;

    public bool IsValid(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        // Validation rules from the original switch case:
        // 1. Product must support this incentive type
        // 2. Percentage must be greater than zero
        // 3. Product price must be greater than zero
        // 4. Volume must be greater than zero

        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate))
        {
            return false;
        }

        if (rebate.Percentage == 0 || product.Price == 0 || request.Volume == 0)
        {
            return false;
        }

        return true;
    }

    public decimal CalculateRebate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        // Formula: price * percentage * volume
        return product.Price * rebate.Percentage * request.Volume;
    }
}