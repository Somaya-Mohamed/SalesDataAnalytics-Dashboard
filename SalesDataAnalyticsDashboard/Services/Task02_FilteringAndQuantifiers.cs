
using SalesDataAnalyticsDashboard.Data;
using System;
using System.Linq;

namespace SalesDataAnalyticsDashboard.Services;

public static class Task02_FilteringAndQuantifiers
{
	// CORE EXAMPLES

	// 1. Filter sales whose total amount exceeds a specified amount.
	public static void FilterSalesAboveAmount(DataStore data, decimal amount)
	{
		var sales = data.Sales
			.Where(s =>
			{
				var product = data.Products
					.First(p => p.Id == s.ProductId);

				return product.Price * s.Quantity > amount;
			});

		foreach (var sale in sales)
		{
			var product = data.Products
				.First(p => p.Id == sale.ProductId);

			decimal totalAmount = product.Price * sale.Quantity;

			Console.WriteLine(
				$"Sale ID: {sale.Id}, " +
				$"Customer ID: {sale.CustomerId}, " +
				$"Product: {product.Name}, " +
				$"Unit Price: {product.Price}, " +
				$"Quantity: {sale.Quantity}, " +
				$"Total Amount: {totalAmount}");
		}
	}

	// 2. Find customers who have at least one purchase.
	public static void FindCustomersWithPurchases(DataStore data)
	{
		var customers = data.Customers
			.Where(c => data.Sales.Any(s => s.CustomerId == c.Id));

		foreach (var customer in customers)
		{
			Console.WriteLine($"Customer Name: {customer.Name}");
		}
	}

	// 3. Check whether all products have valid prices.
	public static void CheckAllProductsHaveValidPrices(DataStore data)
	{
		bool validPrices = data.Products
			.All(p => p.Price > 0);

		Console.WriteLine($"Are all product prices valid? {validPrices}");
	}

	// 4. Find sales belonging to a specific customer.
	public static void FindSalesByCustomer(DataStore data, int customerId)
	{
		var sales = data.Sales
			.Where(s => s.CustomerId == customerId);

		var customer = data.Customers
			.FirstOrDefault(c => c.Id == customerId);

		if (customer == null)
		{
			Console.WriteLine("Customer not found.");
			return;
		}

		Console.WriteLine($"Customer ID: {customerId}, Customer Name: {customer.Name}");

		foreach (var sale in sales)
		{
			Console.WriteLine($"Sale ID: {sale.Id}");
		}
	}

	// 5. Check whether a customer ID exists using Contains.
	public static void CheckCustomerExists(DataStore data, int customerId)
	{
		bool exists = data.Customers
			.Select(c => c.Id)
			.Contains(customerId);

		Console.WriteLine($"Customer Exists? {exists}");
	}

	// 6. Demonstrate OfType using a heterogeneous collection.
	public static void DemonstrateOfType()
	{
		Console.WriteLine("\n--- OfType ---");

		object[] values = { 10, "Hello", 20, "World", true, 30 };

		var strings = values.OfType<string>();

		foreach (var item in strings)
		{
			Console.WriteLine(item);
		}

		Console.WriteLine($"Strings Count: {strings.Count()}");
	}

	// ADDITIONAL PRACTICE PROBLEMS------------------------------------------------------------------------

	// Practice 01: Find sales with quantity >= 2.
	public static void Practice01(DataStore data)
	{
		Console.WriteLine("\n--- Practice 01 ---");

		var sales = data.Sales
			.Where(s => s.Quantity >= 2);

		foreach (var sale in sales)
		{
			Console.WriteLine(
				$"Sale ID: {sale.Id}, Quantity: {sale.Quantity}");
		}
	}

	// Practice 02: Find products priced between 500 and 5000.
	public static void Practice02(DataStore data)
	{
		Console.WriteLine("\n--- Practice 02 ---");

		var products = data.Products
			.Where(p => p.Price >= 500m && p.Price <= 5000m);

		foreach (var product in products)
		{
			Console.WriteLine($"{product.Name}: {product.Price}");
		}
	}

	// Practice 03: Check whether a customer named Sara exists.
	public static void Practice03(DataStore data)
	{
		Console.WriteLine("\n--- Practice 03 ---");

		bool exists = data.Customers
			.Any(c => c.Name == "Sara");

		Console.WriteLine($"Sara exists: {exists}");
	}

	// Practice 04: Check whether all sales have a positive quantity.
	public static void Practice04(DataStore data)
	{
		Console.WriteLine("\n--- Practice 04 ---");

		bool valid = data.Sales
			.All(s => s.Quantity > 0);

		Console.WriteLine($"All quantities are valid: {valid}");
	}

	// Practice 05: Check whether a product ID exists.
	public static void Practice05(DataStore data, int productId)
	{
		Console.WriteLine("\n--- Practice 05 ---");

		bool exists = data.Products
			.Select(p => p.Id)
			.Contains(productId);

		Console.WriteLine($"Product exists: {exists}");
	}

	// Practice 06: Extract Boolean values from a heterogeneous collection.
	public static void Practice06()
	{
		Console.WriteLine("\n--- Practice 06 ---");

		object[] values = { 10, "Hello", true, false, 20 };

		var booleans = values.OfType<bool>();

		foreach (var value in booleans)
		{
			Console.WriteLine(value);
		}
	}

	// Run all Task 02 examples and practice problems.
	public static void Run(DataStore data)
	{
		Console.WriteLine("\n========== TASK 02: CORE EXAMPLES ==========");

		FilterSalesAboveAmount(data, 10000m);
		FindCustomersWithPurchases(data);
		CheckAllProductsHaveValidPrices(data);
		FindSalesByCustomer(data, 1);
		CheckCustomerExists(data, 2);
		DemonstrateOfType();

		Console.WriteLine("\n========== TASK 02: PRACTICE ==========");

		Practice01(data);
		Practice02(data);
		Practice03(data);
		Practice04(data);
		Practice05(data, 3);
		Practice06();
	}
}
