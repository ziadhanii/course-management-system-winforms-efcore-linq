using BusinessLogic.DTOs.Course;
using BusinessLogic.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class CourseListForm : Form
{
    private readonly ICourseService _courseService;
    private readonly IServiceProvider _serviceProvider;

    public CourseListForm(ICourseService courseService, IServiceProvider serviceProvider)
    {
        _courseService = courseService;
        _serviceProvider = serviceProvider;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += CourseListForm_Load;
        btnRefresh.Click += BtnRefresh_Click;
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        dgvCourses.CellDoubleClick += DgvCourses_CellDoubleClick;
    }

    private async void CourseListForm_Load(object? sender, EventArgs e)
    {
        await LoadCoursesAsync();
    }

    private async void BtnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadCoursesAsync();
    }

    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        await AddCourseAsync();
    }

    private async void BtnEdit_Click(object? sender, EventArgs e)
    {
        await EditCourseAsync();
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        await DeleteCourseAsync();
    }

    private async void DgvCourses_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            await EditCourseAsync();
    }

    private async Task LoadCoursesAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _courseService.GetAllCoursesAsync();

            if (result.Success)
            {
                dgvCourses.DataSource = result.Data;
                ConfigureGridColumns();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to load courses.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while loading courses.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ConfigureGridColumns()
    {
        if (dgvCourses.Columns.Count > 0)
        {
            dgvCourses.ConfigureColumns()
                .Column("Id", "ID", 50)
                .Column("Name", "Course Name", 150)
                .Column("Duration", "Duration (Hours)", 80)
                .Column("DepartmentName", "Department", 120)
                .Column("InstructorName", "Instructor", 120)
                .Hide("DepartmentId")
                .Hide("InstructorId");
        }
    }

    private async Task AddCourseAsync()
    {
        using var editForm = _serviceProvider.GetRequiredService<CourseEditForm>();
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadCoursesAsync();
        }
    }

    private async Task EditCourseAsync()
    {
        var selectedCourse = GetSelectedCourse();
        if (selectedCourse == null)
        {
            UIHelper.ShowInfo("Please select a course to edit.");
            return;
        }

        using var editForm = _serviceProvider.GetRequiredService<CourseEditForm>();
        editForm.SetCourse(selectedCourse);
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadCoursesAsync();
        }
    }

    private async Task DeleteCourseAsync()
    {
        var selectedCourse = GetSelectedCourse();
        if (selectedCourse == null)
        {
            UIHelper.ShowInfo("Please select a course to delete.");
            return;
        }

        if (!UIHelper.Confirm($"Are you sure you want to delete '{selectedCourse.Name}'?", "Confirm Delete"))
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _courseService.DeleteCourseAsync(selectedCourse.Id);

            if (result.Success)
            {
                UIHelper.ShowSuccess("Course deleted successfully.");
                await LoadCoursesAsync();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to delete course.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while deleting the course.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private CourseDto? GetSelectedCourse()
    {
        if (dgvCourses.SelectedRows.Count == 0)
            return null;

        return dgvCourses.SelectedRows[0].DataBoundItem as CourseDto;
    }
}
