using Microsoft.EntityFrameworkCore;
using backend.DTO;
using backend.Interface;
using backend.Models;

namespace backend.Repository
{
    public class LeaveRequestRepository : ILeaveRequestRepository
    {
        private readonly HexaBucksDbContext _context;
        public LeaveRequestRepository(HexaBucksDbContext context)
        {
            _context = context;
        }

        public async Task<int> SubmitLeaveRequest(LeaveRequestDto dto)
        {
            var leave = new LeaveRequest
            {
                EmployeeId = dto.EmployeeId,
                LeaveTypeID = dto.LeaveTypeID,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Reason = dto.Reason,
                Status = "Pending",
                AppliedDate = DateTime.Now
            };

            _context.LeaveRequests.Add(leave);
            await _context.SaveChangesAsync();
            return leave.LeaveId;
        }

        public async Task<bool> ApproveOrDenyLeave(int leaveId, int approverId, string action)
        {
            var normalized = (action ?? string.Empty).Trim();
            var isApprove = string.Equals(normalized, "Approve", StringComparison.OrdinalIgnoreCase);
            var isReject = string.Equals(normalized, "Reject", StringComparison.OrdinalIgnoreCase);
            if (!isApprove && !isReject) return false;

            // Load request
            var request = await _context.LeaveRequests.FirstOrDefaultAsync(r => r.LeaveId == leaveId);
            if (request == null) return false;

            // Only allow transition from Pending
            if (!string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                return false;

            // Compute total days (inclusive)
            var start = request.StartDate.Date;
            var end = request.EndDate.Date;
            if (end < start) return false;

            var days = (end - start).Days + 1;

            // Load leave type
            var leaveType = await _context.LeaveTypes.FirstOrDefaultAsync(t => t.LeaveTypeID == request.LeaveTypeID);
            if (leaveType == null) return false;

            // Ensure a LeaveBalance row exists
            var balance = await _context.LeaveBalances
                .FirstOrDefaultAsync(b => b.EmployeeID == request.EmployeeId && b.LeaveTypeID == request.LeaveTypeID);

            if (balance == null)
            {
                balance = new LeaveBalance
                {
                    EmployeeID = request.EmployeeId,
                    LeaveTypeID = request.LeaveTypeID,
                    TotalAllocated = leaveType.MaxDaysPerYear,
                    Used = 0
                };
                _context.LeaveBalances.Add(balance);
                // No SaveChanges yet; we’ll persist together
            }

            if (isApprove)
            {
                // Enforce balance only for paid leave types
                var remaining = balance.TotalAllocated - balance.Used;
                if (leaveType.IsPaid && remaining < days)
                    return false; // Not enough balance

                // Consume balance
                balance.Used += days;

                // Mark request as approved
                request.Status = "Approved";
                request.ApprovedBy = approverId;
                request.ApprovedDate = DateTime.UtcNow; // or DateTime.Now if you prefer local time
            }
            else // Reject
            {
                request.Status = "Rejected";
                request.ApprovedBy = approverId;
                request.ApprovedDate = DateTime.UtcNow;
                // Do not touch balance on rejection
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<LeaveRequestDto>> GetLeaveRequestsByEmployee(int employeeId)
        {
            return await _context.LeaveRequests.Where(l => l.EmployeeId == employeeId)
            .Select(l => new LeaveRequestDto
            {
                LeaveId = l.LeaveId,
                EmployeeId = l.EmployeeId,
                LeaveTypeID = l.LeaveTypeID,
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                Reason = l.Reason,
                Status = l.Status,
                ApprovedBy = l.ApprovedBy,
                AppliedDate = l.AppliedDate,
                ApprovedDate = l.ApprovedDate
            }).ToListAsync();
        }

        public async Task<List<LeaveRequestDto>> SearchLeaveRequests(int? employeeId = null, string? status = null,int? leaveTypeID = null, DateTime? from = null, DateTime? to = null)
        {
            var query = _context.LeaveRequests.AsQueryable();

            if (employeeId.HasValue)
                query = query.Where(l => l.EmployeeId == employeeId);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(l => l.Status == status);

            if (leaveTypeID.HasValue)
                query = query.Where(l => l.LeaveTypeID == leaveTypeID);

            if (from.HasValue)
                query = query.Where(l => l.StartDate >= from.Value);

            if (to.HasValue)
                query = query.Where(l => l.EndDate <= to.Value);

            return await query.Select(l => new LeaveRequestDto
            {
                LeaveId = l.LeaveId,
                EmployeeId = l.EmployeeId,
                LeaveTypeID = l.LeaveTypeID,
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                Reason = l.Reason,
                Status = l.Status,
                ApprovedBy = l.ApprovedBy,
                AppliedDate = l.AppliedDate,
                ApprovedDate = l.ApprovedDate
            }).ToListAsync();
        }
    }
}
