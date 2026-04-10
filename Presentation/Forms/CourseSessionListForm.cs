using BusinessLogic.DTOs.CourseSession;
using BusinessLogic.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class CourseSessionListForm : Form
{
    private readonly ICourseSessionService _sessionService;
    private readonly IServiceProvider _serviceProvider;

    public CourseSessionListForm(ICourseSessionService sessionService, IServiceProvider serviceProvider)
    {
        _sessionService = sessionService;
        _serviceProvider = serviceProvider;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += CourseSessionListForm_Load;
        btnRefresh.Click += BtnRefresh_Click;
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        btnManageAttendance.Click += BtnManageAttendance_Click;
        dgvSessions.CellDoubleClick += DgvSessions_CellDoubleClick;
    }

    private async void CourseSessionListForm_Load(object? sender, EventArgs e)
    {
        await LoadSessionsAsync();
    }

    private async void BtnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadSessionsAsync();
    }

    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        await AddSessionAsync();
    }

    private async void BtnEdit_Click(object? sender, EventArgs e)
    {
        await EditSessionAsync();
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        await DeleteSessionAsync();
    }

    private void BtnManageAttendance_Click(object? sender, EventArgs e)
    {
        ManageAttendance();
    }

    private async void DgvSessions_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            await EditSessionAsync();
    }

    private async Task LoadSessionsAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _sessionService.GetAllSessionsAsync();

            if (result.Success)
            {
                dgvSessions.DataSource = result.Data;
                ConfigureGridColumns();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to load sessions.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while loading sessions.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ConfigureGridColumns()
    {
        if (dgvSessions.Columns.Count > 0)
        {
            dgvSessions.ConfigureColumns()
                .Column("Id", "ID", 50)
                .Column("Title", "Session Title", 150)
                .Column("CourseName", "Course", 120)
                .Column("InstructorName", "Instructor", 120)
                .Column("Date", "Date", 100)
                .Column("AttendanceCount", "Attendance", 80)
                .Hide("CourseId")
                .Hide("InstructorId");
        }
    }

    private async Task AddSessionAsync()
    {
        using var editForm = _serviceProvider.GetRequiredService<CourseSessionEditForm>();
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadSessionsAsync();
        }
    }

    private async Task EditSessionAsync()
    {
        var selectedSession = GetSelectedSession();
        if (selectedSession == null)
        {
            UIHelper.ShowInfo("Please select a session to edit.");
            return;
        }

        using var editForm = _serviceProvider.GetRequiredService<CourseSessionEditForm>();
        editForm.SetSession(selectedSession);
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadSessionsAsync();
        }
    }

    private async Task DeleteSessionAsync()
    {
        var selectedSession = GetSelectedSession();
        if (selectedSession == null)
        {
            UIHelper.ShowInfo("Please select a session to delete.");
            return;
        }

        if (!UIHelper.Confirm($"Are you sure you want to delete '{selectedSession.Title}'?", "Confirm Delete"))
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _sessionService.DeleteSessionAsync(selectedSession.Id);

            if (result.Success)
            {
                UIHelper.ShowSuccess("Session deleted successfully.");
                await LoadSessionsAsync();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to delete session.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while deleting the session.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ManageAttendance()
    {
        var selectedSession = GetSelectedSession();
        if (selectedSession == null)
        {
            UIHelper.ShowInfo("Please select a session to manage attendance.");
            return;
        }

        using var attendanceForm = _serviceProvider.GetRequiredService<AttendanceForm>();
        attendanceForm.SetSession(selectedSession);
        attendanceForm.ShowDialog();
    }

    private CourseSessionDto? GetSelectedSession()
    {
        if (dgvSessions.SelectedRows.Count == 0)
            return null;

        return dgvSessions.SelectedRows[0].DataBoundItem as CourseSessionDto;
    }
}
