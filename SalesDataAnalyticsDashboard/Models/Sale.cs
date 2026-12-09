using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDataAnalyticsDashboard.Models
{
	public record Sale
	(
		int Id,
		int CustomerId,
		int ProductId,
		int Quantity,
		DateTime SaleDate
	);
}
