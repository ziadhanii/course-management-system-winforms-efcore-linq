namespace Presentation.Forms;

partial class StudentDetailsForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlHeader;
    private Panel pnlStudentInfo;
    private Panel pnlCourses;
    private Label lblTitle;
    private Label lblFullName;
    private Label lblPhone;
    private Label lblCoursesTitle;
    private DataGridView dgvCourses;
    private Button btnClose;
    private Button btnEdit;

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
        pnlHeader = new Panel();
        lblTitle = new Label();
        btnClose = new Button();
        btnEdit = new Button();
        pnlStudentInfo = new Panel();
        lblFullName = new Label();
        lblPhone = new Label();
        pnlCourses = new Panel();
        dgvCourses = new DataGridView();
        lblCoursesTitle = new Label();
        pnlHeader.SuspendLayout();
        pnlStudentInfo.SuspendLayout();
        pnlCourses.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(51, 51, 76);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(btnClose);
        pnlHeader.Controls.Add(btnEdit);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(850, 60);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(15, 15);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(187, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Student Details";
        // 
        // btnClose
        // 
        btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(740, 15);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(90, 30);
        btnClose.TabIndex = 2;
        btnClose.Text = "Close";
        btnClose.UseVisualStyleBackColor = true;
        // 
        // btnEdit
        // 
        btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(640, 15);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(90, 30);
        btnEdit.TabIndex = 1;
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = true;
        // 
        // pnlStudentInfo
        // 
        pnlStudentInfo.Controls.Add(lblFullName);
        pnlStudentInfo.Controls.Add(lblPhone);
        pnlStudentInfo.Dock = DockStyle.Top;
        pnlStudentInfo.Location = new Point(0, 60);
        pnlStudentInfo.Name = "pnlStudentInfo";
        pnlStudentInfo.Padding = new Padding(20);
        pnlStudentInfo.Size = new Size(850, 100);
        pnlStudentInfo.TabIndex = 1;
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = true;
        lblFullName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblFullName.Location = new Point(20, 20);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(129, 32);
        lblFullName.TabIndex = 0;
        lblFullName.Text = "Full Name";
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Font = new Font("Segoe UI", 11F);
        lblPhone.ForeColor = Color.Gray;
        lblPhone.Location = new Point(20, 58);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(66, 25);
        lblPhone.TabIndex = 1;
        lblPhone.Text = "Phone";
        // 
        // pnlCourses
        // 
        pnlCourses.Controls.Add(dgvCourses);
        pnlCourses.Controls.Add(lblCoursesTitle);
        pnlCourses.Dock = DockStyle.Fill;
        pnlCourses.Location = new Point(0, 160);
        pnlCourses.Name = "pnlCourses";
        pnlCourses.Padding = new Padding(20, 10, 20, 20);
        pnlCourses.Size = new Size(850, 440);
        pnlCourses.TabIndex = 2;
        // 
        // dgvCourses
        // 
        dgvCourses.AllowUserToAddRows = false;
        dgvCourses.AllowUserToDeleteRows = false;
        dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCourses.BackgroundColor = SystemColors.Window;
        dgvCourses.BorderStyle = BorderStyle.Fixed3D;
        dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCourses.Dock = DockStyle.Fill;
        dgvCourses.Location = new Point(20, 53);
        dgvCourses.MultiSelect = false;
        dgvCourses.Name = "dgvCourses";
        dgvCourses.ReadOnly = true;
        dgvCourses.RowHeadersVisible = false;
        dgvCourses.RowHeadersWidth = 51;
        dgvCourses.RowTemplate.Height = 30;
        dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCourses.Size = new Size(810, 367);
        dgvCourses.TabIndex = 1;
        // 
        // lblCoursesTitle
        // 
        lblCoursesTitle.AutoSize = true;
        lblCoursesTitle.Dock = DockStyle.Top;
        lblCoursesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblCoursesTitle.Location = new Point(20, 10);
        lblCoursesTitle.Name = "lblCoursesTitle";
        lblCoursesTitle.Padding = new Padding(0, 5, 0, 10);
        lblCoursesTitle.Size = new Size(169, 43);
        lblCoursesTitle.TabIndex = 0;
        lblCoursesTitle.Text = "Enrolled Courses";
        // 
        // StudentDetailsForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(850, 600);
        Controls.Add(pnlCourses);
        Controls.Add(pnlStudentInfo);
        Controls.Add(pnlHeader);
        MinimizeBox = false;
        MinimumSize = new Size(700, 500);
        Name = "StudentDetailsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Student Details";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlStudentInfo.ResumeLayout(false);
        pnlStudentInfo.PerformLayout();
        pnlCourses.ResumeLayout(false);
        pnlCourses.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
        ResumeLayout(false);
    }
}
