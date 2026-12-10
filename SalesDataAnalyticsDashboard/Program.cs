using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;
using SalesDataAnalyticsDashboard.Services;
using SalesDataAnalyticsDashboard.UI;

//Console.WriteLine("بسم الله");

////----------- Test Midels :) -------------------
//Customer customer = new(
//	1,
//	"Somaya",
//	"somaya@gmail.com"
//);

//Product product = new(
//	101,
//	"Laptop",
//	10,
//	25000m
//);

//Sale sale = new(
//	1,
//	customer.Id,
//	product.Id,
//	2,
//	DateTime.Now
//);

//Console.WriteLine(customer);
//Console.WriteLine(product);
//Console.WriteLine(sale);

////----------- Test DataStore :) -------------------
//DataStore data = new DataStore();

//Console.WriteLine($"Customers: {data.Customers.Count}");
//Console.WriteLine($"Categories: {data.Categories.Count}");
//Console.WriteLine($"Products: {data.Products.Count}");
//Console.WriteLine($"Sales: {data.Sales.Count}");

//----------- Test TASK_01 :) -------------------
//DataStore data = new();
//Task01_ExecutionConcepts.Run(data);

//----------- Test TASK_02 :) -------------------
//DataStore data = new();
//Task02_FilteringAndQuantifiers.FilterSalesAboveAmount(data, 5000);
//Task02_FilteringAndQuantifiers.FindCustomersWithPurchases(data);
//Task02_FilteringAndQuantifiers.CheckAllProductsHaveValidPrices(data);
//Task02_FilteringAndQuantifiers.FindSalesByCustomer(data, 1);
//Task02_FilteringAndQuantifiers.CheckCustomerExists(data, 71);

//----------- Test DashBoardConsole :) -------------------
DataStore data = new();

ConsoleMenu consoleMenu = new ConsoleMenu(data);
consoleMenu.Run();