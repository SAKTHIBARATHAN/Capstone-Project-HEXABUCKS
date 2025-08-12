using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class Benefit
    {
        public int BenefitId { get; set; }

        [Required]
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Benefit type cannot exceed 100 characters.")]
        public string BenefitType { get; set; }

        [Required]
        [Range(0, 999999.99, ErrorMessage = "Amount must be between 0 and 999999.99.")]
        public decimal Amount { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime AssignedDate { get; set; }

        
        public Employee Employee { get; set; }
    }
}