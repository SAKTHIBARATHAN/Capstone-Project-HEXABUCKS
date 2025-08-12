using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class LeaveType
    {
            public int LeaveTypeID { get; set; }
        [Required]
            public string LeaveTypeName { get; set; }
        [Required]
            public int MaxDaysPerYear { get; set; }
        [Required]
            public bool IsPaid { get; set; } = true;

            public ICollection<LeaveRequest> LeaveRequests { get; set; }
            public ICollection<LeaveBalance> LeaveBalances { get; set; }
    }
    }
