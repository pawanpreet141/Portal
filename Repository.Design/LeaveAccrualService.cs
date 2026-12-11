
using Employee.Data.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Employee.BusinessLogic
{
    public class LeaveAccrualService
    {
        private readonly EmployeeDbContext _context;
        private readonly ILogger<LeaveAccrualService> _logger;

        public LeaveAccrualService(
            EmployeeDbContext context,
            ILogger<LeaveAccrualService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task CreditMonthlyLeavesAsync()
        {
            var today = DateTime.UtcNow.Date;

            // First day of current month
            var currentMonth = new DateTime(
                today.Year, today.Month, 1);

            var users = await _context.Users
                .ToListAsync();

            int credited = 0;
            int skipped = 0;

            foreach (var user in users)
            {
                // Do not credit before joining
                if (user.CreatedAt.Date > today)
                {
                    skipped++;
                    continue;
                }

                // Prevent duplicate monthly credit
                if (user.LastLeaveCreditDate.HasValue &&
                    user.LastLeaveCreditDate.Value.Date >= currentMonth)
                {
                    skipped++;
                    continue;
                }

                // Calculate monthly leave according to role
                decimal monthlyLeave = user.Role.Trim().ToLower()
                    switch
                {
                    "employee" => 1.0m,
                    "hr" => 1.0m,
                    "technical" => 1.0m,
                    "manager" => 1.5m,
                    _ => 0m
                };

                if (monthlyLeave == 0m)
                {
                    skipped++;
                    continue;
                }

                // Credit leave
                user.TotalLeaves += monthlyLeave;

                // Store last credited month
                user.LastLeaveCreditDate = currentMonth;

                user.LeaveYear = today.Year;

                credited++;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Monthly leave credit completed. Credited: {Credited}, Skipped: {Skipped}",
                credited, skipped);
        }
    }
}
