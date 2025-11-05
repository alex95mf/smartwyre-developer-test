using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

/// <summary>
/// Repository interface for Product data operations
/// </summary>
public interface IProductDataStore
{
    Product GetProduct(string productIdentifier);
}