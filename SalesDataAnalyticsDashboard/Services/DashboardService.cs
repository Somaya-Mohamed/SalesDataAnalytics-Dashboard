using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;
using System;
using System.Linq;
using System.Runtime.ConstrainedExecution;

namespace SalesDataAnalyticsDashboard.Services; 

public static class DashboardService
{
	#region Shared Methods

	// Build SalesReportDto objects from a collection of sales.
	private static List<SalesReportDto> BuildSalesReport(DataStore data, IEnumerable<Sale> sales)
	{
		return sales
			.Select(s =>
			{
				var customer = data.Customers
					.First(c => c.Id == s.CustomerId);

				var product = data.Products
					.First(p => p.Id == s.ProductId);

				return new SalesReportDto(
					s.Id,
					customer.Name,
					product.Name,
					s.Quantity,
					product.Price,
					product.Price * s.Quantity,
					s.SaleDate
				);
			})
			.ToList();
	}

	// Display a collection of SalesReportDto objects.
	private static void DisplaySalesReportDto(IEnumerable<SalesReportDto> sales, string reportTitle)
	{
		Console.WriteLine($"\n========== {reportTitle} ==========\n");

		Console.WriteLine(
			"ID".PadRight(8) +
			"CUSTOMER".PadRight(18) +
			"PRODUCT".PadRight(18) +
			"UNIT PRICE".PadRight(15) +
			"QTY".PadRight(8) +
			"TOTAL".PadRight(15) +
			"DATE");

		Console.WriteLine(new string('-', 100));

		bool hasSales = false;

		foreach (var sale in sales)
		{
			hasSales = true;

			Console.WriteLine(
				sale.SaleId.ToString().PadRight(8) +
				sale.CustomerName.PadRight(18) +
				sale.ProductName.PadRight(18) +
				sale.UnitPrice.ToString("N2").PadRight(15) +
				sale.ProductQuantity.ToString().PadRight(8) +
				sale.Total.ToString("N2").PadRight(15) +
				sale.SaleDate.ToString("dd/MM/yyyy"));
		}

		if (!hasSales)
		{
			Console.WriteLine("No sales found.");
		}

		Console.WriteLine(new string('-', 100));
	}

	// Build and display filtered sales.
	private static void DisplayFilteredSales(DataStore data, IEnumerable<Sale> sales, string reportTitle)
	{
		var salesReport = BuildSalesReport(data, sales);

		DisplaySalesReportDto(salesReport, reportTitle);
	}

	#endregion

	#region A - Sales Reports

	// Display Sales Report and sort by Revenue, Quantity, or Date.
	public static void DisplaySalesReport(DataStore data, SalesSortOption sortOption)
	{
		var salesReport = BuildSalesReport(data, data.Sales);

		switch (sortOption)
		{
			case SalesSortOption.Revenue:
				salesReport = salesReport
					.OrderByDescending(s => s.Total)
					.ThenByDescending(s => s.SaleDate)
					.ToList();
				break;

			case SalesSortOption.Quantity:
				salesReport = salesReport
					.OrderByDescending(s => s.ProductQuantity)
					.ThenByDescending(s => s.Total)
					.ToList();
				break;

			case SalesSortOption.Date:
				salesReport = salesReport
					.OrderByDescending(s => s.SaleDate)
					.ThenByDescending(s => s.Total)
					.ToList();
				break;
		}

		DisplaySalesReportDto(salesReport, "SALES REPORT");
	}

	#endregion

	#region B - Sales Search & Filtering

	// Search sales by customer.
	public static void DisplaySalesByCustomer(DataStore data, int customerId)
	{
		var customer = data.Customers
			.FirstOrDefault(c => c.Id == customerId);

		if (customer == null)
		{
			Console.WriteLine("Customer Not Found.");
			return;
		}

		var sales = data.Sales
			.Where(s => s.CustomerId == customerId);

		DisplayFilteredSales(data, sales, $"Sales for {customer.Name}");
	}

	// Search sales by product.
	public static void DisplaySalesByProduct(DataStore data, int productId)
	{
		var product = data.Products
			.FirstOrDefault(p => p.Id == productId);

		if (product == null)
		{
			Console.WriteLine("Product Not Found :).");
			return;
		}

		var sales = data.Sales
			.Where(s => s.ProductId == productId);

		DisplayFilteredSales(data, sales, $"Sales for {product.Name}");
	}

	// Search sales by category.
	public static void DisplaySalesByCategory(DataStore data, int categoryId)
	{
		var category = data.Categories
			.FirstOrDefault(c => c.Id == categoryId);

		if (category == null)
		{
			Console.WriteLine("Category Not Found.");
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
			.Where(s =>
				s.SaleDate.Date >= startDate.Date &&
				s.SaleDate.Date <= endDate.Date);

		DisplayFilteredSales(data, sales, $"Sales from {startDate:dd/MM/yyyy} to {endDate:dd/MM/yyyy}");
	}

	#endregion

	#region C - Sales Analytics

	// Display the highest-value and lowest-value sales.
	public static void DisplayHighestAndLowestSales(DataStore data)
	{
		var salesReport = BuildSalesReport(data, data.Sales);

		if (salesReport.Count == 0)
		{
			Console.WriteLine("There are no sales available.");
			return;
		}

		var highestSale = salesReport
			.MaxBy(s => s.Total);

		var lowestSale = salesReport
			.MinBy(s => s.Total);

		if (highestSale == null || lowestSale == null)
		{
			Console.WriteLine("Unable to calculate sales extremes.");
			return;
		}

		DisplaySalesReportDto(new[] { highestSale }, "HIGHEST VALUE SALE");

		DisplaySalesReportDto(new[] { lowestSale }, "LOWEST VALUE SALE");
	}

	// Calculate total revenue and average order value.
	public static void TotalRevenueAndAverageOrderValue(DataStore data)
	{
		var salesReport = BuildSalesReport(data, data.Sales);

		if (salesReport.Count == 0)
		{
			Console.WriteLine("There are no sales available.");
			return;
		}

		decimal totalRevenue = salesReport
			.Sum(s => s.Total);

		decimal averageOrderValue = salesReport
			.Average(s => s.Total);

		Console.WriteLine("\n========== SALES REVENUE ANALYTICS ==========\n");

		Console.WriteLine($"Total Revenue: {totalRevenue:N2}");
		Console.WriteLine($"Average Order Value: {averageOrderValue:N2}");

		Console.WriteLine(new string('-', 48));
	}

	// Group sales by product category (Revenue By Category)
	public static void DisplayRevenueByCategory(DataStore data)
	{
		var categoryRevenue = data.Sales
			.Join(
			data.Products,
			sale => sale.ProductId,
			product => product.Id,
			(sale, product) => new
			{
				ProductId = product.Id,
				ProductName = product.Name,
				CategorId = product.CategoryId,
				ProductPrice = product.Price,
				ProductQuantity = sale.Quantity,
				Revenue = sale.Quantity * product.Price
			})

			.Join(
			data.Categories,
			outer => outer.CategorId,
			category => category.Id,
			(outer, category) => new
			{
				CategoryName = category.Name,
				Revenues = outer.Revenue
			})

			.GroupBy(outer => outer.CategoryName)

			.Select(group => new
			{
				CategoryName = group.Key,
				TotalRevenue = group.Sum(g => g.Revenues)
			})
			
			.OrderByDescending(final => final.TotalRevenue)
			.ToList();


		Console.WriteLine("\nRevenue By Category");
		Console.WriteLine("--------------------------------");

		foreach (var item in categoryRevenue)
		{
			Console.WriteLine(
				$"{item.CategoryName,-15} {item.TotalRevenue,12:C}");
		}

	}

	// Calculate revenue per customer.
	public static void DisplayRevenuePerCustomer(DataStore data)
	{
		var salesWithRevenue = data.Sales
			.Join(
			data.Products,
			sale => sale.ProductId,
			product => product.Id,
			(sale, product) => new
			{
				CustoomerId = sale.CustomerId,
				TotalRevenue = sale.Quantity * product.Price
			});

		var customerRevenue = data.Customers
			.GroupJoin(
			salesWithRevenue,
			customer => customer.Id,
			salesRev => salesRev.CustoomerId,
			(cust, salles) => new
			{
				CustomerName = cust.Name,
				TotalReven = salles.Sum(sale => sale.TotalRevenue),
				PurchaseCount = salles.Count()
			})

		   .OrderByDescending(outer => outer.TotalReven)
		   .ToList();

		Console.WriteLine("\nRevenue Per Customer");
		Console.WriteLine("--------------------------------");

		foreach (var customer in customerRevenue)
		{
			Console.WriteLine(
				$"{customer.CustomerName,-15} " +
				$"Revenue: {customer.TotalReven,12:C} " +
				$"Purchases: {customer.PurchaseCount}");
		}
	}

	// Join sales with customer and product information.
	public static void DisplaySalesWithCustomerAndProduct(DataStore data)
	{
		var salesReport = data.Sales
			.Join(
			data.Customers,
			sale => sale.CustomerId,
			customer => customer.Id,
			(sale, customer) => new
			{
				Sale = sale,
				CustomerName = customer.Name
			})

			.Join(
			data.Products,
			outer => outer.Sale.ProductId,
			product => product.Id,
			(outer, product) => new SalesReportDto
			(
				outer.Sale.Id,
				outer.CustomerName,
				product.Name,
				outer.Sale.Quantity,
				product.Price,
				product.Price * outer.Sale.Quantity,
				outer.Sale.SaleDate
			))

			.OrderByDescending(sale => sale.SaleDate)
		    .ThenBy(sale => sale.SaleId)
		    .ToList();

		Console.WriteLine("\nSales With Customer And Product Details");
		Console.WriteLine("------------------------------------------------------------");

		if (!salesReport.Any())
		{
			Console.WriteLine("No sales records available.");
			return;
		}

		DisplaySalesReportDto(salesReport, "Sales Report");
	}

	// Find the top - selling products.
	public static void DisplayTopSellingProducts(DataStore data)
	{
		var ProductSales = data.Sales
			.Join(
			data.Products,
			sale => sale.ProductId,
			product => product.Id,
			(sale, product) => new
			{
				ProductId = product.Id,
				ProductName = product.Name,
				ProductQuantity = sale.Quantity,
				Revenue = product.Price * sale.Quantity
			})

			.GroupBy(outer => new
			{
				outer.ProductId,
				outer.ProductName
			})

			.Select(outer => new
			{
				ProductId = outer.Key.ProductId,
				ProductName = outer.Key.ProductName,
				TotalQuantity = outer.Sum(item => item.ProductQuantity),
				TotalRevenue = outer.Sum(item => item.Revenue)
			})
			.ToList();

		var topByQuantity = ProductSales
			.OrderByDescending(item => item.TotalQuantity)
			.FirstOrDefault();

		var topByRevenue = ProductSales
			.OrderByDescending(item => item.TotalRevenue)
			.FirstOrDefault();

		Console.WriteLine("\nTop Selling Products");
		Console.WriteLine("--------------------------------");

		if (topByQuantity != null)
		{
			Console.WriteLine(
				$"Top By Quantity: {topByQuantity.ProductName} " +
				$"({topByQuantity.TotalQuantity} units)");
		}

		if (topByRevenue != null)
		{
			Console.WriteLine(
				$"Top By Revenue: {topByRevenue.ProductName} " +
				$"({topByRevenue.TotalRevenue:C})");
		}

	}

	// Display customers who have never made a purchase.
	public static void DisplayCustomersWithoutPurchases(DataStore data)
	{
		var customersWithoutPurchases = data.Customers
			.GroupJoin(
			data.Sales,
			customer => customer.Id,
			sale => sale.CustomerId,
			(customer, sale) => new
			{
				Customers = customer,
				Sales = sale
			})

			.SelectMany(
			outer => outer.Sales.DefaultIfEmpty(),
			(outer, sale) => new
			{
				Customerr = outer.Customers,
				Salle = sale
			})

			.Where(outer => outer.Salle == null)
			.Select(outer => outer.Customerr)
			.ToList();

		Console.WriteLine("\nCustomers Without Purchases");
		Console.WriteLine("--------------------------------");

		if (!customersWithoutPurchases.Any())
		{
			Console.WriteLine("All customers have made purchases.");
			return;
		}

		foreach (var customer in customersWithoutPurchases)
		{
			Console.WriteLine(
				$"{customer.Name,-15} Purchases: 0 | Revenue: 0");
		}
	}

	// Display a summary of the dashboard analytics.
	public static void DisplayAnalyticsSummary(DataStore data)
	{
		var salesReport = BuildSalesReport(data, data.Sales);

		if (salesReport.Count == 0)
		{
			Console.WriteLine("No sales data available.");
			return;
		}

		int totalSales = salesReport.Count;

		decimal totalRevenue = salesReport.Sum(s => s.Total);

		decimal averageOrderValue = salesReport.Average(s => s.Total);

		var highestSale = salesReport.MaxBy(s => s.Total);
		var lowestSale = salesReport.MinBy(s => s.Total);

		int totalCustomers = data.Customers.Count;

		int customersWithPurchases = data.Customers
			.Count(customer => data.Sales
			.Any(sale => sale.CustomerId == customer.Id));

		int customersWithoutPurchases =
			totalCustomers - customersWithPurchases;

		Console.WriteLine("\n========== Analytics Summary ==========");

		Console.WriteLine($"Total Sales: {totalSales}");
		Console.WriteLine($"Total Revenue: {totalRevenue:C}");
		Console.WriteLine($"Average Order Value: {averageOrderValue:C}");

		Console.WriteLine($"Highest Sale: {highestSale!.Total:C} (Sale ID: {highestSale.SaleId})");

		Console.WriteLine($"Lowest Sale: {lowestSale!.Total:C} (Sale ID: {lowestSale.SaleId})");

		Console.WriteLine($"Total Customers: {totalCustomers}");
		Console.WriteLine($"Customers With Purchases: {customersWithPurchases}");
		Console.WriteLine($"Customers Without Purchases: {customersWithoutPurchases}");
		Console.WriteLine($"Total Products: {data.Products.Count}");

		Console.WriteLine("=======================================");
	}

	#endregion

	#region D — Pagination

	// Implement pagination for large sales reports.
	public static void DisplayPaginatedSalesReport(DataStore data, int pageNumber, int pageSize)
	{
		if (pageNumber < 1)
		{
			Console.WriteLine("Page number must be greater than zero.");
			return;
		}

		if (pageSize < 1)
		{
			Console.WriteLine("Page size must be greater than zero.");
			return;
		}

		var salesReport = BuildSalesReport(data, data.Sales);

		int totalRecords = salesReport.Count;

		if (totalRecords == 0)
		{
			Console.WriteLine("No sales records available.");
			return;
		}

 		int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

 		if (pageNumber > totalPages)
		{
			Console.WriteLine(
				$"Invalid page. Available pages: 1 to {totalPages}.");
			return;
		}

 		int recordsToSkip = (pageNumber - 1) * pageSize;

 		var page = salesReport
			.OrderByDescending(s => s.SaleDate)
			.ThenBy(s => s.SaleId)
			.Skip(recordsToSkip)
			.Take(pageSize)
			.ToList();

		Console.WriteLine("\n========== PAGINATED SALES REPORT ==========");

		Console.WriteLine($"Page: {pageNumber} / {totalPages}");
		Console.WriteLine($"Total Records: {totalRecords}");
		Console.WriteLine($"Page Size: {pageSize}");

		Console.WriteLine("--------------------------------------------");

		DisplaySalesReportDto(page, "Sales Report");

		Console.WriteLine("--------------------------------------------");
		Console.WriteLine(
			$"Showing {page.Count} record(s) on page {pageNumber}.");
	}

	#endregion

	#region Additional Queries

	// Display products whose prices exceed a specified amount.
	public static void DisplayExpensiveProducts(DataStore data, decimal minimumPrice)
	{
		var products = data.Products
			.Where(p => p.Price > minimumPrice);

		Console.WriteLine($"\nProducts above {minimumPrice:N2}:");

		foreach (var product in products)
		{
			Console.WriteLine(
				$"Product ID: {product.Id}, " +
				$"Name: {product.Name}, " +
				$"Price: {product.Price:N2}");
		}
	}

	// Display sales whose total amount exceeds a specified amount.
	public static void FilterSalesAboveAmount(DataStore data, decimal amount)
	{
		var sales = data.Sales
			.Where(s =>
			{
				var product = data.Products
					.First(p => p.Id == s.ProductId);

				return product.Price * s.Quantity > amount;
			});

		Console.WriteLine($"\nSales above {amount:N2}:");

		bool hasSales = false;

		foreach (var sale in sales)
		{
			hasSales = true;

			var product = data.Products
				.First(p => p.Id == sale.ProductId);

			decimal totalAmount = product.Price * sale.Quantity;

			Console.WriteLine(
				$"Sale ID: {sale.Id}, " +
				$"Product: {product.Name}, " +
				$"Quantity: {sale.Quantity}, " +
				$"Total Amount: {totalAmount:N2}");
		}

		if (!hasSales)
		{
			Console.WriteLine("No sales found.");
		}
	}

	// Display customers who have at least one purchase.
	public static void DisplayCustomersWithPurchases(DataStore data)
	{
		var customers = data.Customers
			.Where(c => data.Sales.Any(s => s.CustomerId == c.Id));

		Console.WriteLine("\nCustomers With Purchases:");

		bool hasCustomers = false;

		foreach (var customer in customers)
		{
			hasCustomers = true;

			Console.WriteLine(
				$"Customer ID: {customer.Id}, Name: {customer.Name}");
		}

		if (!hasCustomers)
		{
			Console.WriteLine("No customers with purchases found.");
		}
	}

	#endregion
}