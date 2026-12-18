
using System;
using System.ComponentModel.DataAnnotations;

namespace Employee.Data.Models
{
    public class SalesRecord
    {
        public int Id { get; set; }

        [Required]
        public int SalesTargetId { get; set; }

        // References Employees.Id
        [Required]
        public int EmployeeId { get; set; }

        // References TblUsers.Id
        [Required]
        public int EnteredByUserId { get; set; }

        [Required]
        public decimal SalesAmount { get; set; }

        public string? Description { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        public SalesRecordStatus Status { get; set; }
            = SalesRecordStatus.Pending;

        // Manager who verified or rejected the sale
        public int? VerifiedByUserId { get; set; }

        public DateTime? VerifiedAt { get; set; }

        public string? VerificationRemarks { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public SalesTarget? SalesTarget { get; set; }

        public Employee1? Employee { get; set; }
    }

    public enum SalesRecordStatus
    {
        Pending = 1,
        Verified = 2,
        Rejected = 3
    }
}
