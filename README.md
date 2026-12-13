# Sales Data Analytics Dashboard

A console-based application built with **C# and .NET 10** to explore, filter, transform, and analyze sales data using LINQ.

The project demonstrates practical LINQ techniques through business-oriented reports, including sales filtering, sorting, grouping, joining, aggregation, and pagination.

## Project Objectives

- Apply LINQ operators to real-world data analysis scenarios.
- Transform related data collections into meaningful reports.
- Calculate sales metrics and business statistics.
- Practice readable, maintainable, and performance-conscious queries.
- Understand how LINQ operators work together to solve business requirements.

## Features

### 1. Sales Reports

- Display sales with customer and product information.
- Calculate the total value of each sale.
- Sort reports by revenue, quantity, and date.
- Display the highest-value and lowest-value sales.

### 2. Sales Filtering

Filter sales using:

- Customer.
- Product.
- Product category.
- Date range.

### 3. Sales Analytics

- Calculate total revenue.
- Calculate average order value.
- Group sales by product category.
- Calculate revenue per customer.
- Identify top-selling products by quantity and revenue.
- Display customers who have never made a purchase.
- Generate an overall analytics summary.

### 4. Pagination

- Display sales reports in separate pages.
- Specify the page number and page size.
- Calculate the total number of records and pages.
- Validate invalid page numbers and page sizes.
- Apply stable ordering before using `Skip` and `Take`.

## Technologies

- C#
- .NET 8
- LINQ
- Object-Oriented Programming
- Console Application

## Data Model

The application uses four main entities:

| Entity | Main Properties |
|---|---|
| Customer | Id, Name, Email |
| Product | Id, Name, CategoryId, Price |
| Category | Id, Name |
| Sale | Id, CustomerId, ProductId, Quantity, SaleDate |

### Relationships

- A customer can have multiple sales.
- A product can appear in multiple sales.
- A category can contain multiple products.
- Each sale references a customer and a product.

The sale total is calculated rather than stored:

`Total = Product.Price * Sale.Quantity`

## Project Structure

The project is organized into separate areas for data, models, services, and console interaction.

```text
SalesDataAnalyticsDashboard/
│
├── Data/
│   └── DataStore.cs
│
├── Models/
│   ├── Customer.cs
│   ├── Product.cs
│   ├── Category.cs
│   ├── Sale.cs
│   ├── SalesReportDto.cs
│   └── SalesSortOption.cs
│
├── Services/
│   └── DashboardService.cs
│
├── ConsoleMenu.cs
│
├── Program.cs
│
└── README.md
```

*Adjust this structure to match the actual folders and files in the repository.*

## LINQ Concepts Applied

| Concept | Application |
|---|---|
| Where | Filtering sales |
| Select | Projecting sales into report objects |
| OrderBy / OrderByDescending | Sorting reports |
| ThenBy / ThenByDescending | Secondary sorting |
| Join | Combining sales with related data |
| GroupJoin | Grouping sales under customers |
| GroupBy | Grouping sales by category, customer, or product |
| SelectMany | Flattening grouped collections |
| DefaultIfEmpty | Handling missing related records |
| Sum | Calculating revenue |
| Average | Calculating average order value |
| MaxBy / MinBy | Finding highest and lowest sales |
| Any | Checking whether a customer has purchases |
| Count | Counting records |
| Skip / Take | Implementing pagination |
| ToList | Materializing query results |

## Business Calculations

### Revenue

Revenue is calculated using the product unit price and sale quantity.

`Revenue = UnitPrice * Quantity`

### Total Revenue

The sum of the revenue of all sales.

### Average Order Value

Total revenue divided by the number of sales records.

### Revenue by Category

Sales are joined with products and categories, grouped by category, and aggregated using `Sum`.

### Revenue per Customer

Sales are grouped by customer to calculate each customer's total spending.

## Running the Application

### Prerequisites

- .NET 8 SDK
- Visual Studio 2022 or another compatible C# IDE

### Run from the terminal

Clone the repository:

```bash
git clone https://github.com/Somaya-Mohamed/SalesDataAnalytics-Dashboard
```

Navigate to the project directory:

```bash
cd SalesDataAnalyticsDashboard
```

Restore dependencies:

```bash
dotnet restore
```

Build the project:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

If the `.csproj` file is inside a subdirectory, navigate to that directory or specify the project file path.

## Sample Analytics Results

The expected results for the current seed dataset include:

| Metric | Expected Value |
|---|---:|
| Total Revenue | 109,000 |
| Average Order Value | 10,900 |
| Highest Sale | 30,000 |
| Lowest Sale | 1,600 |
| Electronics Revenue | 101,000 |
| Books Revenue | 6,000 |
| Clothing Revenue | 2,000 |
| Top Product by Revenue | Laptop — 50,000 |

The customer revenue report includes customers with no purchases, such as Nada, whose revenue is zero.

## Design Decisions

### DTO Projection

Sales are projected into a dedicated report DTO to separate the data model from the information displayed by the console.

### Query Reusability

Common report-building and display logic is shared between different dashboard operations to reduce duplicated code.

### Stable Pagination

Sales are ordered by date and then by a unique sale identifier before applying `Skip` and `Take`. This provides deterministic page results for the current dataset.

### In-Memory Data

The current application works with in-memory collections. LINQ queries use `IEnumerable<T>` rather than a database-backed `IQueryable<T>` provider.

## Performance Considerations

- Avoid unnecessary repeated enumeration of the same query.
- Materialize query results when they need to be reused.
- Prefer `Any()` over `Count() > 0` when checking whether elements exist.
- Apply ordering before pagination.
- Use `ToDictionary` only when keys are unique.
- Use `ToLookup` when a key can have multiple associated elements.
- Avoid repeatedly searching related collections inside loops when a reusable lookup or dictionary is more appropriate.
- For larger datasets backed by a database, apply filtering, ordering, and pagination at the database level when possible.

## Known Limitations

- Data is currently stored in memory and is not persisted in a database.
- The application is designed as a console application.
- Authentication and authorization are outside the scope of this project.
- The current reports assume valid relationships between sales, products, customers, and categories.
- Performance with large datasets has not been benchmarked against a database-backed implementation.

## Future Improvements

- Integrate SQL Server using Entity Framework Core.
- Add database-backed pagination.
- Add export functionality for CSV and Excel reports.
- Introduce unit tests for dashboard services.
- Add more advanced sales trends and time-based analytics.
- Improve reporting performance with reusable lookup structures.

## Learning Outcomes

Through this project, the goal is to demonstrate the ability to:

- Translate business requirements into LINQ queries.
- Combine multiple operators into readable queries.
- Work with related collections and grouping operations.
- Calculate meaningful business metrics.
- Implement pagination and handle edge cases.
- Make informed decisions about query execution and performance.

---

**Project:** Sales Data Analytics Dashboard  
**Framework:** .NET 10  
**Language:** C#  
**Application Type:** Console Application
