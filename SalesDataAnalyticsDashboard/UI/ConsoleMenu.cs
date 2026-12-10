
using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;
using SalesDataAnalyticsDashboard.Services;
using SalesDataAnalyticsDashboard.Services.Tasks_Practice;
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
			Console.Clear();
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
			Console.Clear();
			DisplayHeader("SALES DASHBOARD");

			WriteOption("1", "Display Expensive Products");
			WriteOption("2", "Filter Sales By Amount");
			WriteOption("3", "Display Customers With Purchases");
			WriteOption("4", "Find Sales By Customer");
			WriteOption("5", "Display Sales Report");
			WriteOption("0", "Back to Main Menu");

			Console.WriteLine();
			WritePrompt("Select an option: ");

			string? choice = Console.ReadLine()?.Trim();

			switch (choice)
			{
				case "1":
					decimal minimumPrice = ReadDecimal(
						"\nEnter minimum product price: ");

					Console.WriteLine();
					DashboardService.DisplayExpensiveProducts(
						_data, minimumPrice);

					Pause();
					break;

				case "2":
					decimal amount = ReadDecimal(
						"\nEnter minimum sale amount: ");

					Console.WriteLine();
					DashboardService.FilterSalesAboveAmount(
						_data, amount);

					Pause();
					break;

				case "3":
					Console.WriteLine();
					DashboardService.DisplayCustomersWithPurchases(_data);

					Pause();
					break;

				case "4":
					int customerId = ReadInt(
						"\nEnter customer ID: ");

					Console.WriteLine();
					DashboardService.DisplayCustomerSales(
						_data, customerId);

					Pause();
					break;

				case "5":
					DisplaySalesReportMenu(_data);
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

	private static void DisplaySalesReportMenu(DataStore data)
	{
		Console.WriteLine("\n========== SALES REPORT ==========");
		Console.WriteLine("1. Sort By Revenue");
		Console.WriteLine("2. Sort By Quantity");
		Console.WriteLine("3. Sort By Date");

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

			default:
				WriteError("Invalid sorting option.");
				Pause();
				return;
		}

		DashboardService.DisplaySalesReport(data, sortOption);

		Pause();
	}

	// LINQ practice menu.
	private void ShowPracticeMenu()
	{
		bool goBack = false;

		while (!goBack)
		{
			Console.Clear();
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
					Console.Clear();
					DisplayHeader("TASK 01 - EXECUTION CONCEPTS");

					Task01_ExecutionConcepts.Run(_data);

					Pause();
					break;

				case "2":
					Console.Clear();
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

			if (decimal.TryParse(Console.ReadLine(), out decimal value))
			{
				return value;
			}

			WriteError("Invalid number. Please enter a valid decimal value.");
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
}
