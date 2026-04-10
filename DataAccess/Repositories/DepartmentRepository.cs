using DataAccess.Context;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
{
    public DepartmentRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Department?> GetDepartmentWithDetailsAsync(int departmentId)
    {
        return await _dbSet
            .Include(d => d.Manager)
            .Include(d => d.Instructors)
            .Include(d => d.Courses)
            .FirstOrDefaultAsync(d => d.Id == departmentId);
    }

    public async Task<List<Department>> GetAllWithManagerAsync()
    {
        return await _dbSet
            .Include(d => d.Manager)
            .ToListAsync();
    }
}
