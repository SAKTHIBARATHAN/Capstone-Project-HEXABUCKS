using backend.Models;

namespace backend.Interface
{
    public interface IPayrollPolicyRepository
    {
        Task<int> SetPolicyAsync(PayrollPolicy policy);
        Task<PayrollPolicy?> GetLatestPolicyAsync();
    }
}
