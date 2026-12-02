using System.ComponentModel.DataAnnotations;

namespace Employee.API.DTO
{
    public class ReviewLeaveRequest
    {
        [Required]
        public string Status { get; set; } = string.Empty;

        public string? RejectionReason { get; set; }
    }
}


