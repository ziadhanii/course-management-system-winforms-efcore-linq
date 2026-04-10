using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Course;
using BusinessLogic.DTOs.Department;
using BusinessLogic.DTOs.Instructor;
using BusinessLogic.Interfaces;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class CourseEditForm : Form
{
    private readonly ICourseService _courseService;
    private readonly IDepartmentService _departmentService;
    private readonly IInstructorService _instructorService;
    private CourseDto? _course;
    private bool _isEditMode;

    public CourseEditForm(
        ICourseService courseService,
        IDepartmentService departmentService,
        IInstructorService instructorService)
    {
        _courseService = courseService;
        _departmentService = departmentService;
        _instructorService = instructorService;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += CourseEditForm_Load;
        btnSave.Click += BtnSave_Click;
        cmbDepartment.SelectedIndexChanged += CmbDepartment_SelectedIndexChanged;
    }

    private async void CourseEditForm_Load(object? sender, EventArgs e)
    {
        await LoadDepartmentsAsync();
        if (_isEditMode)
        {
            PopulateForm();
        }
    }

    public void SetCourse(CourseDto course)
    {
        _course = course;
        _isEditMode = true;
    }

    private async Task LoadDepartmentsAsync()
    {
        try
        {
            var result = await _departmentService.GetAllDepartmentsAsync();
            if (result.Success && result.Data != null)
            {
                cmbDepartment.DisplayMember = "Name";
                cmbDepartment.ValueMember = "Id";
                cmbDepartment.DataSource = result.Data;

                if (cmbDepartment.Items.Count > 0)
                {
                    await LoadInstructorsForDepartmentAsync((int)cmbDepartment.SelectedValue!);
                }
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Failed to load departments.");
        }
    }

    private async Task LoadInstructorsForDepartmentAsync(int departmentId)
    {
        try
        {
            var result = await _instructorService.GetInstructorsByDepartmentAsync(departmentId);
            if (result.Success && result.Data != null)
            {
                cmbInstructor.DisplayMember = "FullName";
                cmbInstructor.ValueMember = "Id";
                cmbInstructor.DataSource = result.Data;
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Failed to load instructors.");
        }
    }

    private async void CmbDepartment_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbDepartment.SelectedValue is int departmentId)
        {
            await LoadInstructorsForDepartmentAsync(departmentId);
        }
    }

    private void PopulateForm()
    {
        if (_course != null)
        {
            Text = "Edit Course";
            txtName.Text = _course.Name;
            numDuration.Value = _course.Duration;
            cmbDepartment.SelectedValue = _course.DepartmentId;
            cmbInstructor.SelectedValue = _course.InstructorId;
        }
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        await SaveAsync();
    }

    private async Task SaveAsync()
    {
        errorProvider.Clear();

        if (!ValidateInput())
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            btnSave.Enabled = false;

            if (_isEditMode && _course != null)
            {
                var result = await _courseService.UpdateCourseAsync(GetUpdateDto());

                if (result.Success)
                {
                    UIHelper.ShowSuccess("Course updated successfully.");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    ShowErrors(result);
                }
            }
            else
            {
                var result = await _courseService.CreateCourseAsync(GetCreateDto());

                if (result.Success)
                {
                    UIHelper.ShowSuccess("Course created successfully.");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    ShowErrors(result);
                }
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while saving the course.");
        }
        finally
        {
            Cursor = Cursors.Default;
            btnSave.Enabled = true;
        }
    }

    private CourseCreateDto GetCreateDto() => new()
    {
        Name = txtName.Text.Trim(),
        Duration = (int)numDuration.Value,
        DepartmentId = (int)cmbDepartment.SelectedValue!,
        InstructorId = (int)cmbInstructor.SelectedValue!
    };

    private CourseUpdateDto GetUpdateDto() => new()
    {
        Id = _course!.Id,
        Name = txtName.Text.Trim(),
        Duration = (int)numDuration.Value,
        DepartmentId = (int)cmbDepartment.SelectedValue!,
        InstructorId = (int)cmbInstructor.SelectedValue!
    };

    private bool ValidateInput()
    {
        var isValid = true;

        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            errorProvider.SetError(txtName, "Course name is required");
            isValid = false;
        }

        if (numDuration.Value <= 0)
        {
            errorProvider.SetError(numDuration, "Duration must be greater than 0");
            isValid = false;
        }

        if (cmbDepartment.SelectedValue == null)
        {
            errorProvider.SetError(cmbDepartment, "Department is required");
            isValid = false;
        }

        if (cmbInstructor.SelectedValue == null)
        {
            errorProvider.SetError(cmbInstructor, "Instructor is required");
            isValid = false;
        }

        return isValid;
    }

    private void ShowErrors<T>(Result<T> result)
    {
        if (result.ValidationErrors.Count > 0)
        {
            UIHelper.ShowValidationErrors(result.ValidationErrors);
        }
        else if (!string.IsNullOrEmpty(result.ErrorMessage))
        {
            UIHelper.ShowError(result.ErrorMessage);
        }
    }
}
