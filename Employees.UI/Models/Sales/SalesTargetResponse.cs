namespace Employees.UI.Models.Sales
{
    public class SalesTargetResponse
    {
        public int Id { get; set; }

        public decimal TargetAmount { get; set; }

        public decimal VerifiedSales { get; set; }

        public decimal Remaining { get; set; }

        public decimal ExtraSales { get; set; }

        public decimal AchievementPercentage { get; set; }

        public decimal EstimatedIncentive { get; set; }

        public string Currency { get; set; } = "INR";
    }
}
