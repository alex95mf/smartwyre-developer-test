using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Strategies
{
    /// <summary>
    /// Strategy interface for calculating different incentive types
    /// This allows to add new incentive types without modifying existing code (Open/Closed Principle)
    /// </summary>
    public interface IIncentiveCalculationStrategy
    {
        /// <summary>
        /// Which incentive type this strategy handles
        /// </summary>
        IncentiveType IncentiveType { get; }

        /// <summary>
        /// Validates if the rebate is eligible for calculation
        /// </summary>
        bool IsValid(Rebate rebate, Product product, CalculateRebateRequest request);

        /// <summary>
        /// Calculates the rebate amount
        /// </summary>
        decimal CalculateRebate(Rebate rebate, Product product, CalculateRebateRequest request);
    }
}
