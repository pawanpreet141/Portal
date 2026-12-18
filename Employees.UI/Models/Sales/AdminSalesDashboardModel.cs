
namespace Employees.UI.Models.Sales
{
    public class AdminSalesDashboardModel
    {
        public decimal TotalSales { get; set; }

        public decimal TotalTarget { get; set; }

        public decimal AchievementPercentage { get; set; }

        public int TotalEmployees { get; set; }

        public int TotalManagers { get; set; }

        public int PendingSalesRecords { get; set; }

        public decimal TotalIncentives { get; set; }

        public List<AdminEmployeePerformanceModel> EmployeePerformance { get; set; }
            = new();

        public List<AdminManagerPerformanceModel> ManagerPerformance { get; set; }
            = new();
    }

    public class AdminEmployeePerformanceModel
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public decimal TargetAmount { get; set; }

        public decimal TotalSales { get; set; }

        public decimal AchievementPercentage { get; set; }
    }

    public class AdminManagerPerformanceModel
    {
        public int ManagerId { get; set; }

        public int TotalEmployees { get; set; }

        public decimal TargetAmount { get; set; }

        public decimal TotalSales { get; set; }

        public decimal AchievementPercentage { get; set; }
    }
}

