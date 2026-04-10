using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Student;
using BusinessLogic.Interfaces;
using Presentation.Helpers;

namespace Presentation.Forms;

public partial class StudentEditForm : Form
{
    private readonly IStudentService _studentService;
    private StudentDto? _student;
    private bool _isEditMode;

    public StudentEditForm(IStudentService studentService)
    {
        _studentService = studentService;
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        btnSave.Click += BtnSave_Click;
    }

    public void SetStudent(StudentDto student)
    {
        _student = student;
        _isEditMode = true;
        PopulateForm();
    }

    private void PopulateForm()
    {
        if (_student != null)
        {
            Text = "Edit Student";
            txtFirstName.Text = _student.FirstName;
            txtLastName.Text = _student.LastName;
            txtPhone.Text = _student.Phone;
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

            if (_isEditMode && _student != null)
            {
                var result = await _studentService.UpdateStudentAsync(GetUpdateDto());

                if (result.Success)
                {
                    UIHelper.ShowSuccess("Student updated successfully.");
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
                var result = await _studentService.CreateStudentAsync(GetCreateDto());

                if (result.Success)
                {
                    UIHelper.ShowSuccess("Student created successfully.");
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
            UIHelper.ShowError("Something went wrong while saving the student.");
        }
        finally
        {
            Cursor = Cursors.Default;
            btnSave.Enabled = true;
        }
    }

    private StudentCreateDto GetCreateDto() => new()
    {
        FirstName = txtFirstName.Text.Trim(),
        LastName = txtLastName.Text.Trim(),
        Phone = txtPhone.Text.Trim()
    };

    private StudentUpdateDto GetUpdateDto() => new()
    {
        Id = _student!.Id,
        FirstName = txtFirstName.Text.Trim(),
        LastName = txtLastName.Text.Trim(),
        Phone = txtPhone.Text.Trim()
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
