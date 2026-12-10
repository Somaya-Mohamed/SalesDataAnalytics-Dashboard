
using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;
using System;
using System.Linq;

namespace SalesDataAnalyticsDashboard.Services;

public static class DashboardService
{
	// Display products whose prices exceed a specified amount.
	public static void DisplayExpensiveProducts(DataStore data, decimal minimumPrice)
	{
		var products = data.Products
			.Where(p => p.Price > minimumPrice);

		Console.WriteLine($"\nProducts above {minimumPrice}:");

		foreach (var product in products)
		{
			Console.WriteLine(
				$"Product ID: {product.Id}, " +
				$"Name: {product.Name}, " +
				$"Price: {product.Price}");
		}
	}

	// Display sales whose total amount exceeds a specified amount.
	public static void FilterSalesAboveAmount(DataStore data, decimal amount)
	{
		var sales = data.Sales
			.Where(s =>
			{
				Product product = data.Products
					.First(p => p.Id == s.ProductId);

				return product.Price * s.Quantity > amount;
			});

		Console.WriteLine($"\nSales above {amount}:");

		foreach (var sale in sales)
		{
			Product product = data.Products
				.First(p => p.Id == sale.ProductId);

			decimal totalAmount = product.Price * sale.Quantity;

			Console.WriteLine(
				$"Sale ID: {sale.Id}, " +
				$"Product: {product.Name}, " +
				$"Quantity: {sale.Quantity}, " +
				$"Total Amount: {totalAmount}");
		}
	}

	// Display customers who have at least one purchase.
	public static void DisplayCustomersWithPurchases(DataStore data)
	{
		var customers = data.Customers
			.Where(c => data.Sales.Any(s => s.CustomerId == c.Id));

		Console.WriteLine("\nCustomers With Purchases:");

		foreach (var customer in customers)
		{
			Console.WriteLine(
				$"Customer ID: {customer.Id}, Name: {customer.Name}");
		}
	}

	// Display all sales belonging to a selected customer.
	public static void DisplayCustomerSales(DataStore data, int customerId)
	{
		var customer = data.Customers
			.FirstOrDefault(c => c.Id == customerId);

		if (customer == null)
		{
			Console.WriteLine("Customer not found.");
			return;
		}

		var sales = data.Sales
			.Where(s => s.CustomerId == customerId);

		Console.WriteLine($"\nSales for {customer.Name}:");

		bool hasSales = false;

		foreach (var sale in sales)
		{
			hasSales = true;

			Product product = data.Products
				.First(p => p.Id == sale.ProductId);

			decimal totalAmount = product.Price * sale.Quantity;

			Console.WriteLine(
				$"Sale ID: {sale.Id}, " +
				$"Product: {product.Name}, " +
				$"Quantity: {sale.Quantity}, " +
				$"Total: {totalAmount}");
		}

		if (!hasSales)
		{
			Console.WriteLine("This customer has no purchases.");
		}
	}
}
