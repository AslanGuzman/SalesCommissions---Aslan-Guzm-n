using SalesCommissions.Application.DTOs;
using SalesCommissions.Application.Interfaces;

namespace SalesCommissions.Application.Services
{
    public class CommissionService : ICommissionService
    {
        private readonly ICountryRuleRepository _repository;

        public CommissionService(ICountryRuleRepository repository)
        {
            _repository = repository;
        }

        public async Task<CommissionResponse> CalculateAsync(CommissionRequest request)
        {
            var rule = await _repository.GetByCountryAsync(request.Country);

            if (rule == null)
                throw new Exception($"No commission rule found for country: {request.Country}");

            var netSales = request.TotalSales - request.Discounts;
            var commissionAmount = netSales * rule.CommissionRate;

            return new CommissionResponse
            {
                Country = request.Country,
                NetSales = netSales,
                CommissionRate = rule.CommissionRate,
                CommissionAmount = commissionAmount
            };
        }
    }
}