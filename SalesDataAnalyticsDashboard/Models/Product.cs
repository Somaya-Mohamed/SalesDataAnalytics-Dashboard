using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDataAnalyticsDashboard.Models
{
	public record Product
	(
		int Id,
		string Name,
		int CategoryId,
		decimal Price
	);
}
