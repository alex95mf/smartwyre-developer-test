using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Strategies;

/// <summary>
/// Strategy for Amount Per Unit of Measure
/// Multiplies a fixed amount by the volume
/// </summary>
public class AmountPerUomStrategy : IIncentiveCalculationStrategy
{
    public IncentiveType IncentiveType => IncentiveType.AmountPerUom;

    public bool IsValid(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        // Validation rules from the original switch case:
        // 1. Product must support this incentive type
        // 2. Rebate amount must be greater than zero
        // 3. Volume must be greater than zero

        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom))
        {
            return false;
        }

        if (rebate.Amount == 0 || request.Volume == 0)
        {
            return false;
        }

        return true;
    }

    public decimal CalculateRebate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        // Formula: amount * volume
        return rebate.Amount * request.Volume;
    }
}