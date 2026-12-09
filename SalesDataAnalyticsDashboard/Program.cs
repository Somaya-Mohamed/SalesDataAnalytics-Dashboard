using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;

//Console.WriteLine("بسم الله");

//----------- Test Midels :) -------------------
Customer customer = new(
	1,
	"Somaya",
	"somaya@gmail.com"
);

Product product = new(
	101,
	"Laptop",
	10,
	25000m
);

Sale sale = new(
	1,
	customer.Id,
	product.Id,
	2,
	DateTime.Now
);

Console.WriteLine(customer);
Console.WriteLine(product);
Console.WriteLine(sale);

//----------- Test DataStore :) -------------------
DataStore data = new DataStore();

Console.WriteLine($"Customers: {data.Customers.Count}");
Console.WriteLine($"Categories: {data.Categories.Count}");
Console.WriteLine($"Products: {data.Products.Count}");
Console.WriteLine($"Sales: {data.Sales.Count}");