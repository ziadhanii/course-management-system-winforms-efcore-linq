using Microsoft.Extensions.DependencyInjection;

namespace Presentation.Forms;

public partial class MainForm : Form
{
    private readonly IServiceProvider _serviceProvider;

    public MainForm(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        SetupEventHandlers();
        CenterNavigationPanel();
    }

    private void SetupEventHandlers()
    {
        btnStudents.Click += BtnStudents_Click;
        btnCourses.Click += BtnCourses_Click;
        btnSessions.Click += BtnSessions_Click;
        btnInstructors.Click += BtnInstructors_Click;
        btnDepartments.Click += BtnDepartments_Click;
        Resize += MainForm_Resize;
    }

    private void MainForm_Resize(object? sender, EventArgs e)
    {
        CenterNavigationPanel();
    }

    private void CenterNavigationPanel()
    {
        pnlNavigation.Left = (pnlContent.Width - pnlNavigation.Width) / 2;
        pnlNavigation.Top = (pnlContent.Height - pnlNavigation.Height) / 2 - 20;
    }

    private void BtnStudents_Click(object? sender, EventArgs e)
    {
        using var form = _serviceProvider.GetRequiredService<StudentListForm>();
        form.ShowDialog();
    }

    private void BtnCourses_Click(object? sender, EventArgs e)
    {
        using var form = _serviceProvider.GetRequiredService<CourseListForm>();
        form.ShowDialog();
    }

    private void BtnSessions_Click(object? sender, EventArgs e)
    {
        using var form = _serviceProvider.GetRequiredService<CourseSessionListForm>();
        form.ShowDialog();
    }

    private void BtnInstructors_Click(object? sender, EventArgs e)
    {
        using var form = _serviceProvider.GetRequiredService<InstructorListForm>();
        form.ShowDialog();
    }

    private void BtnDepartments_Click(object? sender, EventArgs e)
    {
        using var form = _serviceProvider.GetRequiredService<DepartmentListForm>();
        form.ShowDialog();
    }
}
