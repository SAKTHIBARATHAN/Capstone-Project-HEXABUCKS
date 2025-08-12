using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class LeaveRequest
    {
        public int LeaveId { get; set; }
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        public int LeaveTypeID { get; set; } 
        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        [NotMapped]
        public int TotalDays
        {
            get { return (EndDate - StartDate).Days + 1; }
            private set {  }
        }
        [Required]
        [MaxLength(250)]
        public string Reason { get; set; }
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } // Example: "Pending", "Approved", "Rejected"
        public int? ApprovedBy { get; set; }
        [Required]
        public DateTime AppliedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        
        
        public Employee Employee { get; set; }
        public User Approver { get; set; }
        public LeaveType LeaveType { get; set; }
    }
}
