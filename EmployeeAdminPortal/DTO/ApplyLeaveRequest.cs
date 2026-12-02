using System.ComponentModel.DataAnnotations;

namespace Employee.API.DTO
{
    public class ApplyLeaveRequest
    {
        [Required]
        public string LeaveType { get; set; } = string.Empty;

        [Required]
        public DateTime FromDate { get; set; }

        [Required]
        public DateTime ToDate { get; set; }

        [Required]
        public string Reason { get; set; } = string.Empty;
    }
}

