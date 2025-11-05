# Smartwyre Developer Test - Solution

## Overview
This solution refactors the original rebate calculation system following SOLID principles and design patterns to create maintainable, testable, and extensible code.

## What Was Changed

### Original Problems
The original `RebateService` had several issues:
- ❌ Created dependencies directly (`new RebateDataStore()`) - violated Dependency Inversion
- ❌ Used a large switch statement with duplicated logic - violated Open/Closed Principle
- ❌ Mixed validation, calculation, and data access logic - violated Single Responsibility
- ❌ Difficult to test without database access
- ❌ Adding new incentive types required modifying existing code

### Solution Applied: Strategy Pattern + Dependency Injection

#### Key Improvements

**1. Strategy Pattern for Calculations**
- Created `IIncentiveCalculationStrategy` interface
- Implemented three strategies:
  - `FixedCashAmountStrategy`
  - `FixedRateRebateStrategy`
  - `AmountPerUomStrategy`
- Each strategy encapsulates its own validation and calculation logic

**2. Dependency Injection**
- Created interfaces for data stores: `IRebateDataStore`, `IProductDataStore`
- `RebateService` now receives dependencies through constructor
- Easy to mock for unit testing

**3. SOLID Principles Applied**

| Principle | How Applied |
|-----------|-------------|
| **Single Responsibility** | Each class has one clear purpose: strategies handle calculations, service orchestrates, data stores handle persistence |
| **Open/Closed** | Can add new incentive types by creating new strategy classes without modifying existing code |
| **Liskov Substitution** | All strategies implement the same interface and are interchangeable |
| **Interface Segregation** | Small, focused interfaces (IRebateDataStore, IProductDataStore, etc.) |
| **Dependency Inversion** | Service depends on abstractions (interfaces), not concrete implementations |

## Project Structure
```
Smartwyre.DeveloperTest/
├── Data/
│   ├── IRebateDataStore.cs          # Interface for rebate data access
│   ├── IProductDataStore.cs         # Interface for product data access
│   ├── RebateDataStore.cs           # Implementation with test data
│   └── ProductDataStore.cs          # Implementation with test data
├── Services/
│   ├── IRebateService.cs            # Service interface
│   └── RebateService.cs             # Refactored service using strategies
├── Strategies/
│   ├── IIncentiveCalculationStrategy.cs
│   ├── FixedCashAmountStrategy.cs
│   ├── FixedRateRebateStrategy.cs
│   └── AmountPerUomStrategy.cs
└── Types/
    └── ... (domain models)

Smartwyre.DeveloperTest.Tests/
├── Services/
│   └── RebateServiceTests.cs        # Tests using Moq for mocking
└── Strategies/
    ├── FixedCashAmountStrategyTests.cs
    ├── FixedRateRebateStrategyTests.cs
    └── AmountPerUomStrategyTests.cs

Smartwyre.DeveloperTest.Runner/
└── Program.cs                        # Interactive console application
```

## Running the Solution

### Build
```bash
dotnet build
```

### Run Tests
```bash
dotnet test
```

### Run Console Application
```bash
cd Smartwyre.DeveloperTest.Runner
dotnet run
```

The console app provides an interactive menu to test different rebate scenarios.

## Adding New Incentive Types

To add a new incentive type (demonstrating extensibility):

1. **Add to enum** (`IncentiveType.cs`):
```csharp
public enum IncentiveType
{
    FixedRateRebate,
    AmountPerUom,
    FixedCashAmount,
    NewIncentiveType  // New type
}
```

2. **Add support flag** (`SupportedIncentiveType.cs`):
```csharp
[Flags]
public enum SupportedIncentiveType
{
    FixedRateRebate = 1 << 0,
    AmountPerUom = 1 << 1,
    FixedCashAmount = 1 << 2,
    NewIncentiveType = 1 << 3  // New flag
}
```

3. **Create new strategy**:
```csharp
public class NewIncentiveStrategy : IIncentiveCalculationStrategy
{
    public IncentiveType IncentiveType => IncentiveType.NewIncentiveType;
    
    public bool IsValid(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        // Validation logic
    }
    
    public decimal CalculateRebate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        // Calculation logic
    }
}
```

4. **Register the strategy** when creating the service:
```csharp
var strategies = new List<IIncentiveCalculationStrategy>
{
    new FixedCashAmountStrategy(),
    new FixedRateRebateStrategy(),
    new AmountPerUomStrategy(),
    new NewIncentiveStrategy()  // Add here
};
```

**No changes to `RebateService` or any existing code needed.

## Testing Approach

- **Unit tests** for each strategy to verify validation and calculation logic
- **Integration tests** for `RebateService` using Moq to mock dependencies
- **AAA pattern** (Arrange, Act, Assert) for clear test structure
- **Mock objects** to isolate the system under test

## Design Decisions

### Why Strategy Pattern?
- Eliminates the switch statement
- Each incentive type is self-contained
- Easy to add new types without modifying existing code
- Each strategy can be tested independently

### Why Dependency Injection?
- Makes the code testable (can inject mocks)
- Follows Dependency Inversion Principle
- Loose coupling between components
- Easier to maintain and extend

### Why Interfaces for Data Stores?
- Allows mocking in unit tests
- Can swap implementations (e.g., SQL, NoSQL, in-memory)
- Follows best practices for repository pattern

## Technologies Used
- .NET 8.0 (C#)
- xUnit for testing
- Moq for mocking