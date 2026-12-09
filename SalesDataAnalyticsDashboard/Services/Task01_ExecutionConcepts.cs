using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;

namespace SalesDataAnalyticsDashboard.Services;

public static class Task01_ExecutionConcepts
{
	//------------------------------------------------------- TASK_01 ---------------------------------------------------

	// 1. Demonstrate how a deferred query reacts
	private static void DemonstrateDeferredExecution()
	{
		Console.WriteLine("\n--- Deferred Execution ---");

		List<Customer> customers = new()
		{
			new(111, "Hamoza", "hamoza@gmail.com"),
			new(113, "Sasa", "sasa@gmail.com")        
		};

		var quey01 = customers
			.Where(c => c.Name.StartsWith("S"));

		Console.WriteLine("Query created.");

		customers.Add(new Customer(711, "Samsoma","som@gmail.com"));

		Console.WriteLine("Executing query...");

		Console.WriteLine("Data :");
		foreach (var item in quey01)
		{
			Console.WriteLine(item.Name);
		}

	}

	// 2. Demonstrate immediate execution using ToList.

	private static void DemonstrateImmediateExecution()
	{
		Console.WriteLine("\n--- Immediate Execution ---");

		List<Customer> customers = new()
		{
			new(111, "Hamoza", "hamoza@gmail.com"),
			new(113, "Sasa", "sasa@gmail.com")
		};

		var quey02 = customers
			.Where(c => c.Name.StartsWith("S"))
			.ToList();

		Console.WriteLine("Query created.");

		customers.Add(new Customer(711, "Samsoma", "som@gmail.com"));

		Console.WriteLine("Stored result...");

		Console.WriteLine("Data :");
		foreach (var item in quey02)
		{
			Console.WriteLine(item.Name);
		}

	}

	// 3. Demonstrate multiple enumeration.
	private static void DemonstrateMultipleEnumeration(DataStore data)
	{
		Console.WriteLine("\n--- Multiple Enumeration ---");

		var query03 = data.Customers
			.Where(c =>
			{
				Console.WriteLine($"Checking {c.Name}...");
				return c.Name.StartsWith("S");
			});

		Console.WriteLine("\nFirst iteration:");

		foreach (var customer in query03)
		{
			Console.WriteLine(customer.Name);
		}

		Console.WriteLine("\nSecond iteration:");

		foreach (var customer in query03)
		{
			Console.WriteLine(customer.Name);
		}
	}

	// 4. Demonstrate how a LINQ query captures an external variable.
	private static void DemonstrateCapturedVariables(DataStore dataStore)
	{
		Console.WriteLine("\n--- Captured Variables ---");

		string searchPrefix = "S";

		var query = dataStore.Customers.Where(
			c => c.Name.StartsWith(searchPrefix)
		);

		searchPrefix = "A";

		Console.WriteLine($"Current prefix: {searchPrefix}");

		foreach (var customer in query)
		{
			Console.WriteLine(customer.Name);
		}
	}

	// 5. Add a real query to the Sales Dashboard.
	private static void DemonstrateDashboardQuery(DataStore data)
	{
		Console.WriteLine("\n--- Dashboard Query ---");

		var expensiveProducts = data.Products
			.Where(product => product.Price >= 10000m)
			.ToList();

		foreach (var product in expensiveProducts)
		{
			Console.WriteLine($"{product.Name} - {product.Price}");
		}
	}


	// 6. Practice Problem 1:
	// Modify the source collection before executing a deferred query.
	private static void Practice01_DeferredQuery(DataStore data)
	{
		Console.WriteLine("\n--- Practice 01: Deferred Query ---");

		List<Product> products = new(data.Products);

		var query = products
			.Where(p => p.Price >= 10000m);

		products.Add(new Product(999, "Gaming PC", 1, 30000m));

		foreach (var product in query)
		{
			Console.WriteLine(product.Name);
		}
	}

	// 7. Practice Problem 2:
	// Compare deferred execution with immediate execution using ToArray.
	private static void Practice02_ToArray(DataStore data)
	{
		Console.WriteLine("\n--- Practice 02: ToArray ---");

		List<Product> products = new(data.Products);

		// ToArray executes the query immediately.
		Product[] result = products
			.Where(p => p.Price < 1000m)
			.ToArray();

		// Add a product after the query has been executed.
		products.Add(new Product(998, "Budget Mouse", 1, 300m));

		foreach (var product in result)
		{
			Console.WriteLine(product.Name);
		}
	}

	// 8. Practice Problem 3:
	// Observe how many times a deferred query is executed.
	private static void Practice03_MultipleEnumeration(DataStore data)
	{
		Console.WriteLine("\n--- Practice 03: Multiple Enumeration ---");

		var query = data.Sales
			.Where(s =>
			{
				Console.WriteLine($"Checking Sale {s.Id}");

				return s.Quantity >= 2;
			});

		Console.WriteLine("First enumeration:");

		foreach (var sale in query)
		{
			Console.WriteLine($"Sale ID: {sale.Id}");
		}

		Console.WriteLine("Second enumeration:");

		foreach (var sale in query)
		{
			Console.WriteLine($"Sale ID: {sale.Id}");
		}
	}

	// 9. Practice Problem 4:
	// Change a captured variable before query execution.
	private static void Practice04_CapturedVariable(DataStore data)
	{
		Console.WriteLine("\n--- Practice 04: Captured Variable ---");

		decimal minimumPrice = 1000m;

		var query = data.Products
			.Where(p => p.Price >= minimumPrice);

		minimumPrice = 20000m;

		Console.WriteLine($"Minimum price: {minimumPrice}");

		foreach (var product in query)
		{
			Console.WriteLine(product.Name);
		}
	}

	// 10. Practice Problem 5:
	// Write the same query using Method Syntax and Query Syntax.
	private static void Practice05_QuerySyntax(DataStore data)
	{
		Console.WriteLine("\n--- Practice 05: Method vs Query Syntax ---");

		// Method Syntax.
		var methodResult = data.Customers
			.Where(c => c.Name.StartsWith("S"));

		// Query Syntax.
		var queryResult =
			from customer in data.Customers
			where customer.Name.StartsWith("S")
			select customer;

		Console.WriteLine("Method Syntax:");

		foreach (var customer in methodResult)
		{
			Console.WriteLine(customer.Name);
		}

		Console.WriteLine("Query Syntax:");

		foreach (var customer in queryResult)
		{
			Console.WriteLine(customer.Name);
		}
	}

	// 11. Practice Problem 6:
	// Demonstrate that Any executes immediately and returns a bool.
	private static void Practice06_AnyExecution(DataStore data)
	{
		Console.WriteLine("\n--- Practice 06: Immediate Execution with Any ---");

		List<Product> products = new(data.Products);

		bool hasExpensiveProduct = products
			.Any(p => p.Price >= 30000m);

		products.Add(new Product(997, "Workstation", 1, 50000m));

		Console.WriteLine($"Has expensive product: {hasExpensiveProduct}");
	}



	public static void Run(DataStore data)
	{
		DemonstrateDeferredExecution();
		DemonstrateImmediateExecution();
		DemonstrateMultipleEnumeration(data);
		DemonstrateCapturedVariables(data);
		DemonstrateDashboardQuery(data);


		Practice01_DeferredQuery(data);
		Practice02_ToArray(data);
		Practice03_MultipleEnumeration(data);
		Practice04_CapturedVariable(data);
		Practice05_QuerySyntax(data);
		Practice06_AnyExecution(data);
	}
}
	
