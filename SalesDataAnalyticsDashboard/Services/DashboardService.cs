
using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;
using System;
using System.Globalization;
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

	// -------------------------------------------------------------------------------------  A — Sales Report ---------------------------------------------------------------------------

	// Display Sales Report with customer and product details and Sort reports by revenue.
	public static void DisplaySalesReport(DataStore data, SalesSortOption sortOption)
	{
		var salesReport = data.Sales
			.Select(s =>
			{
				var customer = data.Customers
					.First(c => c.Id == s.CustomerId);

				var product = data.Products
					.First(p => p.Id == s.ProductId);

				return new
				{
					SaleId = s.Id,
					CustomerName = customer.Name,
					ProductName = product.Name,
					ProductQuantity = s.Quantity,
					Total = product.Price * s.Quantity,
					SaleDate = s.SaleDate
				};
			});

		switch (sortOption)
		{
			case SalesSortOption.Revenue:
				salesReport = salesReport
					.OrderByDescending(s => s.Total);
				break;

			case SalesSortOption.Quantity:
				salesReport = salesReport
					.OrderByDescending(s => s.ProductQuantity);
				break;

			case SalesSortOption.Date:
				salesReport = salesReport
					.OrderByDescending(s => s.SaleDate);
				break;
		}

		Console.WriteLine("\n============================== SALES REPORT ==============================");

		Console.WriteLine(
			"ID".PadRight(8) +
			"CUSTOMER".PadRight(18) +
			"PRODUCT".PadRight(18) +
			"QTY".PadRight(8) +
			"TOTAL".PadRight(15) +
			"DATE");

		Console.WriteLine(new string('-', 85));

		foreach (var sale in salesReport)
		{
			Console.WriteLine(
				sale.SaleId.ToString().PadRight(8) +
				sale.CustomerName.PadRight(18) +
				sale.ProductName.PadRight(18) +
				sale.ProductQuantity.ToString().PadRight(8) +
				sale.Total.ToString("N2").PadRight(15) +
				sale.SaleDate.ToString("dd/MM/yyyy"));
		}

		Console.WriteLine(new string('-', 85));
	}

	// Display Sales Report with customer and product details and Sort reports by revenue.

}





