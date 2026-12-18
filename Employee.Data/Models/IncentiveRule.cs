
using System;
using System.ComponentModel.DataAnnotations;

namespace Employee.Data.Models
{
    public class IncentiveRule
    {
        public int Id { get; set; }

        [Required]
        public decimal RatePerDollar { get; set; } = 2m;

        public string SalesCurrency { get; set; } = "USD";

        public string IncentiveCurrency { get; set; } = "INR";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
