using SalesCommissions.Application.DTOs;

namespace SalesCommissions.Application.Interfaces
{
    public interface ICommissionService
    {
        Task<CommissionResponse> CalculateAsync(CommissionRequest request);
    }
}