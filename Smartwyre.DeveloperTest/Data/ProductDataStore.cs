using Smartwyre.DeveloperTest.Types;
using System.Collections.Generic;

namespace Smartwyre.DeveloperTest.Data;

public class ProductDataStore : IProductDataStore
{
    // In-memory data for demonstration
    private readonly Dictionary<string, Product> _products = new()
    {
        ["PROD-001"] = new Product
        {
            Id = 1,
            Identifier = "PROD-001",
            Price = 50m,
            Uom = "units",
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount |
                                  SupportedIncentiveType.FixedRateRebate
        },
        ["PROD-002"] = new Product
        {
            Id = 2,
            Identifier = "PROD-002",
            Price = 50m,
            Uom = "kg",
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        },
        ["PROD-003"] = new Product
        {
            Id = 3,
            Identifier = "PROD-003",
            Price = 100m,
            Uom = "units",
            SupportedIncentives = SupportedIncentiveType.AmountPerUom
        },
        ["PROD-INVALID"] = new Product
        {
            Id = 4,
            Identifier = "PROD-INVALID",
            Price = 50m,
            Uom = "units",
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate  // Only supports FixedRate, not FixedCash
        }
    };

    public Product GetProduct(string productIdentifier)
    {
        // Try to get from in-memory dictionary
        if (_products.TryGetValue(productIdentifier, out var product))
        {
            return product;
        }

        // Return null if not found
        return null;
    }
}