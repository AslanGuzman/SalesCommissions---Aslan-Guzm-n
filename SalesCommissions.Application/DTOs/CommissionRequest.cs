namespace SalesCommissions.Application.DTOs
{
    public class CommissionRequest
    {
        public string Country { get; set; } = string.Empty;
        public decimal TotalSales { get; set; }
        public decimal Discounts { get; set; }
    }
}