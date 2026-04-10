using BusinessLogic.DTOs.Course;
using BusinessLogic.DTOs.Student;
using BusinessLogic.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class StudentDetailsForm : Form
{
    private readonly IStudentService _studentService;
    private readonly IServiceProvider _serviceProvider;
    private int _studentId;

    public StudentDetailsForm(IStudentService studentService, IServiceProvider serviceProvider)
    {
        _studentService = studentService;
        _serviceProvider = serviceProvider;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += StudentDetailsForm_Load;
        btnClose.Click += BtnClose_Click;
        btnEdit.Click += BtnEdit_Click;
    }

    public void SetStudentId(int studentId)
    {
        _studentId = studentId;
    }

    private async void StudentDetailsForm_Load(object? sender, EventArgs e)
    {
        await LoadStudentDetailsAsync();
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private async void BtnEdit_Click(object? sender, EventArgs e)
    {
        var result = await _studentService.GetStudentByIdAsync(_studentId);

        if (!result.Success || result.Data == null)
        {
            UIHelper.ShowError("Failed to load student for editing.");
            return;
        }

        using var editForm = _serviceProvider.GetRequiredService<StudentEditForm>();
        editForm.SetStudent(result.Data);
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadStudentDetailsAsync();
        }
    }

    private async Task LoadStudentDetailsAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _studentService.GetStudentWithCoursesAsync(_studentId);

            if (result.Success && result.Data != null)
            {
                DisplayStudentInfo(result.Data);
                DisplayCourses(result.Data);
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to load student details.");
                Close();
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while loading student details.");
            Close();
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void DisplayStudentInfo(StudentWithCoursesDto student)
    {
        Text = $"Student Details - {student.FullName}";
        lblFullName.Text = student.FullName;
        lblPhone.Text = string.IsNullOrEmpty(student.Phone)
            ? "No phone number"
            : $"📞 {student.Phone}";
    }

    private void DisplayCourses(StudentWithCoursesDto student)
    {
        if (student.Courses.Count == 0)
        {
            lblCoursesTitle.Text = "Enrolled Courses (None)";
            dgvCourses.DataSource = null;
            return;
        }

        lblCoursesTitle.Text = $"Enrolled Courses ({student.Courses.Count})";

        dgvCourses.DataSource = student.Courses;
        ConfigureCoursesGrid();
    }

    private void ConfigureCoursesGrid()
    {
        if (dgvCourses.Columns.Count == 0) return;

        // Using the fluent builder pattern
        dgvCourses.ConfigureColumns()
            .Column(nameof(StudentCoursesDto.Name), "Course Name", 120)
            .Column(nameof(StudentCoursesDto.Duration), "Duration (Hours)", 80)
            .Column(nameof(StudentCoursesDto.DepartmentName), "Department", 100)
            .Column(nameof(StudentCoursesDto.InstructorName), "Instructor", 100);
    }
}