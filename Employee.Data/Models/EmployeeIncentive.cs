
using System;

namespace Employee.Data.Models
{
    public class EmployeeIncentive
    {
        public int Id { get; set; }

        public int SalesTargetId { get; set; }

        // References Employees.Id
        public int EmployeeId { get; set; }

        public decimal TargetAmount { get; set; }

        public decimal TotalSales { get; set; }

        public decimal ExtraSales { get; set; }

        // Snapshot of the incentive rate
        public decimal IncentiveRate { get; set; }

        public decimal IncentiveAmount { get; set; }

        public IncentiveApprovalStatus Status { get; set; }
            = IncentiveApprovalStatus.Pending;

        // References TblUsers.Id
        public int? ApprovedByManagerId { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum IncentiveApprovalStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Paid = 4
    }
}
