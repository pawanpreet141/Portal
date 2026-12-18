
using Employee.Data.Data;
using Employee.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace employee.businesslogic
{
    public class IncentiveService : IIncentiveService
    {
        private readonly EmployeeDbContext _context;

        public IncentiveService(EmployeeDbContext context)
        {
            _context = context;
        }

        // CALCULATE MONTHLY INCENTIVE
        public async Task<EmployeeIncentive> CalculateIncentiveAsync(
            int targetId)
        {
            var target = await _context.SalesTargets
                .FirstOrDefaultAsync(x => x.Id == targetId);

            if (target == null)
                throw new Exception("Sales target not found.");

            // Only verified sales count
            var totalSales = await _context.SalesRecords
                .Where(x =>
                    x.SalesTargetId == targetId &&
                    x.Status == SalesRecordStatus.Verified)
                .SumAsync(x => (decimal?)x.SalesAmount) ?? 0m;

            // Calculate extra sales
            decimal extraSales = Math.Max(
                0m,
                totalSales - target.TargetAmount
            );

            // Incentive rate stored with the target
            decimal rate = target.IncentiveRatePerDollar;

            decimal incentiveAmount = extraSales * rate;

            var incentive = await _context.EmployeeIncentives
                .FirstOrDefaultAsync(x =>
                    x.SalesTargetId == targetId);

            if (incentive == null)
            {
                incentive = new EmployeeIncentive
                {
                    SalesTargetId = target.Id,
                    EmployeeId = target.EmployeeId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.EmployeeIncentives.Add(incentive);
            }
            else if (
                incentive.Status == IncentiveApprovalStatus.Approved ||
                incentive.Status == IncentiveApprovalStatus.Paid)
            {
                throw new Exception(
                    "An approved or paid incentive cannot be recalculated.");
            }

            incentive.TargetAmount = target.TargetAmount;
            incentive.TotalSales = totalSales;
            incentive.ExtraSales = extraSales;
            incentive.IncentiveRate = rate;
            incentive.IncentiveAmount = incentiveAmount;

            incentive.Status = IncentiveApprovalStatus.Pending;

            incentive.ApprovedByManagerId = null;
            incentive.ApprovedAt = null;

            await _context.SaveChangesAsync();

            return incentive;
        }

        // MANAGER APPROVES INCENTIVE
        public async Task ApproveIncentiveAsync(
            int incentiveId,
            int managerId)
        {
            var manager = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == managerId);

            if (manager == null ||
                !manager.Role.Equals(
                    "Manager",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "Only managers can approve incentives.");
            }


            var incentive = await _context.EmployeeIncentives
             .FirstOrDefaultAsync(x => x.Id == incentiveId);

            if (incentive == null)
                throw new Exception("Incentive not found.");

            var target = await _context.SalesTargets
                .FirstOrDefaultAsync(x =>
                    x.Id == incentive.SalesTargetId);

            if (target == null)
                throw new Exception("Target not found.");

            if (target.ManagerId != managerId)
                throw new Exception(
                    "You cannot approve another manager's incentive.");

            if (incentive.Status != IncentiveApprovalStatus.Pending)
                throw new Exception(
                    "This incentive is not awaiting approval.");

            // Recalculate before approval to avoid approving
            // an outdated incentive amount.
            var verifiedSales = await _context.SalesRecords
                .Where(x =>
                    x.SalesTargetId == target.Id &&
                    x.Status == SalesRecordStatus.Verified)
                .SumAsync(x => (decimal?)x.SalesAmount) ?? 0m;

            decimal extraSales = Math.Max(
                0m,
                verifiedSales - target.TargetAmount);

            decimal currentAmount =
                extraSales * target.IncentiveRatePerDollar;

            if (currentAmount != incentive.IncentiveAmount)
                throw new Exception(
                    "Incentive has changed. Recalculate before approval.");

            incentive.Status = IncentiveApprovalStatus.Approved;
            incentive.ApprovedByManagerId = managerId;
            incentive.ApprovedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        // GET ALL INCENTIVES
        public async Task<List<EmployeeIncentive>> GetAllIncentivesAsync()
        {
            return await _context.EmployeeIncentives
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        // GET INCENTIVE BY TARGET
        public async Task<EmployeeIncentive?> GetIncentiveByTargetIdAsync(
            int targetId)
        {
            return await _context.EmployeeIncentives
                .FirstOrDefaultAsync(x =>
                    x.SalesTargetId == targetId);
        }
    }
}
