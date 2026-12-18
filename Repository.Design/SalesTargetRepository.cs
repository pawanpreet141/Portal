
using Employee.Data.Data;
using Employee.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace employee.businesslogic
{
    public class SalesTargetRepository : ISalesTargetRepository
    {
        private readonly EmployeeDbContext _context;

        public SalesTargetRepository(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<SalesTarget?> GetByIdAsync(int id)
        {
            return await _context.SalesTargets
                .Include(x => x.Employee)
                .Include(x => x.SalesRecords)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<SalesTarget?> GetEmployeeMonthlyTargetAsync(
            int employeeId,
            int month,
            int year)
        {
            return await _context.SalesTargets
                .Include(x => x.Employee)
                .FirstOrDefaultAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.Month == month &&
                    x.Year == year);
        }

        public async Task<List<SalesTarget>> GetAllAsync()
        {
            return await _context.SalesTargets
                .Include(x => x.Employee)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToListAsync();
        }

        public async Task<List<SalesTarget>> GetByEmployeeIdAsync(
            int employeeId)
        {
            return await _context.SalesTargets
                .Include(x => x.Employee)
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToListAsync();
        }

        public async Task AddAsync(SalesTarget target)
        {
            await _context.SalesTargets.AddAsync(target);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

