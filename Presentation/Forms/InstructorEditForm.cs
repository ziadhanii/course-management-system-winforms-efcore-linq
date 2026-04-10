using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Department;
using BusinessLogic.DTOs.Instructor;
using BusinessLogic.Interfaces;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class InstructorEditForm : Form
{
    private readonly IInstructorService _instructorService;
    private readonly IDepartmentService _departmentService;
    private InstructorDto? _instructor;
    private bool _isEditMode;

    public InstructorEditForm(IInstructorService instructorService, IDepartmentService departmentService)
    {
        _instructorService = instructorService;
        _departmentService = departmentService;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        Load += InstructorEditForm_Load;
        btnSave.Click += BtnSave_Click;
    }

    private async void InstructorEditForm_Load(object? sender, EventArgs e)
    {
        await LoadDepartmentsAsync();
        if (_isEditMode)
        {
            PopulateForm();
        }
    }

    public void SetInstructor(InstructorDto instructor)
    {
        _instructor = instructor;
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
            }
        }
        catch (Exception)
        {
            UIHelper.ShowError("Failed to load departments.");
        }
    }

    private void PopulateForm()
    {
        if (_instructor != null)
        {
            Text = "Edit Instructor";
            txtFirstName.Text = _instructor.FirstName;
            txtLastName.Text = _instructor.LastName;
            txtPhone.Text = _instructor.Phone;
            cmbDepartment.SelectedValue = _instructor.DepartmentId;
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

            if (_isEditMode && _instructor != null)
            {
                var result = await _instructorService.UpdateInstructorAsync(GetUpdateDto());

                if (result.Success)
                {
                    UIHelper.ShowSuccess("Instructor updated successfully.");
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
                var result = await _instructorService.CreateInstructorAsync(GetCreateDto());

                if (result.Success)
                {
                    UIHelper.ShowSuccess("Instructor created successfully.");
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
            UIHelper.ShowError("Something went wrong while saving the instructor.");
        }
        finally
        {
            Cursor = Cursors.Default;
            btnSave.Enabled = true;
        }
    }

    private InstructorCreateDto GetCreateDto() => new()
    {
        FirstName = txtFirstName.Text.Trim(),
        LastName = txtLastName.Text.Trim(),
        Phone = txtPhone.Text.Trim(),
        DepartmentId = (int)cmbDepartment.SelectedValue!
    };

    private InstructorUpdateDto GetUpdateDto() => new()
    {
        Id = _instructor!.Id,
        FirstName = txtFirstName.Text.Trim(),
        LastName = txtLastName.Text.Trim(),
        Phone = txtPhone.Text.Trim(),
        DepartmentId = (int)cmbDepartment.SelectedValue!
    };

    private bool ValidateInput()
    {
        var isValid = true;

        if (string.IsNullOrWhiteSpace(txtFirstName.Text))
        {
            errorProvider.SetError(txtFirstName, "First name is required");
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(txtLastName.Text))
        {
            errorProvider.SetError(txtLastName, "Last name is required");
            isValid = false;
        }

        if (cmbDepartment.SelectedValue == null)
        {
            errorProvider.SetError(cmbDepartment, "Department is required");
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
