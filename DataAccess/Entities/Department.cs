using DataAccess.Interfaces;

namespace DataAccess.Entities;

public class Department : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public int? ManagerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;

    // Navigation
    public Instructor? Manager { get; set; }
    public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
