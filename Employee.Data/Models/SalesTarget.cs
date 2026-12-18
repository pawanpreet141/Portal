using Employee.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Employee.Data.Models
{
    public class SalesTarget
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        // References User.Id of the assigning Manager
        [Required]
        public int ManagerId { get; set; }

        [Required]
        public decimal TargetAmount { get; set; }

        [Required]
        public int Month { get; set; }

        [Required]
        public int Year { get; set; }

        // Incentive rate snapshot for this target
        public decimal IncentiveRatePerDollar { get; set; } = 2m;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Employee relationship
        public Employee1? Employee { get; set; }

        public ICollection<SalesRecord> SalesRecords { get; set; }
            = new List<SalesRecord>();
    }
}
