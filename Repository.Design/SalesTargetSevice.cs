
using Employee.Data.Data;
using Employee.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace employee.businesslogic
{
    public class SalesTargetService : ISalesTargetService
    {

        private readonly EmployeeDbContext _context;
        private readonly IIncentiveService _incentiveService;

        public SalesTargetService(
            EmployeeDbContext context,
            IIncentiveService incentiveService)
        {
            _context = context;
            _incentiveService = incentiveService;
        }



        // ASSIGN MONTHLY TARGET
        public async Task<SalesTarget> AssignTargetAsync(
            int employeeId,
            int managerId,
            decimal targetAmount,
            int month,
            int year)
        {
            if (targetAmount <= 0)
                throw new Exception("Target amount must be greater than zero.");

            if (month < 1 || month > 12)
                throw new Exception("Invalid target month.");

            if (year < 2000 || year > 9999)
                throw new Exception("Invalid target year.");

            var manager = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == managerId);

            if (manager == null ||
                !manager.Role.Equals("Manager",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("Only managers can assign targets.");
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(x =>
                    x.Id == employeeId &&
                    x.Department == "Sales" &&
                    x.ManagerId == managerId);

            if (employee == null)
                throw new Exception(
                    "Sales employee not found or not managed by you.");

            var existingTarget = await _context.SalesTargets
                .AnyAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.Month == month &&
                    x.Year == year);

            if (existingTarget)
                throw new Exception(
                    "Target already exists for this employee and month.");

            var target = new SalesTarget
            {
                EmployeeId = employeeId,
                ManagerId = managerId,
                TargetAmount = targetAmount,
                Month = month,
                Year = year,
                IncentiveRatePerDollar = 2m,
                CreatedAt = DateTime.UtcNow
            };

            _context.SalesTargets.Add(target);
            await _context.SaveChangesAsync();

            return target;
        }

        // ADD SALES RECORD
        public async Task<SalesRecord> AddSalesRecordAsync(
            int targetId,
            int employeeId,
            int enteredByUserId,
            decimal salesAmount,
            string? description)
        {
            if (salesAmount <= 0)
                throw new Exception(
                    "Sales amount must be greater than zero.");

            var target = await _context.SalesTargets
                .Include(x => x.Employee)
                .FirstOrDefaultAsync(x =>
                    x.Id == targetId &&
                    x.EmployeeId == employeeId);

            if (target == null)
                throw new Exception("Sales target not found.");

            var enteredBy = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == enteredByUserId);

            if (enteredBy == null)
                throw new Exception("User not found.");

            bool isEmployee =
                target.Employee!.UserId == enteredByUserId ||
                target.Employee.LoginUserId == enteredByUserId;

            bool isManager =
                enteredBy.Role.Equals(
                    "Manager",
                    StringComparison.OrdinalIgnoreCase) &&
                target.ManagerId == enteredByUserId;

            if (!isEmployee && !isManager)
                throw new Exception(
                    "You are not authorized to enter sales for this employee.");

            if (isEmployee &&
                !target.Employee.Department.Equals(
                    "Sales", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "Only sales employees can submit sales records.");
            }

            var now = DateTime.UtcNow;

            if (now.Year != target.Year ||
                now.Month != target.Month)
            {
                throw new Exception(
                    "Sales entries are only accepted during the target month.");
            }

            var record = new SalesRecord
            {
                SalesTargetId = targetId,
                EmployeeId = employeeId,
                EnteredByUserId = enteredByUserId,
                SalesAmount = salesAmount,
                Description = description,
                SaleDate = now,
                Status = SalesRecordStatus.Pending,
                CreatedAt = now
            };

            _context.SalesRecords.Add(record);
            await _context.SaveChangesAsync();

            return record;
        }

     

        public async Task VerifySalesRecordAsync(
            int recordId,
            int managerId,
            bool approved,
            string? remarks)
        {
            var manager = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == managerId);

            if (manager == null ||
                !manager.Role.Equals(
                    "Manager",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "Only managers can verify sales.");
            }

            var record = await _context.SalesRecords
                .Include(x => x.SalesTarget)
                .FirstOrDefaultAsync(x => x.Id == recordId);

            if (record == null)
                throw new Exception("Sales record not found.");

            if (record.SalesTarget == null)
                throw new Exception("Sales target not found.");

            if (record.SalesTarget.ManagerId != managerId)
                throw new Exception(
                    "You cannot verify another manager's sales records.");

            if (record.Status != SalesRecordStatus.Pending)
                throw new Exception(
                    "This sales record has already been reviewed.");

            record.Status = approved
                ? SalesRecordStatus.Verified
                : SalesRecordStatus.Rejected;

            record.VerifiedByUserId = managerId;
            record.VerifiedAt = DateTime.UtcNow;
            record.VerificationRemarks = remarks;

            await _context.SaveChangesAsync();

            // Calculate incentive only after successful verification
            if (approved)
            {
                await _incentiveService.CalculateIncentiveAsync(
                    record.SalesTargetId);
            }
        }





        // GET EMPLOYEE TARGETS
        public async Task<List<SalesTarget>> GetEmployeeTargetsAsync(
            int employeeId)
        {
            return await _context.SalesTargets
                .Include(x => x.Employee)
                .Include(x => x.SalesRecords)
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToListAsync();
        }

        // GET ALL TARGETS
        public async Task<List<SalesTarget>> GetAllTargetsAsync()
        {
            return await _context.SalesTargets
                .Include(x => x.Employee)
                .Include(x => x.SalesRecords)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToListAsync();
        }
    }
}

