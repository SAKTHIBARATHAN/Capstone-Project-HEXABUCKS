using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DOB { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        [Required]
        public string Designation { get; set; }
        [Required]
        public string Department { get; set; }
        [DataType(DataType.Date)]
        public DateTime? DateOfJoining { get; set; }
        public int? ManagerId { get; set; }

        public User User { get; set; }
        public Employee Manager { get; set; }
        public ICollection<LeaveRequest> LeaveRequests { get; set; }
        public ICollection<LeaveBalance> LeaveBalances { get; set; }
        public ICollection<Employee> Subordinates { get; set; }
        public ICollection<SalaryStructure> SalaryStructures {  get; set; }
        public ICollection<Benefit> Benefits {  get; set; }
        public ICollection<Payroll> Payrolls { get; set; }
    }
}
