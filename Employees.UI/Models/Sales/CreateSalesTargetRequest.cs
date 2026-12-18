using System.ComponentModel.DataAnnotations;

namespace Employees.UI.Models.Sales
{
    public class CreateSalesTargetRequest
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        [Range(0.01, 999999999)]
        public decimal TargetAmount { get; set; }

        [Required]
        [Range(1, 12)]
        public int Month { get; set; }

        [Required]
        [Range(2000, 9999)]
        public int Year { get; set; }
    }
}
