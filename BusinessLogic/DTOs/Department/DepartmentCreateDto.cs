namespace BusinessLogic.DTOs.Department;

public class DepartmentCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int? ManagerId { get; set; }
}
