using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Strategies;

/// <summary>
/// Strategy for Fixed Cash Amount rebates
/// Returns a fixed amount regardless of volume or price
/// </summary>
public class FixedCashAmountStrategy : IIncentiveCalculationStrategy
{
    public IncentiveType IncentiveType => IncentiveType.FixedCashAmount;

    public bool IsValid(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        // Validation rules from the original switch case:
        // 1. Product must support this incentive type
        // 2. Rebate amount must be greater than zero

        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount))
        {
            return false;
        }

        if (rebate.Amount == 0)
        {
            return false;
        }

        return true;
    }

    public decimal CalculateRebate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        // For Fixed Cash Amount, just return the rebate amount
        return rebate.Amount;
    }
}