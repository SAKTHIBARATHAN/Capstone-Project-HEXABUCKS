using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class SalaryStructure
    {
        public int SalaryId { get; set; }
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BasicPay { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? HRA { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Allowances { get; set; }
        [Range(0, 100)]
        [Column(TypeName = "decimal(5,2)")]
        public decimal? PFPercentage { get; set; }
        [Required]
        public DateTime EffectiveFrom { get; set; }


        public Employee Employee { get; set; }
    }
}
