using SalesDataAnalyticsDashboard.Models;

namespace SalesDataAnalyticsDashboard.Data;

public class DataStore
{
	// Stores all customers in the system. :)
	public List<Customer> Customers { get; } = new()
	{
		new Customer(1, "Sara", "sara@gmail.com"),
		new Customer(2, "Ahmed", "ahmed@gmail.com"),
		new Customer(3, "Mona", "mona@gmail.com"),
		new Customer(4, "Omar", "omar@gmail.com"),
		new Customer(5, "Nada", "nada@gmail.com")
	};

	// Stores all product categories. :)
	public List<Category> Categories { get; } = new()
	{
		new Category(1, "Electronics"),
		new Category(2, "Books"),
		new Category(3, "Clothing")
	};

	// Stores all available products. :)
	public List<Product> Products { get; } = new()
	{
		new Product(101, "Laptop", 1, 25000m),
		new Product(102, "Smartphone", 1, 15000m),
		new Product(103, "Headphones", 1, 2000m),
		new Product(104, "Clean Code", 2, 800m),
		new Product(105, "Design Patterns", 2, 1000m),
		new Product(106, "T-Shirt", 3, 500m)
	};

	// Stores all sales transactions. :)
	public List<Sale> Sales { get; } = new()
	{
		new Sale(1, 1, 101, 1, new DateTime(2026, 1, 10)),
		new Sale(2, 2, 102, 2, new DateTime(2026, 1, 12)),
		new Sale(3, 1, 104, 3, new DateTime(2026, 1, 15)),
		new Sale(4, 3, 103, 2, new DateTime(2026, 2, 1)),
		new Sale(5, 4, 106, 4, new DateTime(2026, 2, 5)),
		new Sale(6, 2, 101, 1, new DateTime(2026, 2, 10)),
		new Sale(7, 3, 105, 2, new DateTime(2026, 2, 15)),
		new Sale(8, 1, 102, 1, new DateTime(2026, 3, 1)),
		new Sale(9, 4, 104, 2, new DateTime(2026, 3, 5)),
		new Sale(10, 2, 103, 1, new DateTime(2026, 3, 10))
	};

}
