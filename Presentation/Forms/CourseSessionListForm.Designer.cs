namespace Presentation.Forms;

partial class CourseSessionListForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlButtons;
    private Button btnRefresh;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnManageAttendance;
    private DataGridView dgvSessions;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlButtons = new Panel();
        btnManageAttendance = new Button();
        btnRefresh = new Button();
        btnDelete = new Button();
        btnEdit = new Button();
        btnAdd = new Button();
        dgvSessions = new DataGridView();

        pnlButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
        SuspendLayout();

        // ================= Panel =================
        pnlButtons.Controls.Add(btnManageAttendance);
        pnlButtons.Controls.Add(btnRefresh);
        pnlButtons.Controls.Add(btnDelete);
        pnlButtons.Controls.Add(btnEdit);
        pnlButtons.Controls.Add(btnAdd);
        pnlButtons.Dock = DockStyle.Top;
        pnlButtons.Height = 80;
        pnlButtons.Padding = new Padding(20, 20, 20, 20);

        // ================= Buttons =================

        btnAdd.Text = "Add New";
        btnAdd.Size = new Size(120, 40);
        btnAdd.Location = new Point(20, 20);
        StyleButton(btnAdd);

        btnEdit.Text = "Edit";
        btnEdit.Size = new Size(120, 40);
        btnEdit.Location = new Point(150, 20);
        StyleButton(btnEdit);

        btnDelete.Text = "Delete";
        btnDelete.Size = new Size(120, 40);
        btnDelete.Location = new Point(280, 20);
        StyleButton(btnDelete);

        btnRefresh.Text = "Refresh";
        btnRefresh.Size = new Size(120, 40);
        btnRefresh.Location = new Point(410, 20);
        StyleButton(btnRefresh);

        btnManageAttendance.Text = "Manage Attendance";
        btnManageAttendance.Size = new Size(180, 40);
        btnManageAttendance.Location = new Point(550, 20);
        StyleButton(btnManageAttendance);

        // ================= DataGrid =================
        dgvSessions.AllowUserToAddRows = false;
        dgvSessions.AllowUserToDeleteRows = false;
        dgvSessions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSessions.BackgroundColor = SystemColors.Window;
        dgvSessions.BorderStyle = BorderStyle.None;
        dgvSessions.ColumnHeadersHeight = 40;
        dgvSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvSessions.Dock = DockStyle.Fill;
        dgvSessions.Font = new Font("Segoe UI", 10F);
        dgvSessions.Location = new Point(0, 80);
        dgvSessions.MultiSelect = false;
        dgvSessions.ReadOnly = true;
        dgvSessions.RowHeadersVisible = false;
        dgvSessions.RowTemplate.Height = 35;
        dgvSessions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        // تحسين خفيف للجدول
        dgvSessions.EnableHeadersVisualStyles = false;
        dgvSessions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        dgvSessions.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

        // ================= Form =================
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Controls.Add(dgvSessions);
        Controls.Add(pnlButtons);
        Name = "CourseSessionListForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Course Session Management";

        pnlButtons.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
        ResumeLayout(false);
    }

    // ✅ شكل بسيط بدون ألوان
    private void StyleButton(Button btn)
    {
        btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btn.TextAlign = ContentAlignment.MiddleCenter;
        btn.UseVisualStyleBackColor = true; // الشكل الافتراضي
    }
}