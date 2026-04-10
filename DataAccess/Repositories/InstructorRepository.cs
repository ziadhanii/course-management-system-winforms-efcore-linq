using DataAccess.Context;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class InstructorRepository : GenericRepository<Instructor>, IInstructorRepository
{
    public InstructorRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Instructor?> GetInstructorWithCoursesAsync(int instructorId)
    {
        return await _dbSet
            .Include(i => i.Department)
            .Include(i => i.Courses)
            .FirstOrDefaultAsync(i => i.Id == instructorId);
    }

    public async Task<List<Instructor>> GetInstructorsByDepartmentAsync(int departmentId)
    {
        return await _dbSet
            .Include(i => i.Department)
            .Where(i => i.DepartmentId == departmentId)
            .ToListAsync();
    }

    public async Task<List<Instructor>> GetAllWithDepartmentAsync()
    {
        return await _dbSet
            .Include(i => i.Department)
            .ToListAsync();
    }
}
