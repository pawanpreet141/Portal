using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Employee.BusinessLogic;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly LeaveAccrualService _leaveAccrualService;
        private readonly IWebHostEnvironment _environment;

        public AdminController(
            IEmployeeService employeeService,
            LeaveAccrualService leaveAccrualService,
            IWebHostEnvironment environment)
        {
            _employeeService = employeeService;
            _leaveAccrualService = leaveAccrualService;
            _environment = environment;
        }

        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var result =
                await _employeeService.GetAdminDashboardStatsAsync();

            return Ok(result);
        }

        [HttpGet("dashboard-people")]
        public async Task<IActionResult> GetDashboardPeople(
            [FromQuery] string role)
        {
            try
            {
                var result =
                    await _employeeService.GetDashboardPeopleAsync(role);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // TEMPORARY MONTHLY LEAVE TEST API
        [Authorize(Roles = "Admin")]
        [HttpPost("test-monthly-leave-credit")]
        public async Task<IActionResult> TestMonthlyLeaveCredit()
        {
            if (!_environment.IsDevelopment())
                return NotFound();

            try
            {
                await _leaveAccrualService.CreditMonthlyLeavesAsync();

                return Ok(new
                {
                    message = "Monthly leave credit executed successfully."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
