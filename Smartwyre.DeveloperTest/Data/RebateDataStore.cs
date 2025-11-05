using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore : IRebateDataStore
{
    // In-memory data for demonstration
    private readonly Dictionary<string, Rebate> _rebates = new()
    {
        ["FIXED-100"] = new Rebate
        {
            Identifier = "FIXED-100",
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 100m,
            Percentage = 0m
        },
        ["RATE-10PCT"] = new Rebate
        {
            Identifier = "RATE-10PCT",
            Incentive = IncentiveType.FixedRateRebate,
            Amount = 0m,
            Percentage = 0.10m  // 10%
        },
        ["PERUOM-5"] = new Rebate
        {
            Identifier = "PERUOM-5",
            Incentive = IncentiveType.AmountPerUom,
            Amount = 5m,
            Percentage = 0m
        }
    };

    public Rebate GetRebate(string rebateIdentifier)
    {
        // Try to get from in-memory dictionary
        if (_rebates.TryGetValue(rebateIdentifier, out var rebate))
        {
            return rebate;
        }

        // Return null if not found (simulating "not in database")
        return null;
    }

    public void StoreCalculationResult(Rebate account, decimal rebateAmount)
    {
        // Print to console for demo purposes
        Console.WriteLine($"\n[DataStore] Stored calculation result:");
        Console.WriteLine($"  Rebate: {account.Identifier}");
        Console.WriteLine($"  Amount: ${rebateAmount:F2}");
    }
}