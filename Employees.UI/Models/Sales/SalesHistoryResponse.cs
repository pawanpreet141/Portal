
namespace Employees.UI.Models.Sales
{
    public class SalesHistoryResponse
    {
        public int Id { get; set; }

        public int SalesTargetId { get; set; }

        public decimal SalesAmount { get; set; }

        public string? Description { get; set; }

        public DateTime SaleDate { get; set; }

        public int Status { get; set; }

        public string? VerificationRemarks { get; set; }

        public DateTime? VerifiedAt { get; set; }
    }
}

