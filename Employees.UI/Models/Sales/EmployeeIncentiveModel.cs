namespace Employees.UI.Models.Sales
{
    public class EmployeeIncentiveModel
    {
        public int Id { get; set; }

        public int SalesTargetId { get; set; }

        public int EmployeeId { get; set; }

        public decimal TargetAmount { get; set; }

        public decimal TotalSales { get; set; }

        public decimal ExtraSales { get; set; }

        public decimal IncentiveRate { get; set; }

        public decimal IncentiveAmount { get; set; }

        public int Status { get; set; }

        public int? ApprovedByManagerId { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
