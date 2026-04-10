using DataAccess.Context;
using DataAccess.Interfaces;

namespace DataAccess.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private bool _disposed;

    private IStudentRepository? _students;
    private ICourseRepository? _courses;
    private IInstructorRepository? _instructors;
    private IDepartmentRepository? _departments;
    private ICourseStudentRepository? _courseStudents;
    private ICourseSessionRepository? _courseSessions;
    private ICourseSessionAttendanceRepository? _courseSessionAttendances;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IStudentRepository Students => _students ??= new StudentRepository(_context);
    public ICourseRepository Courses => _courses ??= new CourseRepository(_context);
    public IInstructorRepository Instructors => _instructors ??= new InstructorRepository(_context);
    public IDepartmentRepository Departments => _departments ??= new DepartmentRepository(_context);
    public ICourseStudentRepository CourseStudents => _courseStudents ??= new CourseStudentRepository(_context);
    public ICourseSessionRepository CourseSessions => _courseSessions ??= new CourseSessionRepository(_context);
    public ICourseSessionAttendanceRepository CourseSessionAttendances => _courseSessionAttendances ??= new CourseSessionAttendanceRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }


    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();
        }
        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
