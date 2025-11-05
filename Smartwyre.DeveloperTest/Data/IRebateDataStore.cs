using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

/// <summary>
/// Repository interface for Rebate data operations
/// Allows us to inject dependencies and make testing easier
/// </summary>
public interface IRebateDataStore
{
    Rebate GetRebate(string rebateIdentifier);
    void StoreCalculationResult(Rebate rebate, decimal rebateAmount);
}