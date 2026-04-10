using BusinessLogic.DTOs.Instructor;
using BusinessLogic.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class InstructorListForm : Form
{
    private readonly IInstructorService _instructorService;
    private readonly IServiceProvider _serviceProvider;

    public InstructorListForm(IInstructorService instructorService, IServiceProvider serviceProvider)
    {
        _instructorService = instructorService;
        _serviceProvider = serviceProvider;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += InstructorListForm_Load;
        btnRefresh.Click += BtnRefresh_Click;
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        dgvInstructors.CellDoubleClick += DgvInstructors_CellDoubleClick;
    }

    private async void InstructorListForm_Load(object? sender, EventArgs e)
    {
        await LoadInstructorsAsync();
    }

    private async void BtnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadInstructorsAsync();
    }

    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        await AddInstructorAsync();
    }

    private async void BtnEdit_Click(object? sender, EventArgs e)
    {
        await EditInstructorAsync();
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        await DeleteInstructorAsync();
    }

    private async void DgvInstructors_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            await EditInstructorAsync();
    }

    private async Task LoadInstructorsAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _instructorService.GetAllInstructorsAsync();

            if (result.Success)
            {
                dgvInstructors.DataSource = result.Data;
                ConfigureGridColumns();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to load instructors.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while loading instructors.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ConfigureGridColumns()
    {
        if (dgvInstructors.Columns.Count > 0)
        {
            dgvInstructors.ConfigureColumns()
                .Column("Id", "ID", 50)
                .Column("FullName", "Name", 150)
                .Column("Phone", "Phone", 100)
                .Column("DepartmentName", "Department", 120)
                .Hide("FirstName")
                .Hide("LastName")
                .Hide("DepartmentId");
        }
    }

    private async Task AddInstructorAsync()
    {
        using var editForm = _serviceProvider.GetRequiredService<InstructorEditForm>();
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadInstructorsAsync();
        }
    }

    private async Task EditInstructorAsync()
    {
        var selectedInstructor = GetSelectedInstructor();
        if (selectedInstructor == null)
        {
            UIHelper.ShowInfo("Please select an instructor to edit.");
            return;
        }

        using var editForm = _serviceProvider.GetRequiredService<InstructorEditForm>();
        editForm.SetInstructor(selectedInstructor);
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadInstructorsAsync();
        }
    }

    private async Task DeleteInstructorAsync()
    {
        var selectedInstructor = GetSelectedInstructor();
        if (selectedInstructor == null)
        {
            UIHelper.ShowInfo("Please select an instructor to delete.");
            return;
        }

        if (!UIHelper.Confirm($"Are you sure you want to delete '{selectedInstructor.FullName}'?", "Confirm Delete"))
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _instructorService.DeleteInstructorAsync(selectedInstructor.Id);

            if (result.Success)
            {
                UIHelper.ShowSuccess("Instructor deleted successfully.");
                await LoadInstructorsAsync();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to delete instructor.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while deleting the instructor.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private InstructorDto? GetSelectedInstructor()
    {
        if (dgvInstructors.SelectedRows.Count == 0)
            return null;

        return dgvInstructors.SelectedRows[0].DataBoundItem as InstructorDto;
    }
}
