using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class Payroll
    {
        public int PayRollId { get; set; }
        [Required]
        public int EmployeeId { get; set; }
        [Range(1, 12)]
        [Required]
        public int Month { get; set; }
        [Required]
        public int Year { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? GrossPay { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? EmployeePF { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? EmployerPF { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? IncomeTax { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? NetPay { get; set; }
        public int? ProcessedBy { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime ProcessedDate { get; set; }
        public bool IsVerified { get; set; } = false;
        public int? VerifiedBy { get; set; }
        [DataType(DataType.Date)]
        public DateTime? VerifiedDate { get; set; }
        public bool IsPaid { get; set; } = false;
        [DataType(DataType.Date)]
        public DateTime? PaidDate { get; set; }
        [MaxLength(50)]
        public string? PaymentMode { get; set; }


        public Employee Employee { get; set; }
        public User Processor { get; set; }
        public User Verifier { get; set; }
    }
}
