using Microsoft.AspNetCore.Mvc;
using Employee.BusinessLogic;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public AdminController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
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

    }
}

