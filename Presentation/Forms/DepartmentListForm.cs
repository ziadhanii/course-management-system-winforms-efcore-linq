using BusinessLogic.DTOs.Department;
using BusinessLogic.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class DepartmentListForm : Form
{
    private readonly IDepartmentService _departmentService;
    private readonly IServiceProvider _serviceProvider;

    public DepartmentListForm(IDepartmentService departmentService, IServiceProvider serviceProvider)
    {
        _departmentService = departmentService;
        _serviceProvider = serviceProvider;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += DepartmentListForm_Load;
        btnRefresh.Click += BtnRefresh_Click;
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        dgvDepartments.CellDoubleClick += DgvDepartments_CellDoubleClick;
    }

    private async void DepartmentListForm_Load(object? sender, EventArgs e)
    {
        await LoadDepartmentsAsync();
    }

    private async void BtnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadDepartmentsAsync();
    }

    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        await AddDepartmentAsync();
    }

    private async void BtnEdit_Click(object? sender, EventArgs e)
    {
        await EditDepartmentAsync();
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        await DeleteDepartmentAsync();
    }

    private async void DgvDepartments_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            await EditDepartmentAsync();
    }

    private async Task LoadDepartmentsAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _departmentService.GetAllDepartmentsAsync();

            if (result.Success)
            {
                dgvDepartments.DataSource = result.Data;
                ConfigureGridColumns();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to load departments.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while loading departments.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ConfigureGridColumns()
    {
        if (dgvDepartments.Columns.Count > 0)
        {
            dgvDepartments.ConfigureColumns()
                .Column("Id", "ID", 50)
                .Column("Name", "Department Name", 150)
                .Column("Location", "Location", 120)
                .Column("ManagerName", "Manager", 120)
                .Hide("ManagerId");
        }
    }

    private async Task AddDepartmentAsync()
    {
        using var editForm = _serviceProvider.GetRequiredService<DepartmentEditForm>();
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadDepartmentsAsync();
        }
    }

    private async Task EditDepartmentAsync()
    {
        var selectedDepartment = GetSelectedDepartment();
        if (selectedDepartment == null)
        {
            UIHelper.ShowInfo("Please select a department to edit.");
            return;
        }

        using var editForm = _serviceProvider.GetRequiredService<DepartmentEditForm>();
        editForm.SetDepartment(selectedDepartment);
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            await LoadDepartmentsAsync();
        }
    }

    private async Task DeleteDepartmentAsync()
    {
        var selectedDepartment = GetSelectedDepartment();
        if (selectedDepartment == null)
        {
            UIHelper.ShowInfo("Please select a department to delete.");
            return;
        }

        if (!UIHelper.Confirm($"Are you sure you want to delete '{selectedDepartment.Name}'?", "Confirm Delete"))
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _departmentService.DeleteDepartmentAsync(selectedDepartment.Id);

            if (result.Success)
            {
                UIHelper.ShowSuccess("Department deleted successfully.");
                await LoadDepartmentsAsync();
            }
            else
            {
                UIHelper.ShowError(result.ErrorMessage ?? "Failed to delete department.");
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Something went wrong while deleting the department.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private DepartmentDto? GetSelectedDepartment()
    {
        if (dgvDepartments.SelectedRows.Count == 0)
            return null;

        return dgvDepartments.SelectedRows[0].DataBoundItem as DepartmentDto;
    }
}
