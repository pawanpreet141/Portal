namespace Employees.UI.Models.Sales
{
    public class SalesDashboardModel
    {
        public decimal TotalSales { get; set; }

        public decimal TotalTarget { get; set; }

        public decimal AchievementPercentage { get; set; }

        public int TotalEmployees { get; set; }

        public int PendingSalesRecords { get; set; }

        public decimal TotalIncentives { get; set; }

        public List<SalesEmployeePerformanceModel> Employees { get; set; }
            = new();
    }

    public class SalesEmployeePerformanceModel
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public decimal TargetAmount { get; set; }

        public decimal TotalSales { get; set; }

        public decimal AchievementPercentage { get; set; }

        public int PendingRecords { get; set; }

        public decimal IncentiveAmount { get; set; }
    }
}
