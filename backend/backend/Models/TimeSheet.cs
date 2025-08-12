using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class TimeSheet
    {
        public int TimeSheetId { get; set; }
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime WorkDate { get; set; }
        [Required]
        [Range(0, 24, ErrorMessage = "Hours worked must be between 0 and 24.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal HoursWorked { get; set; }
        [Required]
        [MaxLength(500)]
        public string TaskDescription { get; set; }
        public bool IsApproved { get; set; } = false;
        public int? ApprovedBy { get; set; }
        [DataType(DataType.Date)]
        public DateTime? ApprovedDate { get; set; }


        public Employee Employee { get; set; }
        public User Approver { get; set; }
    }
}
