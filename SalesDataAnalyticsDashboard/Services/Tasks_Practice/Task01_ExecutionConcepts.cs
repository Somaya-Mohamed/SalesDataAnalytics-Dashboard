using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;

namespace SalesDataAnalyticsDashboard.Services.Tasks_Practice;

public static class Task01_ExecutionConcepts
{
	// 1. Demonstrate deferred execution.
	public static void DemonstrateDeferredExecution()
	{
		Console.WriteLine("\n--- Deferred Execution ---");

		List<Customer> customers = new()
		{
			new(111, "Hamoza", "hamoza@gmail.com"),
			new(113, "Sasa", "sasa@gmail.com")
		};

		var query = customers
			.Where(c => c.Name.StartsWith("S"));

		Console.WriteLine("Query created.");

		customers.Add(new Customer(711, "Samsoma", "som@gmail.com"));

		Console.WriteLine("Executing query...");

		foreach (var customer in query)
		{
			Console.WriteLine(customer.Name);
		}
	}

	// 2. Demonstrate immediate execution using ToList.
	public static void DemonstrateImmediateExecution()
	{
		Console.WriteLine("\n--- Immediate Execution ---");

		List<Customer> customers = new()
		{
			new(111, "Hamoza", "hamoza@gmail.com"),
			new(113, "Sasa", "sasa@gmail.com")
		};

		var query = customers
			.Where(c => c.Name.StartsWith("S"))
			.ToList();

		Console.WriteLine("Query executed and result stored.");

		customers.Add(new Customer(711, "Samsoma", "som@gmail.com"));

		foreach (var customer in query)
		{
			Console.WriteLine(customer.Name);
		}
	}

	// 3. Demonstrate multiple enumeration.
	public static void DemonstrateMultipleEnumeration(DataStore data)
	{
		Console.WriteLine("\n--- Multiple Enumeration ---");

		var query = data.Customers
			.Where(c =>
			{
				Console.WriteLine($"Checking {c.Name}...");
				return c.Name.StartsWith("S");
			});

		Console.WriteLine("\nFirst iteration:");

		foreach (var customer in query)
		{
			Console.WriteLine(customer.Name);
		}

		Console.WriteLine("\nSecond iteration:");

		foreach (var customer in query)
		{
			Console.WriteLine(customer.Name);
		}
	}

	// 4. Demonstrate captured variables.
	public static void DemonstrateCapturedVariables(DataStore data)
	{
		Console.WriteLine("\n--- Captured Variables ---");

		string searchPrefix = "S";

		var query = data.Customers
			.Where(c => c.Name.StartsWith(searchPrefix));

		searchPrefix = "A";

		Console.WriteLine($"Current prefix: {searchPrefix}");

		foreach (var customer in query)
		{
			Console.WriteLine(customer.Name);
		}
	}

	// 5. Practice: Modify the source collection before executing a deferred query.
	public static void Practice01_DeferredQuery(DataStore data)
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

	// 6. Practice: Compare deferred execution with immediate execution using ToArray.
	public static void Practice02_ToArray(DataStore data)
	{
		Console.WriteLine("\n--- Practice 02: ToArray ---");

		List<Product> products = new(data.Products);

		Product[] result = products
			.Where(p => p.Price < 1000m)
			.ToArray();

		products.Add(new Product(998, "Budget Mouse", 1, 300m));

		foreach (var product in result)
		{
			Console.WriteLine(product.Name);
		}
	}

	// 7. Practice: Observe multiple enumeration.
	public static void Practice03_MultipleEnumeration(DataStore data)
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

	// 8. Practice: Change a captured variable before query execution.
	public static void Practice04_CapturedVariable(DataStore data)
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

	// 9. Practice: Compare Method Syntax and Query Syntax.
	public static void Practice05_QuerySyntax(DataStore data)
	{
		Console.WriteLine("\n--- Practice 05: Method vs Query Syntax ---");

		var methodResult = data.Customers
			.Where(c => c.Name.StartsWith("S"));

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

	// 10. Practice: Demonstrate that Any executes immediately.
	public static void Practice06_AnyExecution(DataStore data)
	{
		Console.WriteLine("\n--- Practice 06: Any Execution ---");

		List<Product> products = new(data.Products);

		bool hasExpensiveProduct = products
			.Any(p => p.Price >= 30000m);

		products.Add(new Product(997, "Workstation", 1, 50000m));

		Console.WriteLine($"Has expensive product: {hasExpensiveProduct}");
	}

	// Run all Task 01 examples and practice problems.
	public static void Run(DataStore data)
	{
		DemonstrateDeferredExecution();
		DemonstrateImmediateExecution();
		DemonstrateMultipleEnumeration(data);
		DemonstrateCapturedVariables(data);

		Practice01_DeferredQuery(data);
		Practice02_ToArray(data);
		Practice03_MultipleEnumeration(data);
		Practice04_CapturedVariable(data);
		Practice05_QuerySyntax(data);
		Practice06_AnyExecution(data);
	}
}
