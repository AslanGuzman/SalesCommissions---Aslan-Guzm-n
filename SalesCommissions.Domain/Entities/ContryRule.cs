namespace SalesCommissions.Domain.Entities
{
    public class CountryRule
    {
        public int Id { get; set; }
        public string Country { get; set; } = string.Empty;
        public decimal CommissionRate { get; set; }
    }
}