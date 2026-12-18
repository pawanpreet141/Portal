
using System;
using System.ComponentModel.DataAnnotations;

namespace Employee.Data.Models
{
    public class IncentivePayment
    {
        public int Id { get; set; }

        public int EmployeeIncentiveId { get; set; }

        public decimal Amount { get; set; }

        [MaxLength(30)]
        public string PaymentStatus { get; set; } = "Pending";

        // User who processes the payment
        public int? PaidByUserId { get; set; }

        public DateTime? PaidAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
