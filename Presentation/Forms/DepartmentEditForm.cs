using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Department;
using BusinessLogic.DTOs.Instructor;
using BusinessLogic.Interfaces;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class DepartmentEditForm : Form
{
    private readonly IDepartmentService _departmentService;
    private readonly IInstructorService _instructorService;
    private DepartmentDto? _department;
    private bool _isEditMode;

    public DepartmentEditForm(IDepartmentService departmentService, IInstructorService instructorService)
    {
        _departmentService = departmentService;
        _instructorService = instructorService;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += DepartmentEditForm_Load;
        btnSave.Click += BtnSave_Click;
    }

    private async void DepartmentEditForm_Load(object? sender, EventArgs e)
    {
        await LoadInstructorsAsync();
        if (_isEditMode)
        {
            PopulateForm();
        }
    }

    public void SetDepartment(DepartmentDto department)
    {
        _department = department;
        _isEditMode = true;
    }

    private async Task LoadInstructorsAsync()
    {
        try
        {
            var result = await _instructorService.GetAllInstructorsAsync();
            if (result.Success && result.Data != null)
            {
                var instructors = result.Data;
                instructors.Insert(0, new InstructorDto { Id = 0, FirstName = "(No", LastName = "Manager)" });
                cmbManager.DisplayMember = "FullName";
                cmbManager.ValueMember = "Id";
                cmbManager.DataSource = instructors;

                // Set manager after data is loaded
                if (_isEditMode && _department != null)
                {
                    cmbManager.SelectedValue = _department.ManagerId ?? 0;
                }
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Failed to load instructors.");
        }
    }

    private void PopulateForm()
    {
        if (_department != null)
        {
            Text = "Edit Department";
            txtName.Text = _department.Name;
            txtLocation.Text = _department.Location;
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

            if (_isEditMode && _department != null)
            {
                var result = await _departmentService.UpdateDepartmentAsync(GetUpdateDto());

                if (result.Success)
                {
                    UIHelper.ShowSuccess("Department updated successfully.");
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
                var result = await _departmentService.CreateDepartmentAsync(GetCreateDto());

                if (result.Success)
                {
                    UIHelper.ShowSuccess("Department created successfully.");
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
            UIHelper.ShowError("Something went wrong while saving the department.");
        }
        finally
        {
            Cursor = Cursors.Default;
            btnSave.Enabled = true;
        }
    }

    private DepartmentCreateDto GetCreateDto() => new()
    {
        Name = txtName.Text.Trim(),
        Location = txtLocation.Text.Trim(),
        ManagerId = (int?)cmbManager.SelectedValue == 0 ? null : (int?)cmbManager.SelectedValue
    };

    private DepartmentUpdateDto GetUpdateDto() => new()
    {
        Id = _department!.Id,
        Name = txtName.Text.Trim(),
        Location = txtLocation.Text.Trim(),
        ManagerId = (int?)cmbManager.SelectedValue == 0 ? null : (int?)cmbManager.SelectedValue
    };

    private bool ValidateInput()
    {
        var isValid = true;

        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            errorProvider.SetError(txtName, "Department name is required");
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(txtLocation.Text))
        {
            errorProvider.SetError(txtLocation, "Location is required");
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
