namespace employee.api.DTO
{
    public class IncentiveResponse
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public decimal TargetAmount { get; set; }

        public decimal TotalSales { get; set; }

        public decimal ExtraSales { get; set; }

        public decimal IncentiveRate { get; set; }

        public decimal IncentiveAmount { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}

