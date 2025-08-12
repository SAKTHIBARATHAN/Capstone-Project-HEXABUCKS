using backend.DTO;

namespace backend.Interface
{
    public interface ILeaveRequestRepository
    {
        Task<int> SubmitLeaveRequest(LeaveRequestDto dto);
        Task<bool> ApproveOrDenyLeave(int leaveId, int approverId, string action);
        Task<List<LeaveRequestDto>> GetLeaveRequestsByEmployee(int employeeId);
        Task<List<LeaveRequestDto>> SearchLeaveRequests(int? employeeId = null, string? status = null, int? leaveTypeID = null, DateTime? from = null, DateTime? to = null);
    }
}
