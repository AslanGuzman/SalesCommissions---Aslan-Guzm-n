namespace SalesCommissions.Application.DTOs
{
    public class CommissionResponse
    {
        public string Country { get; set; } = string.Empty;
        public decimal NetSales { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal CommissionAmount { get; set; }
    }
}