
using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;
using System;
using System.Globalization;
using System.Linq;

namespace SalesDataAnalyticsDashboard.Services;

public static class DashboardService
{

	#region A - Sales Report

	// -------------------------------------------------------------------------------------  A — Sales Report ---------------------------------------------------------------------------

	// Display Sales Report with customer and product details and Sort reports by Revenue , Quantity , Date. 
	public static void DisplaySalesReport(DataStore data, SalesSortOption sortOption)
	{
		var salesReport = data.Sales
			.Select(s =>
			{
				var customer = data.Customers
					.First(c => c.Id == s.CustomerId);

				var product = data.Products
					.First(p => p.Id == s.ProductId);

				return new SalesReportDto
				(
					s.Id,
					customer.Name,
				    product.Name,
					s.Quantity,
					product.Price,
					product.Price * s.Quantity,
					s.SaleDate
				);
			});

		switch (sortOption)
		{
			case SalesSortOption.Revenue:
				salesReport = salesReport
					.OrderByDescending(s => s.Total)
					.ThenByDescending(s => s.SaleDate);
				break;

			case SalesSortOption.Quantity:
				salesReport = salesReport
					.OrderByDescending(s => s.ProductQuantity)
					.ThenByDescending(s => s.Total);
				break;

			case SalesSortOption.Date:
				salesReport = salesReport
					.OrderByDescending(s => s.SaleDate)
					.ThenByDescending(s => s.Total);
				break;
		}

		Console.WriteLine("\n================================= SALES REPORT =================================\n");

		Console.WriteLine(
			"ID".PadRight(8) +
			"CUSTOMER".PadRight(18) +
			"PRODUCT".PadRight(18) +
			"UNIT PRICE".PadRight(15) +
			"QTY".PadRight(8) +
			"TOTAL".PadRight(15) +
			"DATE");

		foreach (var sale in salesReport)
		{
			Console.WriteLine(
				sale.SaleId.ToString().PadRight(8) +
				sale.CustomerName.PadRight(18) +
				sale.ProductName.PadRight(18) +
				sale.UnitPrice.ToString("N2").PadRight(15) +
				sale.ProductQuantity.ToString().PadRight(8) +
				sale.Total.ToString("N2").PadRight(15) +
				sale.SaleDate.ToString("dd/MM/yyyy"));
		}

		Console.WriteLine(new string('-', 85));
	}
	
	#endregion

	#region B — Sales Search & Filtering
	// -------------------------------------------------------------------------------------  B — Sales Search & Filtering ---------------------------------------------------------------------------

	// Display all sales belonging to a selected customer.
	// Search sales by customer.
	public static void DisplaySalesByCustomer(DataStore data, int customerId)
	{
		var customer = data.Customers
			.FirstOrDefault(c => c.Id == customerId);

		if (customer == null) 
		{ 
			Console.WriteLine("Customer Not Found :)");
			return;
		}

		var sales = data.Sales
			.Where(s => s.CustomerId == customerId);

		DisplayFilteredSales(data, sales, $"Sales for {customer.Name}");
	}

	// Search sales by Product.
	public static void DisplaySalesByProduct(DataStore data, int productId)
	{
		var product = data.Products
			.FirstOrDefault(p => p.Id == productId);

		if (product == null)
		{
			Console.WriteLine("Product Not Found :)");
			return;
		}

		var sales = data.Sales
			.Where(s => s.ProductId == productId);

		DisplayFilteredSales(data, sales, $"Sales for {product.Name}");
	}

	// Search sales by category.
	public static void DisplaySalesByCategory(DataStore data, int categoryId)
	{
		var category = data.Categories.FirstOrDefault(c => c.Id == categoryId);
		if(category == null)
		{
			Console.WriteLine("Category Not Found :)");
			return;
		}

		var sales = data.Sales
			.Where(s => data.Products.Any(p => 
			p.Id == s.ProductId && 
			p.CategoryId == categoryId));

		DisplayFilteredSales(data, sales, $"Sales for {category.Name}");
	}

	// Filter sales within a date range.
	public static void DisplaySalesByDateRange(DataStore data, DateTime startDate, DateTime endDate)
	{
		var sales = data.Sales
			.Where(s => s.SaleDate.Date >= startDate.Date && s.SaleDate.Date <= endDate.Date);

		DisplayFilteredSales(data, sales, $"Sales from {startDate:dd/MM/yyyy} to {endDate:dd/MM/yyyy}");
	}

	// Shared method to display filtered sales.
	private static void DisplayFilteredSales(DataStore data, IEnumerable<Sale> sales, string reportTitle)
	{
		Console.WriteLine($"\n========== {reportTitle} ==========");

		Console.WriteLine(
			"ID".PadRight(8) +
			"CUSTOMER".PadRight(18) +
			"PRODUCT".PadRight(18) +
			"QTY".PadRight(8) +
			"TOTAL".PadRight(15) +
			"DATE");

		Console.WriteLine(new string('-', 85));

		bool hasSales = false;

		foreach (var sale in sales)
		{
			hasSales = true;

			var customer = data.Customers
				.First(c => c.Id == sale.CustomerId);

			var product = data.Products
				.First(p => p.Id == sale.ProductId);

			decimal total = product.Price * sale.Quantity;

			Console.WriteLine(
				sale.Id.ToString().PadRight(8) +
				customer.Name.PadRight(18) +
				product.Name.PadRight(18) +
				sale.Quantity.ToString().PadRight(8) +
				total.ToString("N2").PadRight(15) +
				sale.SaleDate.ToString("dd/MM/yyyy"));
		}

		if (!hasSales)
		{
			Console.WriteLine("No sales found matching your search.");
		}

		Console.WriteLine(new string('-', 85));
	}

	#endregion

	#region C - Sales Analytics
	// -------------------------------------------------------------------------------------  C — Sales Analytics ---------------------------------------------------------------------------

	//Display the highest-value and lowest-value sales.
	public static void DisplayHighestAndLowestSales(DataStore data)
	{
		var sales = data.Sales
			.Select(s =>
			{
				var products = data.Products
				.First(p => p.Id == s.ProductId);

				return new
				{
					SaleId = s.Id,
					ProductName = products.Name,
					TotalPrice = products.Price * s.Quantity
				};
			});

		var highestSale = sales
			.MaxBy(s => s.TotalPrice);

		var lowestSale = sales
			.MinBy(s => s.TotalPrice);
	}

	#endregion

	#region Additional Queries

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
	#endregion

}






