using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Strategies;
using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===========================================");
        Console.WriteLine("  Smartwyre Rebate Calculation System");
        Console.WriteLine("===========================================\n");

        // Initialize dependencies
        var rebateDataStore = new RebateDataStore();
        var productDataStore = new ProductDataStore();

        // Create all strategies
        var strategies = new List<IIncentiveCalculationStrategy>
        {
            new FixedCashAmountStrategy(),
            new FixedRateRebateStrategy(),
            new AmountPerUomStrategy()
        };

        // Create the service with dependency injection
        var rebateService = new RebateService(rebateDataStore, productDataStore, strategies);

        bool continueRunning = true;

        while (continueRunning)
        {
            Console.WriteLine("\nSelect a test scenario:");
            Console.WriteLine("1. Fixed Cash Amount Rebate");
            Console.WriteLine("2. Fixed Rate Rebate");
            Console.WriteLine("3. Amount Per UOM Rebate");
            Console.WriteLine("4. Invalid Scenario (Product doesn't support incentive)");
            Console.WriteLine("5. Exit");
            Console.Write("\nYour choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    TestFixedCashAmount(rebateService);
                    break;
                case "2":
                    TestFixedRateRebate(rebateService);
                    break;
                case "3":
                    TestAmountPerUom(rebateService);
                    break;
                case "4":
                    TestInvalidScenario(rebateService);
                    break;
                case "5":
                    continueRunning = false;
                    Console.WriteLine("\nThank you for using the Rebate Calculation System!");
                    break;
                default:
                    Console.WriteLine("\nInvalid choice. Please try again.");
                    break;
            }
        }
    }

    static void TestFixedCashAmount(IRebateService rebateService)
    {
        Console.WriteLine("\n--- Testing Fixed Cash Amount Rebate ---");
        Console.WriteLine("Scenario: Product supports FixedCashAmount, rebate amount = $100");

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "FIXED-100",
            ProductIdentifier = "PROD-001",
            Volume = 10m  // Volume doesn't matter for FixedCashAmount
        };

        var result = rebateService.Calculate(request);
        DisplayResult(result, "Expected: SUCCESS with $100 rebate");
    }

    static void TestFixedRateRebate(IRebateService rebateService)
    {
        Console.WriteLine("\n--- Testing Fixed Rate Rebate ---");
        Console.WriteLine("Scenario: Product price = $50, percentage = 10%, volume = 20");
        Console.WriteLine("Expected calculation: $50 * 10% * 20 = $100");

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "RATE-10PCT",
            ProductIdentifier = "PROD-002",
            Volume = 20m
        };

        var result = rebateService.Calculate(request);
        DisplayResult(result, "Expected: SUCCESS with $100 rebate");
    }

    static void TestAmountPerUom(IRebateService rebateService)
    {
        Console.WriteLine("\n--- Testing Amount Per UOM Rebate ---");
        Console.WriteLine("Scenario: Rebate amount = $5 per unit, volume = 15");
        Console.WriteLine("Expected calculation: $5 * 15 = $75");

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "PERUOM-5",
            ProductIdentifier = "PROD-003",
            Volume = 15m
        };

        var result = rebateService.Calculate(request);
        DisplayResult(result, "Expected: SUCCESS with $75 rebate");
    }

    static void TestInvalidScenario(IRebateService rebateService)
    {
        Console.WriteLine("\n--- Testing Invalid Scenario ---");
        Console.WriteLine("Scenario: Product does NOT support the incentive type");

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "FIXED-100",
            ProductIdentifier = "PROD-INVALID",
            Volume = 10m
        };

        var result = rebateService.Calculate(request);
        DisplayResult(result, "Expected: FAILURE (product doesn't support this incentive)");
    }

    static void DisplayResult(CalculateRebateResult result, string expected)
    {
        Console.WriteLine("\n--- Result ---");
        if (result.Success)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✓ SUCCESS");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("✗ FAILED");
            Console.ResetColor();
        }

        Console.WriteLine(expected);
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();

        Console.WriteLine("===========================================");
        Console.WriteLine("  Smartwyre Rebate Calculation System");
        Console.WriteLine("===========================================");
    }
}