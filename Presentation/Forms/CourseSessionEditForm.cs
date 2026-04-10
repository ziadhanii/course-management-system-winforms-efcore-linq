using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Course;
using BusinessLogic.DTOs.CourseSession;
using BusinessLogic.DTOs.Instructor;
using BusinessLogic.Interfaces;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class CourseSessionEditForm : Form
{
    private readonly ICourseSessionService _sessionService;
    private readonly ICourseService _courseService;
    private readonly IInstructorService _instructorService;
    private CourseSessionDto? _session;
    private bool _isEditMode;

    public CourseSessionEditForm(
        ICourseSessionService sessionService,
        ICourseService courseService,
        IInstructorService instructorService)
    {
        _sessionService = sessionService;
        _courseService = courseService;
        _instructorService = instructorService;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += CourseSessionEditForm_Load;
        btnSave.Click += BtnSave_Click;
    }

    private async void CourseSessionEditForm_Load(object? sender, EventArgs e)
    {
        await LoadCoursesAsync();
        await LoadInstructorsAsync();
        if (_isEditMode)
        {
            PopulateForm();
        }
        else
        {
            dtpDate.Value = DateTime.Today;
        }
    }

    public void SetSession(CourseSessionDto session)
    {
        _session = session;
        _isEditMode = true;
    }

    private async Task LoadCoursesAsync()
    {
        try
        {
            var result = await _courseService.GetAllCoursesAsync();
            if (result.Success && result.Data != null)
            {
                cmbCourse.DisplayMember = "Name";
                cmbCourse.ValueMember = "Id";
                cmbCourse.DataSource = result.Data;
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Failed to load courses.");
        }
    }

    private async Task LoadInstructorsAsync()
    {
        try
        {
            var result = await _instructorService.GetAllInstructorsAsync();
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

    private void PopulateForm()
    {
        if (_session != null)
        {
            Text = "Edit Session";
            txtTitle.Text = _session.Title;
            dtpDate.Value = _session.Date;
            cmbCourse.SelectedValue = _session.CourseId;
            cmbInstructor.SelectedValue = _session.InstructorId;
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

            if (_isEditMode && _session != null)
            {
                var result = await _sessionService.UpdateSessionAsync(GetUpdateDto());

                if (result.Success)
                {
                    UIHelper.ShowSuccess("Session updated successfully.");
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
                var result = await _sessionService.CreateSessionAsync(GetCreateDto());

                if (result.Success)
                {
                    UIHelper.ShowSuccess("Session created successfully.");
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
            UIHelper.ShowError("Something went wrong while saving the session.");
        }
        finally
        {
            Cursor = Cursors.Default;
            btnSave.Enabled = true;
        }
    }

    private CourseSessionCreateDto GetCreateDto() => new()
    {
        Title = txtTitle.Text.Trim(),
        Date = dtpDate.Value,
        CourseId = (int)cmbCourse.SelectedValue!,
        InstructorId = (int)cmbInstructor.SelectedValue!
    };

    private CourseSessionUpdateDto GetUpdateDto() => new()
    {
        Id = _session!.Id,
        Title = txtTitle.Text.Trim(),
        Date = dtpDate.Value,
        CourseId = (int)cmbCourse.SelectedValue!,
        InstructorId = (int)cmbInstructor.SelectedValue!
    };

    private bool ValidateInput()
    {
        var isValid = true;

        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            errorProvider.SetError(txtTitle, "Session title is required");
            isValid = false;
        }

        if (cmbCourse.SelectedValue == null)
        {
            errorProvider.SetError(cmbCourse, "Course is required");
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
