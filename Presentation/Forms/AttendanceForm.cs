using BusinessLogic.DTOs.CourseSession;
using BusinessLogic.DTOs.Student;
using BusinessLogic.Interfaces;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class AttendanceForm : Form
{
    private readonly ICourseSessionService _sessionService;
    private readonly IStudentService _studentService;
    private CourseSessionDto? _session;

    public AttendanceForm(ICourseSessionService sessionService, IStudentService studentService)
    {
        _sessionService = sessionService;
        _studentService = studentService;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += AttendanceForm_Load;
        btnAddStudent.Click += BtnAddStudent_Click;
        btnRemove.Click += BtnRemove_Click;
        btnSaveGrade.Click += BtnSaveGrade_Click;
        dgvAttendance.SelectionChanged += DgvAttendance_SelectionChanged;
    }

    public void SetSession(CourseSessionDto session)
    {
        _session = session;
    }

    private async void AttendanceForm_Load(object? sender, EventArgs e)
    {
        if (_session != null)
        {
            Text = $"Attendance - {_session.Title}";
            lblSessionInfo.Text = $"Session: {_session.Title} | Course: {_session.CourseName} | Date: {_session.Date:d}";
        }
        await LoadStudentsAsync();
        await LoadAttendanceAsync();
    }

    private async Task LoadStudentsAsync()
    {
        try
        {
            var result = await _studentService.GetAllStudentsAsync();
            if (result.Success && result.Data != null)
            {
                cmbStudent.DisplayMember = "FullName";
                cmbStudent.ValueMember = "Id";
                cmbStudent.DataSource = result.Data;
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Failed to load students.");
        }
    }

    private async Task LoadAttendanceAsync()
    {
        if (_session == null) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _sessionService.GetSessionAttendanceAsync(_session.Id);

            if (result.Success)
            {
                dgvAttendance.DataSource = result.Data;
                ConfigureGridColumns();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to load attendance.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while loading attendance.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ConfigureGridColumns()
    {
        if (dgvAttendance.Columns.Count > 0)
        {
            dgvAttendance.ConfigureColumns()
                .Column("Id", "ID", 50)
                .Column("StudentName", "Student", 150)
                .Column("Grade", "Grade", 80)
                .Column("Notes", "Notes", 200)
                .Hide("CourseSessionId")
                .Hide("SessionTitle")
                .Hide("StudentId");
        }
    }

    private async void BtnAddStudent_Click(object? sender, EventArgs e)
    {
        if (_session == null || cmbStudent.SelectedValue == null)
        {
            UIHelper.ShowInfo("Please select a student.");
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            var dto = new AttendanceCreateDto
            {
                CourseSessionId = _session.Id,
                StudentId = (int)cmbStudent.SelectedValue
            };

            var result = await _sessionService.AddAttendanceAsync(dto);

            if (result.Success)
            {
                await LoadAttendanceAsync();
            }
            else
            {
                if (result.ValidationErrors.Count > 0)
                    UIHelper.ShowValidationErrors(result.ValidationErrors);
                else
                    UIHelper.ShowError(result.ErrorMessage ?? "Failed to add student.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while adding student.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async void BtnRemove_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedAttendance();
        if (selected == null)
        {
            UIHelper.ShowInfo("Please select an attendance record to remove.");
            return;
        }

        if (!UIHelper.Confirm($"Remove {selected.StudentName} from attendance?", "Confirm Remove"))
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _sessionService.DeleteAttendanceAsync(selected.Id);

            if (result.Success)
            {
                await LoadAttendanceAsync();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to remove attendance.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while removing attendance.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async void BtnSaveGrade_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedAttendance();
        if (selected == null)
        {
            UIHelper.ShowInfo("Please select an attendance record to update.");
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            var dto = new AttendanceUpdateDto
            {
                Id = selected.Id,
                Grade = string.IsNullOrWhiteSpace(txtGrade.Text) ? null : int.Parse(txtGrade.Text),
                Notes = txtNotes.Text.Trim()
            };

            var result = await _sessionService.UpdateAttendanceAsync(dto);

            if (result.Success)
            {
                UIHelper.ShowSuccess("Grade saved successfully.");
                await LoadAttendanceAsync();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to save grade.");
            }
        }
        catch (FormatException)
        {
            UIHelper.ShowError("Grade must be a valid number.");
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while saving grade.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }



    private void DgvAttendance_SelectionChanged(object? sender, EventArgs e)
    {
        var selected = GetSelectedAttendance();
        if (selected != null)
        {
            txtGrade.Text = selected.Grade?.ToString() ?? "";
            txtNotes.Text = selected.Notes ?? "";
        }
        else
        {
            txtGrade.Clear();
            txtNotes.Clear();
        }
    }

    private AttendanceDto? GetSelectedAttendance()
    {
        if (dgvAttendance.SelectedRows.Count == 0)
            return null;

        return dgvAttendance.SelectedRows[0].DataBoundItem as AttendanceDto;
    }

}
