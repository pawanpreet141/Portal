
using Employee.Data.Models;

namespace employee.businesslogic
{
    public interface ISalesRecordRepository
    {
        Task<SalesRecord?> GetByIdAsync(int id);

        Task<List<SalesRecord>> GetByTargetIdAsync(int targetId);

        Task<List<SalesRecord>> GetByEmployeeIdAsync(int employeeId);

        Task AddAsync(SalesRecord record);

        Task SaveChangesAsync();
    }
}

