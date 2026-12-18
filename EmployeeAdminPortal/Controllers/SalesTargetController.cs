using employee.api.DTO;
using employee.businesslogic;
using Employee.Data.Data;
using Employee.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SalesTargetController : ControllerBase
    {
        private readonly ISalesTargetService _targetService;
        private readonly IIncentiveService _incentiveService;
        private readonly EmployeeDbContext _context;

        public SalesTargetController(
            ISalesTargetService targetService,
            IIncentiveService incentiveService,
            EmployeeDbContext context)
        {
            _targetService = targetService;
            _incentiveService = incentiveService;
            _context = context;
        }

        // GET LOGGED-IN USER ID
        private int GetCurrentUserId()
        {
            var value =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value
                ?? User.FindFirst("userId")?.Value
                ?? User.FindFirst("id")?.Value;

            if (!int.TryParse(value, out int userId))
                throw new UnauthorizedAccessException(
                    "Invalid user authentication.");

            return userId;
        }

        // GET LOGGED-IN USER ROLE
        private string GetCurrentRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value
                ?? User.FindFirst("role")?.Value
                ?? string.Empty;
        }

        private bool IsRole(string role)
        {
            return GetCurrentRole().Equals(
                role,
                StringComparison.OrdinalIgnoreCase);
        }

        // 1. MANAGER ASSIGNS TARGET
        // POST: api/SalesTarget/assign

        [HttpPost("assign")]
        public async Task<IActionResult> AssignTarget(
            CreateSalesTargetRequest request)
        {
            try
            {
                if (!IsRole("Manager"))
                    return Forbid();

                int managerId = GetCurrentUserId();

                var target = await _targetService.AssignTargetAsync(
                    request.EmployeeId,
                    managerId,
                    request.TargetAmount,
                    request.Month,
                    request.Year);

                return Ok(new
                {
                    message = "Sales target assigned successfully.",
                    targetId = target.Id,
                    employeeId = target.EmployeeId,
                    targetAmount = target.TargetAmount,
                    month = target.Month,
                    year = target.Year,
                    incentiveRate = target.IncentiveRatePerDollar
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // 2. EMPLOYEE VIEWS OWN MONTHLY TARGET
        // GET: api/SalesTarget/my-target

        [HttpGet("my-target")]
        public async Task<IActionResult> MyTarget(
            [FromQuery] int month,
            [FromQuery] int year)
        {
            try
            {
                if (!IsRole("Employee") &&
                    !IsRole("Sales"))
                    return Forbid();

                int userId = GetCurrentUserId();

                var employee = await _context.Employees
                    .FirstOrDefaultAsync(x =>
                        x.UserId == userId ||
                        x.LoginUserId == userId);

                if (employee == null ||
                    !employee.Department.Equals(
                        "Sales",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }

                var target = await _context.SalesTargets
                    .FirstOrDefaultAsync(x =>
                        x.EmployeeId == employee.Id &&
                        x.Month == month &&
                        x.Year == year);

                if (target == null)
                    return NotFound(new
                    {
                        message = "No target assigned for this month."
                    });

                var verifiedSales = await _context.SalesRecords
                    .Where(x =>
                        x.SalesTargetId == target.Id &&
                        x.Status == SalesRecordStatus.Verified)
                    .SumAsync(x => (decimal?)x.SalesAmount) ?? 0m;

                var remaining = Math.Max(
                    0m,
                    target.TargetAmount - verifiedSales);

                var extraSales = Math.Max(
                    0m,
                    verifiedSales - target.TargetAmount);

                var achievement = target.TargetAmount > 0
                    ? verifiedSales / target.TargetAmount * 100
                    : 0m;

                var incentive = extraSales *
                    target.IncentiveRatePerDollar;

                return Ok(new
                {
                    target.Id,
                    target.TargetAmount,
                    verifiedSales,
                    remaining,
                    extraSales,
                    achievementPercentage = Math.Round(
                        achievement, 2),
                    estimatedIncentive = incentive,
                    currency = "INR"
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }


        // 3. SALES EMPLOYEE OR MANAGER ADDS SALES
        // POST: api/SalesTarget/add-sale

        [HttpPost("add-sale")]
        public async Task<IActionResult> AddSale(
            CreateSalesRecordRequest request)
        {
            try
            {
                int userId = GetCurrentUserId();

                var user = await _context.Users
                    .FirstOrDefaultAsync(x => x.Id == userId);

                if (user == null)
                    return Unauthorized();

                bool isManager = IsRole("Manager");

                bool isSalesEmployee =
                    IsRole("Employee") || IsRole("Sales");

                if (!isManager && !isSalesEmployee)
                    return Forbid();

                var target = await _context.SalesTargets
                    .FirstOrDefaultAsync(x =>
                        x.Id == request.SalesTargetId);

                if (target == null)
                    return NotFound("Target not found.");

                int employeeId;

                if (isManager)
                {
                    // Manager enters sales for an employee
                    employeeId = target.EmployeeId;
                }
                else
                {
                    var employee = await _context.Employees
                        .FirstOrDefaultAsync(x =>
                            x.UserId == userId ||
                            x.LoginUserId == userId);

                    if (employee == null)
                        return NotFound("Employee not found.");

                    employeeId = employee.Id;
                }

                var record =
                    await _targetService.AddSalesRecordAsync(
                        request.SalesTargetId,
                        employeeId,
                        userId,
                        request.SalesAmount,
                        request.Description);

                return Ok(new
                {
                    message = "Sales record submitted for verification.",
                    recordId = record.Id,
                    status = record.Status.ToString()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // 4. MANAGER VERIFIES SALES
        // PUT: api/SalesTarget/verify-sale/{id}

        [HttpPut("verify-sale/{id}")]
        public async Task<IActionResult> VerifySale(
            int id,
            VerifySalesRecordRequest request)
        {
            try
            {
                if (!IsRole("Manager"))
                    return Forbid();

                int managerId = GetCurrentUserId();

                await _targetService.VerifySalesRecordAsync(
                    id,
                    managerId,
                    request.Approved,
                    request.Remarks);

                return Ok(new
                {
                    message = request.Approved
                        ? "Sales verified successfully."
                        : "Sales record rejected."
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 5. MANAGER / ADMIN VIEW ALL TARGETS
        // GET: api/SalesTarget/all

        [HttpGet("all")]
        public async Task<IActionResult> GetAllTargets()
        {
            try
            {
                int userId = GetCurrentUserId();

                if (IsRole("Admin"))
                {
                    var allTargets =
                        await _targetService.GetAllTargetsAsync();

                    return Ok(allTargets);
                }

                if (IsRole("Manager"))
                {
                    var managerTargets = await _context.SalesTargets
                        .Include(x => x.Employee)
                        .Where(x => x.ManagerId == userId)
                        .ToListAsync();

                    return Ok(managerTargets);
                }

                return Forbid();
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        // 6. MANAGER / ADMIN VIEW INCENTIVES
        // GET: api/SalesTarget/incentives

        [HttpGet("incentives")]
        public async Task<IActionResult> GetIncentives()
        {
            try
            {
                int userId = GetCurrentUserId();

                if (IsRole("Admin"))
                {
                    var incentives =
                        await _incentiveService.GetAllIncentivesAsync();

                    return Ok(incentives);
                }

                if (IsRole("Manager"))
                {
                    var incentives = await _context.EmployeeIncentives
                        .Where(x => _context.SalesTargets.Any(t =>
                            t.Id == x.SalesTargetId &&
                            t.ManagerId == userId))
                        .ToListAsync();

                    return Ok(incentives);
                }

                return Forbid();
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        // 7. EMPLOYEE VIEWS OWN INCENTIVE
        // GET: api/SalesTarget/my-incentive

        [HttpGet("my-incentive")]
        public async Task<IActionResult> MyIncentive(
            [FromQuery] int targetId)
        {
            try
            {
                if (!IsRole("Employee") &&
                    !IsRole("Sales"))
                    return Forbid();

                int userId = GetCurrentUserId();

                var employee = await _context.Employees
                    .FirstOrDefaultAsync(x =>
                        x.UserId == userId ||
                        x.LoginUserId == userId);

                if (employee == null ||
                    !employee.Department.Equals(
                        "Sales",
                        StringComparison.OrdinalIgnoreCase))
                    return Forbid();

                var incentive = await _context.EmployeeIncentives
                    .FirstOrDefaultAsync(x =>
                        x.SalesTargetId == targetId &&
                        x.EmployeeId == employee.Id);

                if (incentive == null)
                    return NotFound("Incentive not found.");

                return Ok(incentive);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        // 8. MANAGER APPROVES INCENTIVE
        // POST: api/SalesTarget/approve-incentive/{id}

        [HttpPost("approve-incentive/{id}")]
        public async Task<IActionResult> ApproveIncentive(
            int id,
            ApproveIncentiveRequest request)
        {
            try
            {
                if (!IsRole("Manager"))
                    return Forbid();

                int managerId = GetCurrentUserId();

                await _incentiveService.ApproveIncentiveAsync(
                    id,
                    managerId);

                return Ok(new
                {
                    message = "Incentive approved successfully."
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        // RECALCULATE INCENTIVE
        // POST: api/SalesTarget/recalculate-incentive/{targetId}

        [HttpPost("recalculate-incentive/{targetId}")]
        public async Task<IActionResult> RecalculateIncentive(int targetId)
        {
            try
            {
                if (!IsRole("Manager"))
                    return Forbid();

                int managerId = GetCurrentUserId();

                var target = await _context.SalesTargets
                    .FirstOrDefaultAsync(x =>
                        x.Id == targetId &&
                        x.ManagerId == managerId);

                if (target == null)
                    return NotFound("Sales target not found.");

                var incentive =
                    await _incentiveService.CalculateIncentiveAsync(targetId);

                return Ok(new
                {
                    message = "Incentive calculated successfully.",
                    incentiveId = incentive.Id,
                    salesTargetId = incentive.SalesTargetId,
                    employeeId = incentive.EmployeeId,
                    targetAmount = incentive.TargetAmount,
                    totalSales = incentive.TotalSales,
                    extraSales = incentive.ExtraSales,
                    incentiveRate = incentive.IncentiveRate,
                    incentiveAmount = incentive.IncentiveAmount,
                    status = incentive.Status.ToString()
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("sales-employees")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetSalesEmployees()
        {
            int managerId = GetCurrentUserId();

            var employees = await _context.Employees
                .Where(x =>
                    x.Department == "Sales" &&
                    x.ManagerId == managerId)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Email,
                    x.Department
                })
                .ToListAsync();

            return Ok(employees);
        }




        // GET: api/SalesTarget/pending-sales
        [HttpGet("pending-sales")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetPendingSales()
        {
            int managerId = GetCurrentUserId();

            var records = await _context.SalesRecords
                .Include(x => x.Employee)
                .Include(x => x.SalesTarget)
                .Where(x =>
                    x.Status == SalesRecordStatus.Pending &&
                    x.SalesTarget != null &&
                    x.SalesTarget.ManagerId == managerId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    x.Id,
                    x.EmployeeId,
                    EmployeeName = x.Employee!.Name,
                    x.SalesTargetId,
                    x.SalesAmount,
                    x.Description,
                    x.SaleDate,
                    Status = x.Status.ToString()
                })
                .ToListAsync();

            return Ok(records);
        }






        // 10. EMPLOYEE VIEWS OWN SALES HISTORY
        // GET: api/SalesTarget/my-sales-history
        [HttpGet("my-sales-history")]
        public async Task<IActionResult> GetMySalesHistory()
        {
            try
            {
                if (!IsRole("Employee") && !IsRole("Sales"))
                    return Forbid();

                int userId = GetCurrentUserId();

                var employee = await _context.Employees
                    .FirstOrDefaultAsync(x =>
                        x.UserId == userId ||
                        x.LoginUserId == userId);

                if (employee == null)
                    return NotFound("Employee not found.");

                if (!string.Equals(
                    employee.Department,
                    "Sales",
                    StringComparison.OrdinalIgnoreCase))
                    return Forbid();

                var records = await _context.SalesRecords
                    .Where(x => x.EmployeeId == employee.Id)
                    .OrderByDescending(x => x.SaleDate)
                    .Select(x => new
                    {
                        x.Id,
                        x.SalesTargetId,
                        x.SalesAmount,
                        x.Description,
                        x.SaleDate,
                        Status = (int)x.Status,
                        x.VerificationRemarks,
                        x.VerifiedAt
                    })
                    .ToListAsync();

                return Ok(records);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }



        [HttpGet("sales-dashboard")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetSalesDashboard(
            [FromQuery] int month,
            [FromQuery] int year)
        {
            try
            {
                int managerId = GetCurrentUserId();

                if (month < 1 || month > 12 || year < 2000)
                    return BadRequest(new { message = "Invalid month or year." });

                var targets = await _context.SalesTargets
                    .Include(x => x.Employee)
                    .Include(x => x.SalesRecords)
                    .Where(x =>
                        x.ManagerId == managerId &&
                        x.Month == month &&
                        x.Year == year)
                    .ToListAsync();

                var employeePerformance = targets
                    .GroupBy(x => x.EmployeeId)
                    .Select(g =>
                    {
                        var target = g.First();

                        var verifiedSales = g
                            .SelectMany(x => x.SalesRecords)
                            .Where(x => x.Status == SalesRecordStatus.Verified)
                            .Sum(x => x.SalesAmount);

                        var pendingRecords = g
                            .SelectMany(x => x.SalesRecords)
                            .Count(x => x.Status == SalesRecordStatus.Pending);

                        var targetAmount = g.Sum(x => x.TargetAmount);

                        return new
                        {
                            EmployeeId = target.EmployeeId,
                            EmployeeName = target.Employee?.Name ?? "",
                            TargetAmount = targetAmount,
                            TotalSales = verifiedSales,
                            AchievementPercentage = targetAmount > 0
                                ? Math.Round(verifiedSales / targetAmount * 100, 2)
                                : 0,
                            PendingRecords = pendingRecords
                        };
                    })
                    .ToList();

                var totalTarget = targets.Sum(x => x.TargetAmount);

                var totalSales = targets
                    .SelectMany(x => x.SalesRecords)
                    .Where(x => x.Status == SalesRecordStatus.Verified)
                    .Sum(x => x.SalesAmount);

                var pendingCount = targets
                    .SelectMany(x => x.SalesRecords)
                    .Count(x => x.Status == SalesRecordStatus.Pending);

                var incentives = await _context.EmployeeIncentives
                    .Where(x => _context.SalesTargets.Any(t =>
                        t.Id == x.SalesTargetId &&
                        t.ManagerId == managerId &&
                        t.Month == month &&
                        t.Year == year))
                    .SumAsync(x => (decimal?)x.IncentiveAmount) ?? 0m;

                return Ok(new
                {
                    TotalSales = totalSales,
                    TotalTarget = totalTarget,

                    AchievementPercentage = totalTarget > 0
                        ? Math.Round(totalSales / totalTarget * 100, 2)
                        : 0,

                    TotalEmployees = targets.Select(x => x.EmployeeId)
                        .Distinct()
                        .Count(),

                    PendingSalesRecords = pendingCount,

                    TotalIncentives = incentives,

                    Employees = employeePerformance
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // ADMIN SALES DASHBOARD
        // GET: api/SalesTarget/admin-sales-dashboard

        [HttpGet("admin-sales-dashboard")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminSalesDashboard(
            [FromQuery] int month,
            [FromQuery] int year)
        {
            if (month < 1 || month > 12 || year < 2000 || year > 9999)
                return BadRequest(new { message = "Invalid month or year." });

            var targets = await _context.SalesTargets
                .AsNoTracking()
                .Include(x => x.Employee)
                .Include(x => x.SalesRecords)
                .Where(x => x.Month == month && x.Year == year)
                .ToListAsync();

            var totalTarget = targets.Sum(x => x.TargetAmount);

            var verifiedRecords = targets
                .SelectMany(x => x.SalesRecords)
                .Where(x => x.Status == SalesRecordStatus.Verified)
                .ToList();

            var totalSales = verifiedRecords.Sum(x => x.SalesAmount);

            var allRecords = targets
                .SelectMany(x => x.SalesRecords)
                .ToList();

            var pendingSales = allRecords.Count(x =>
                x.Status == SalesRecordStatus.Pending);

            var targetIds = targets.Select(x => x.Id).ToList();

            var totalIncentives = await _context.EmployeeIncentives
                .AsNoTracking()
                .Where(x => targetIds.Contains(x.SalesTargetId))
                .SumAsync(x => (decimal?)x.IncentiveAmount) ?? 0m;

            // EMPLOYEE-WISE PERFORMANCE

            var employeePerformance = targets
                .GroupBy(x => x.EmployeeId)
                .Select(g =>
                {
                    var employee = g.First().Employee;

                    var targetAmount = g.Sum(x => x.TargetAmount);

                    var sales = g.SelectMany(x => x.SalesRecords)
                        .Where(x => x.Status == SalesRecordStatus.Verified)
                        .Sum(x => x.SalesAmount);

                    return new
                    {
                        EmployeeId = g.Key,
                        EmployeeName = employee?.Name ?? "Unknown",
                        TargetAmount = targetAmount,
                        TotalSales = sales,
                        AchievementPercentage = targetAmount > 0
                            ? Math.Round(sales / targetAmount * 100, 2)
                            : 0
                    };
                })
                .ToList();

            // MANAGER-WISE PERFORMANCE

            var managerPerformance = targets
                .GroupBy(x => x.ManagerId)
                .Select(g =>
                {
                    var targetAmount = g.Sum(x => x.TargetAmount);

                    var sales = g.SelectMany(x => x.SalesRecords)
                        .Where(x => x.Status == SalesRecordStatus.Verified)
                        .Sum(x => x.SalesAmount);

                    return new
                    {
                        ManagerId = g.Key,
                        TotalEmployees = g.Select(x => x.EmployeeId)
                            .Distinct()
                            .Count(),
                        TargetAmount = targetAmount,
                        TotalSales = sales,
                        AchievementPercentage = targetAmount > 0
                            ? Math.Round(sales / targetAmount * 100, 2)
                            : 0
                    };
                })
                .ToList();

            return Ok(new
            {
                TotalSales = totalSales,
                TotalTarget = totalTarget,

                AchievementPercentage = totalTarget > 0
                    ? Math.Round(totalSales / totalTarget * 100, 2)
                    : 0,

                TotalEmployees = targets
                    .Select(x => x.EmployeeId)
                    .Distinct()
                    .Count(),

                TotalManagers = targets
                    .Select(x => x.ManagerId)
                    .Distinct()
                    .Count(),

                PendingSalesRecords = pendingSales,

                TotalIncentives = totalIncentives,

                EmployeePerformance = employeePerformance,

                ManagerPerformance = managerPerformance
            });
        }


    }
}

