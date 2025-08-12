using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class LeaveBalance
    {
        [Key]
        public int BalanceID { get; set; }

        [Required]
        [ForeignKey("Employee")]
        public int EmployeeID { get; set; }

        [Required]
        [ForeignKey("LeaveType")]
        public int LeaveTypeID { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Total allocated leave must be non-negative.")]
        public int TotalAllocated { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Used leave must be non-negative.")]
        public int Used { get; set; }

        [NotMapped]
        public int Remaining
        {
            get { return TotalAllocated - Used; }
            init { }
        }


        public Employee Employee { get; set; }
        public LeaveType LeaveType { get; set; }
    }
}
