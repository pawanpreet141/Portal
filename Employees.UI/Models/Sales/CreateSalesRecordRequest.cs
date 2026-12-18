using System.ComponentModel.DataAnnotations;

namespace Employees.UI.Models.Sales
{
    public class CreateSalesRecordRequest
    {
        [Required]
        public int SalesTargetId { get; set; }

        [Required]
        [Range(0.01, 999999999)]
        public decimal SalesAmount { get; set; }

        public string? Description { get; set; }
    }
}
