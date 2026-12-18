
using Employee.Data.Models;

namespace employee.businesslogic
{
    public interface ISalesTargetRepository
    {
        Task<SalesTarget?> GetByIdAsync(int id);

        Task<SalesTarget?> GetEmployeeMonthlyTargetAsync(
            int employeeId,
            int month,
            int year);

        Task<List<SalesTarget>> GetAllAsync();

        Task<List<SalesTarget>> GetByEmployeeIdAsync(
            int employeeId);

        Task AddAsync(SalesTarget target);

        Task SaveChangesAsync();
    }
}

