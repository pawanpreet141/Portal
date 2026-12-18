using Employee.Data.Models;

namespace employee.businesslogic
{
    public interface IIncentiveService
    {
        Task<EmployeeIncentive> CalculateIncentiveAsync(
            int targetId);

        Task ApproveIncentiveAsync(
            int incentiveId,
            int managerId);

        Task<List<EmployeeIncentive>> GetAllIncentivesAsync();

        Task<EmployeeIncentive?> GetIncentiveByTargetIdAsync(
            int targetId);
    }
}
