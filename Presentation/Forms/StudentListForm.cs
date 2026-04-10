using BusinessLogic.DTOs.Student;
using BusinessLogic.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class StudentListForm : Form
{
    private readonly IStudentService _studentService;
    private readonly IServiceProvider _serviceProvider;

    public StudentListForm(IStudentService studentService, IServiceProvider serviceProvider)
    {
        _studentService = studentService;
        _serviceProvider = serviceProvider;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += StudentListForm_Load;
        txtSearch.KeyDown += TxtSearch_KeyDown;
        btnSearch.Click += BtnSearch_Click;
        btnRefresh.Click += BtnRefresh_Click;
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        btnViewDetails.Click += BtnViewDetails_Click;
        dgvStudents.CellDoubleClick += DgvStudents_CellDoubleClick;
    }

    private async void StudentListForm_Load(object? sender, EventArgs e)
    {
        await LoadStudentsAsync();
    }

    private async void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            await SearchStudentsAsync();
    }

    private async void BtnSearch_Click(object? sender, EventArgs e)
    {
        await SearchStudentsAsync();
    }

    private async void BtnRefresh_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        await LoadStudentsAsync();
    }

    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        await AddStudentAsync();
    }

    private async void BtnEdit_Click(object? sender, EventArgs e)
    {
        await EditStudentAsync();
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        await DeleteStudentAsync();
    }

    private async void DgvStudents_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            await ViewStudentDetailsAsync();
    }

    private void BtnViewDetails_Click(object? sender, EventArgs e)
    {
        _ = ViewStudentDetailsAsync();
    }

    private async Task LoadStudentsAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _studentService.GetAllStudentsAsync();

            if (result.Success)
            {
                dgvStudents.DataSource = result.Data;
                ConfigureGridColumns();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to load students.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while loading students.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async Task SearchStudentsAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _studentService.SearchStudentsAsync(txtSearch.Text);

            if (result.Success)
            {
                dgvStudents.DataSource = result.Data;
                ConfigureGridColumns();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to search students.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while searching students.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ConfigureGridColumns()
    {
        if (dgvStudents.Columns.Count > 0)
        {
            if (dgvStudents.Columns["Id"] is { } idCol)
            {
                idCol.HeaderText = "ID";
                idCol.Width = 60;
            }
            if (dgvStudents.Columns["FirstName"] is { } firstNameCol)
                firstNameCol.HeaderText = "First Name";
            if (dgvStudents.Columns["LastName"] is { } lastNameCol)
                lastNameCol.HeaderText = "Last Name";
            if (dgvStudents.Columns["Phone"] is { } phoneCol)
                phoneCol.HeaderText = "Phone";
            if (dgvStudents.Columns["FullName"] is { } fullNameCol)
                fullNameCol.HeaderText = "Full Name";
        }
    }

    private async Task AddStudentAsync()
    {
        using var editForm = _serviceProvider.GetRequiredService<StudentEditForm>();
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadStudentsAsync();
        }
    }

    private async Task EditStudentAsync()
    {
        var selectedStudent = GetSelectedStudent();
        if (selectedStudent == null)
        {
            UIHelper.ShowInfo("Please select a student to edit.");
            return;
        }

        using var editForm = _serviceProvider.GetRequiredService<StudentEditForm>();
        editForm.SetStudent(selectedStudent);
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadStudentsAsync();
        }
    }

    private async Task DeleteStudentAsync()
    {
        var selectedStudent = GetSelectedStudent();
        if (selectedStudent == null)
        {
            UIHelper.ShowInfo("Please select a student to delete.");
            return;
        }

        if (!UIHelper.Confirm($"Are you sure you want to delete {selectedStudent.FullName}?", "Confirm Delete"))
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _studentService.DeleteStudentAsync(selectedStudent.Id);

            if (result.Success)
            {
                UIHelper.ShowSuccess("Student deleted successfully.");
                await LoadStudentsAsync();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to delete student.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while deleting the student.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private StudentDto? GetSelectedStudent()
    {
        if (dgvStudents.SelectedRows.Count == 0)
            return null;

        return dgvStudents.SelectedRows[0].DataBoundItem as StudentDto;
    }

    private async Task ViewStudentDetailsAsync()
    {
        var selectedStudent = GetSelectedStudent();
        if (selectedStudent == null)
        {
            UIHelper.ShowInfo("Please select a student to view.");
            return;
        }

        using var detailsForm = _serviceProvider.GetRequiredService<StudentDetailsForm>();
        detailsForm.SetStudentId(selectedStudent.Id);
        detailsForm.ShowDialog();

        // Refresh list in case student was edited from details form
        await LoadStudentsAsync();
    }
}
