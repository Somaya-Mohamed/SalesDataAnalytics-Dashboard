
using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;
using SalesDataAnalyticsDashboard.Services;
using SalesDataAnalyticsDashboard.Services.Tasks_Practice;
using System.Collections.Generic;
using System.Globalization;
using System;

namespace SalesDataAnalyticsDashboard.UI;

public class ConsoleMenu
{
	private readonly DataStore _data;

	public ConsoleMenu(DataStore data)
	{
		_data = data;
	}

	// Main application menu.
	public void Run()
	{
		bool isRunning = true;

		while (isRunning)
		{
			ClearConsole();
			DisplayHeader("SALES ANALYTICS SYSTEM");

			WriteOption("1", "Sales Dashboard");
			WriteOption("2", "LINQ Practice Lab");
			WriteOption("0", "Exit");

			Console.WriteLine();
			WritePrompt("Select an option: ");

			string? choice = Console.ReadLine()?.Trim();

			switch (choice)
			{
				case "1":
					ShowDashboardMenu();
					break;

				case "2":
					ShowPracticeMenu();
					break;

				case "0":
					isRunning = false;
					WriteSuccess("\nThank you for using Sales Analytics System!");
					break;

				default:
					WriteError("\nInvalid option. Please try again.");
					Pause();
					break;
			}
		}
	}

	// Dashboard menu.
	private void ShowDashboardMenu()
	{
		bool goBack = false;

		while (!goBack)
		{
			ClearConsole();
			DisplayHeader("SALES DASHBOARD");

			WriteOption("1", "A - Sales Reports");
			WriteOption("2", "B - Sales Search & Filtering");
			WriteOption("3", "C - Sales Analytics");
			WriteOption("4", "D - Report Management");
			WriteOption("5", "More Queries");
			WriteOption("0", "Back to Main Menu");

			Console.WriteLine();
			WritePrompt("Select an option: ");

			string? choice = Console.ReadLine()?.Trim();

			switch (choice)
			{
				case "1":
					DisplaySalesReportMenu();
					break;

				case "2":
					ShowSalesSearchMenu();
					break;

				case "3":
					ShowSalesAnalyticsMenu();
					break;

				case "4":
					{
						int pageNumber = ReadInt("Enter page number: ");
						int pageSize = ReadInt("Enter page size: ");

						DashboardService.DisplayPaginatedSalesReport(_data, pageNumber, pageSize);
						Pause();
						break;
					}

				case "5":
					ShowMoreQueriesMenu();
					break;

				case "0":
					goBack = true;
					break;

				default:
					WriteError("Invalid option. Please try again.");
					Pause();
					break;
			}
		}
	}

	//A
	private void DisplaySalesReportMenu()
	{
		bool goBack = false;

		while (!goBack)
		{
			ClearConsole();
			DisplayHeader("A - SALES REPORTS");

			WriteOption("1", "Sort By Revenue (Highest to Lowest)");
			WriteOption("2", "Sort By Quantity (Highest to Lowest)");
			WriteOption("3", "Sort By Date (Newest to Oldest)");
			WriteOption("0", "Back to Dashboard");

			Console.WriteLine();
			int choice = ReadInt("Choose sorting option: ");

			SalesSortOption sortOption;

			switch (choice)
			{
				case 1:
					sortOption = SalesSortOption.Revenue;
					break;

				case 2:
					sortOption = SalesSortOption.Quantity;
					break;

				case 3:
					sortOption = SalesSortOption.Date;
					break;

				case 0:
					goBack = true;
					continue;

				default:
					WriteError("Invalid sorting option.");
					Pause();
					continue;
			}

			ClearConsole();
			DashboardService.DisplaySalesReport(_data, sortOption);
			Pause();
		}
	}

	//B
	private void ShowSalesSearchMenu()
	{
		bool goBack = false;

		while (!goBack)
		{
			ClearConsole();
			DisplayHeader("B - SALES SEARCH & FILTERING");

			WriteOption("1", "Search Sales By Customer");
			WriteOption("2", "Search Sales By Product");
			WriteOption("3", "Search Sales By Category");
			WriteOption("4", "Filter Sales By Date Range");
			WriteOption("0", "Back to Dashboard");

			Console.WriteLine();
			int choice = ReadInt("Select an option: ");

			switch (choice)
			{
				case 1:
					int customerId = ReadInt("\nEnter customer ID: ");

					ClearConsole();
					DashboardService.DisplaySalesByCustomer(
						_data, customerId);

					Pause();
					break;

				case 2:
					int productId = ReadInt("\nEnter product ID: ");

					ClearConsole();
					DashboardService.DisplaySalesByProduct(
						_data, productId);

					Pause();
					break;

				case 3:
					int categoryId = ReadInt("\nEnter category ID: ");

					ClearConsole();
					DashboardService.DisplaySalesByCategory(
						_data, categoryId);

					Pause();
					break;

				case 4:
					DateTime startDate = ReadDate("\nEnter start date (dd/MM/yyyy): ");
					DateTime endDate = ReadDate("Enter end date (dd/MM/yyyy): ");

					if (endDate.Date < startDate.Date)
					{
						WriteError("End date cannot be earlier than start date.");
						Pause();
						break;
					}

					ClearConsole();
					DashboardService.DisplaySalesByDateRange(
						_data, startDate, endDate);

					Pause();
					break;

				case 0:
					goBack = true;
					break;

				default:
					WriteError("Invalid option.");
					Pause();
					break;
			}
		}
	}

	// C 
	private void ShowSalesAnalyticsMenu()
	{
		bool goBack = false;

		while (!goBack)
		{
			ClearConsole();
			DisplayHeader("C - SALES ANALYTICS");

			WriteOption("1", "Highest and Lowest Sales");
			WriteOption("2", "Total Revenue and Average Order Value");
			WriteOption("3", "Revenue By Category");
			WriteOption("4", "Revenue Per Customer");
			WriteOption("5", "Sales With Customer And Product Details");
			WriteOption("6", "Top Selling Products");
			WriteOption("7", "Customers Without Purchases");
			WriteOption("8", "Analytics Summary");
			WriteOption("0", "Back");

			int choice = ReadInt("Select an option: ");

			ClearConsole();

			switch (choice)
			{
				case 1:
					DashboardService.DisplayHighestAndLowestSales(_data);
					break;

				case 2:
					DashboardService.TotalRevenueAndAverageOrderValue(_data);
					break;

				case 3:
					DashboardService.DisplayRevenueByCategory(_data);
					break;

				case 4:
					DashboardService.DisplayRevenuePerCustomer(_data);
					break;

				case 5:
					DashboardService.DisplaySalesWithCustomerAndProduct(_data);
					break;

				case 6:
					DashboardService.DisplayTopSellingProducts(_data);
					break;

				case 7:
					DashboardService.DisplayCustomersWithoutPurchases(_data);
					break;

				case 8:
					DashboardService.DisplayAnalyticsSummary(_data);
					break;

				case 0:
					goBack = true;
					continue;

				default:
					WriteError("Invalid option.");
					break;
			}

			if (!goBack)
				Pause();
		}
	}

	// LINQ practice menu.
	private void ShowPracticeMenu()
	{
		bool goBack = false;

		while (!goBack)
		{
			ClearConsole();
			DisplayHeader("LINQ PRACTICE LAB");

			WriteOption("1", "Task 01 - Execution Concepts");
			WriteOption("2", "Task 02 - Filtering & Quantifiers");
			WriteOption("0", "Back to Main Menu");

			Console.WriteLine();
			WritePrompt("Select a task: ");

			string? choice = Console.ReadLine()?.Trim();

			switch (choice)
			{
				case "1":
					ClearConsole();
					DisplayHeader("TASK 01 - EXECUTION CONCEPTS");

					Task01_ExecutionConcepts.Run(_data);

					Pause();
					break;

				case "2":
					ClearConsole();
					DisplayHeader("TASK 02 - FILTERING & QUANTIFIERS");

					Task02_FilteringAndQuantifiers.Run(_data);

					Pause();
					break;

				case "0":
					goBack = true;
					break;

				default:
					WriteError("\nInvalid option. Please try again.");
					Pause();
					break;
			}
		}
	}

	private void ShowMoreQueriesMenu()
	{
		bool goBack = false;

		while (!goBack)
		{
			ClearConsole();
			DisplayHeader("MORE QUERIES");

			WriteOption("1", "Display Expensive Products");
			WriteOption("2", "Filter Sales By Amount");
			WriteOption("3", "Display Customers With Purchases");
			WriteOption("0", "Back to Dashboard");

			Console.WriteLine();
			int choice = ReadInt("Select an option: ");

			switch (choice)
			{
				case 1:
					decimal minimumPrice = ReadDecimal(
						"\nEnter minimum product price: ");

					Console.WriteLine();
					DashboardService.DisplayExpensiveProducts(
						_data, minimumPrice);

					Pause();
					break;

				case 2:
					decimal amount = ReadDecimal(
						"\nEnter minimum sale amount: ");

					Console.WriteLine();
					DashboardService.FilterSalesAboveAmount(
						_data, amount);

					Pause();
					break;

				case 3:
					Console.WriteLine();
					DashboardService.DisplayCustomersWithPurchases(_data);

					Pause();
					break;

				case 0:
					goBack = true;
					break;

				default:
					WriteError("Invalid option.");
					Pause();
					break;
			}
		}
	}

	// Display a formatted application header.
	private static void DisplayHeader(string title)
	{
		Console.ForegroundColor = ConsoleColor.Cyan;

		Console.WriteLine("==================================================");
		Console.WriteLine($"              {title}");
		Console.WriteLine("==================================================");

		Console.ResetColor();
		Console.WriteLine();
	}

	// Display a colored menu option.
	private static void WriteOption(string number, string description)
	{
		Console.ForegroundColor = ConsoleColor.Green;
		Console.Write($"  [{number}] ");

		Console.ForegroundColor = ConsoleColor.White;
		Console.WriteLine(description);

		Console.ResetColor();
	}

	// Display an input prompt.
	private static void WritePrompt(string message)
	{
		Console.ForegroundColor = ConsoleColor.Yellow;
		Console.Write(message);
		Console.ResetColor();
	}

	// Display a success message.
	private static void WriteSuccess(string message)
	{
		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine(message);
		Console.ResetColor();
	}

	// Display an error message.
	private static void WriteError(string message)
	{
		Console.ForegroundColor = ConsoleColor.Red;
		Console.WriteLine(message);
		Console.ResetColor();
	}

	// Pause execution until the user presses Enter.
	private static void Pause()
	{
		Console.WriteLine();
		Console.ForegroundColor = ConsoleColor.DarkGray;
		Console.Write("Press Enter to continue...");
		Console.ResetColor();

		Console.ReadLine();
	}

	// Read a valid decimal value from the user.
	private static decimal ReadDecimal(string message)
	{
		while (true)
		{
			WritePrompt(message);

			if (decimal.TryParse(Console.ReadLine(), out decimal value)
				&& value >= 0)
			{
				return value;
			}

			WriteError("Please enter a valid non-negative number.");
		}
	}

	// Read a valid integer value from the user.
	private static int ReadInt(string message)
	{
		while (true)
		{
			WritePrompt(message);

			if (int.TryParse(Console.ReadLine(), out int value))
			{
				return value;
			}

			WriteError("Invalid ID. Please enter a valid integer.");
		}
	}

	// Read a valid date value from the user.
	private static DateTime ReadDate(string message)
	{
		while (true)
		{
			WritePrompt(message);

			if (DateTime.TryParseExact(
				Console.ReadLine(),
				"dd/MM/yyyy",
				CultureInfo.InvariantCulture,
				DateTimeStyles.None,
				out DateTime value))
			{
				return value;
			}

			WriteError("Invalid date. Please enter a date in dd/MM/yyyy format.");
		}
	}

	// Clear the console only when output is not redirected.
	private static void ClearConsole()
	{
		if (!Console.IsOutputRedirected)
		{
			Console.Clear();
		}
	}
}
