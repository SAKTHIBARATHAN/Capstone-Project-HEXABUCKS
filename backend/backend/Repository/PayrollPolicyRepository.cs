using Microsoft.EntityFrameworkCore;
using backend.Interface;
using backend.Models;

namespace backend.Repository
{
    public class PayrollPolicyRepository : IPayrollPolicyRepository
    {
        private readonly HexaBucksDbContext _context;
        public PayrollPolicyRepository(HexaBucksDbContext context)
        {
            _context = context;
        }

        public async Task<int> SetPolicyAsync(PayrollPolicy policy)
        {
            policy.EffectiveFrom = DateTime.Now;
            _context.PayrollPolicies.Add(policy);
            await _context.SaveChangesAsync();
            return policy.Id;
        }

        public async Task<PayrollPolicy?> GetLatestPolicyAsync()
        {
            return await _context.PayrollPolicies
            .OrderByDescending(p => p.EffectiveFrom)
            .FirstOrDefaultAsync();
        }
    }
}
