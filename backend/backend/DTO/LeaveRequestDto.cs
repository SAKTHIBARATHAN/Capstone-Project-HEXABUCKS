namespace backend.DTO
{
    public class LeaveRequestDto
    {
        public int? LeaveId { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays
        {
            get { return (EndDate - StartDate).Days + 1; }
            private set { }
        }
        public string Reason { get; set; }
        public string Status { get; set; } 
        public int? ApprovedBy { get; set; }
        public DateTime? AppliedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }
}
