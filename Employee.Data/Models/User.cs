namespace Employee.Data.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "Employee";

        public string? Department { get; set; }

        public string? Team { get; set; }

        public int? AdminId { get; set; }

        public int? ManagerId { get; set; }

        // Monthly leave balance
        public decimal TotalLeaves { get; set; } = 0m;

        public int LeaveYear { get; set; } = DateTime.UtcNow.Year;

        // Account joining date
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Monthly leave credit tracking
        public int LastLeaveCreditMonth { get; set; } = 0;

        public int LastLeaveCreditYear { get; set; } = 0;


        // Stores the last month for which leave was credited
        public DateTime? LastLeaveCreditDate { get; set; }


        public ICollection<Employee1> Employees { get; set; }
            = new List<Employee1>();
    }
}

