using SalesCommissions.Domain.Entities;

namespace SalesCommissions.Application.Interfaces
{
    public interface ICountryRuleRepository
    {
        Task<CountryRule?> GetByCountryAsync(string country);
    }
}