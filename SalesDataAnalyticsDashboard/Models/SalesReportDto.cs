namespace SalesDataAnalyticsDashboard.Models
{

	public record SalesReportDto
		(
		int SaleId,
		string CustomerName,
		string ProductName,
		int ProductQuantity,
		decimal UnitPrice,
		decimal Total,
		DateTime SaleDate
		);
}

