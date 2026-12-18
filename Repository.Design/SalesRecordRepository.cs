
using Employee.Data.Data;
using Employee.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace employee.businesslogic
{
    public class SalesRecordRepository : ISalesRecordRepository
    {
        private readonly EmployeeDbContext _context;

        public SalesRecordRepository(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<SalesRecord?> GetByIdAsync(int id)
        {
            return await _context.SalesRecords
                .Include(x => x.Employee)
                .Include(x => x.SalesTarget)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<SalesRecord>> GetByTargetIdAsync(
            int targetId)
        {
            return await _context.SalesRecords
                .Include(x => x.Employee)
                .Where(x => x.SalesTargetId == targetId)
                .OrderByDescending(x => x.SaleDate)
                .ToListAsync();
        }

        public async Task<List<SalesRecord>> GetByEmployeeIdAsync(
            int employeeId)
        {
            return await _context.SalesRecords
                .Include(x => x.SalesTarget)
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.SaleDate)
                .ToListAsync();
        }

        public async Task AddAsync(SalesRecord record)
        {
            await _context.SalesRecords.AddAsync(record);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

