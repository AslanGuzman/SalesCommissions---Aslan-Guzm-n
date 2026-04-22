using Microsoft.EntityFrameworkCore;
using SalesCommissions.Application.Interfaces;
using SalesCommissions.Domain.Entities;
using SalesCommissions.Persistence.Context;

namespace SalesCommissions.Persistence.Repositories
{
    public class CountryRuleRepository : ICountryRuleRepository
    {
        private readonly AppDbContext _context;

        public CountryRuleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CountryRule?> GetByCountryAsync(string country)
        {
            return await _context.CountryRules
                .FirstOrDefaultAsync(r => r.Country == country);
        }
    }
}