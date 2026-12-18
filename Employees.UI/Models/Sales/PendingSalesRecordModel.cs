namespace Employees.UI.Models.Sales
{
    public class PendingSalesRecordModel
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public int SalesTargetId { get; set; }

        public decimal SalesAmount { get; set; }

        public string? Description { get; set; }

        public DateTime SaleDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
