using Employee.Data.Models;

namespace employee.businesslogic
{
    public interface ISalesTargetService
    {
        Task<SalesTarget> AssignTargetAsync(
            int employeeId,
            int managerId,
            decimal targetAmount,
            int month,
            int year);

        Task<SalesRecord> AddSalesRecordAsync(
            int targetId,
            int employeeId,
            int enteredByUserId,
            decimal salesAmount,
            string? description);

        Task VerifySalesRecordAsync(
            int recordId,
            int managerId,
            bool approved,
            string? remarks);

        Task<List<SalesTarget>> GetEmployeeTargetsAsync(
            int employeeId);

        Task<List<SalesTarget>> GetAllTargetsAsync();
    }
}

