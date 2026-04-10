using DataAccess.Entities;

namespace DataAccess.Interfaces;

public interface IDepartmentRepository : IGenericRepository<Department>
{
    Task<Department?> GetDepartmentWithDetailsAsync(int departmentId);
    Task<List<Department>> GetAllWithManagerAsync();
}
