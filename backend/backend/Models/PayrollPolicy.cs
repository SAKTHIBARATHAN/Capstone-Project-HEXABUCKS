using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class PayrollPolicy
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal DefaultPFPercent { get; set; }
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal OvertimeRatePerHour { get; set; }
        [Required]
        public DateTime EffectiveFrom { get; set; }
    }
}
