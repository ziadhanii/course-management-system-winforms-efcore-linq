namespace Presentation.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlHeader;
    private Panel pnlContent;
    private Label lblTitle;
    private Label lblSubtitle;
    private FlowLayoutPanel pnlNavigation;
    private Button btnStudents;
    private Button btnCourses;
    private Button btnSessions;
    private Button btnInstructors;
    private Button btnDepartments;
    private Label lblFooter;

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
        lblSubtitle = new Label();
        pnlContent = new Panel();
        pnlNavigation = new FlowLayoutPanel();
        btnStudents = new Button();
        btnCourses = new Button();
        btnSessions = new Button();
        btnInstructors = new Button();
        btnDepartments = new Button();
        lblFooter = new Label();
        pnlHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlNavigation.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(45, 45, 48);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1000, 140);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.Anchor = AnchorStyles.Top;
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(200, 35);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(600, 62);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Course Management System";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Anchor = AnchorStyles.Top;
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 11F);
        lblSubtitle.ForeColor = Color.FromArgb(180, 180, 180);
        lblSubtitle.Location = new Point(335, 100);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(330, 25);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Manage your courses, students, and more";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(250, 250, 250);
        pnlContent.Controls.Add(pnlNavigation);
        pnlContent.Controls.Add(lblFooter);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 140);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1000, 560);
        pnlContent.TabIndex = 1;
        // 
        // pnlNavigation
        // 
        pnlNavigation.Anchor = AnchorStyles.None;
        pnlNavigation.AutoSize = true;
        pnlNavigation.Controls.Add(btnStudents);
        pnlNavigation.Controls.Add(btnCourses);
        pnlNavigation.Controls.Add(btnSessions);
        pnlNavigation.Controls.Add(btnInstructors);
        pnlNavigation.Controls.Add(btnDepartments);
        pnlNavigation.FlowDirection = FlowDirection.LeftToRight;
        pnlNavigation.Location = new Point(60, 180);
        pnlNavigation.Name = "pnlNavigation";
        pnlNavigation.Padding = new Padding(10);
        pnlNavigation.Size = new Size(880, 200);
        pnlNavigation.TabIndex = 0;
        // 
        // btnStudents
        // 
        btnStudents.BackColor = Color.White;
        btnStudents.Cursor = Cursors.Hand;
        btnStudents.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
        btnStudents.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnStudents.FlatStyle = FlatStyle.Flat;
        btnStudents.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnStudents.ForeColor = Color.FromArgb(50, 50, 50);
        btnStudents.Location = new Point(15, 15);
        btnStudents.Margin = new Padding(5);
        btnStudents.Name = "btnStudents";
        btnStudents.Size = new Size(160, 160);
        btnStudents.TabIndex = 0;
        btnStudents.Text = "👨‍🎓\r\n\r\nStudents";
        btnStudents.UseVisualStyleBackColor = false;
        // 
        // btnCourses
        // 
        btnCourses.BackColor = Color.White;
        btnCourses.Cursor = Cursors.Hand;
        btnCourses.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
        btnCourses.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnCourses.FlatStyle = FlatStyle.Flat;
        btnCourses.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnCourses.ForeColor = Color.FromArgb(50, 50, 50);
        btnCourses.Location = new Point(185, 15);
        btnCourses.Margin = new Padding(5);
        btnCourses.Name = "btnCourses";
        btnCourses.Size = new Size(160, 160);
        btnCourses.TabIndex = 1;
        btnCourses.Text = "📚\r\n\r\nCourses";
        btnCourses.UseVisualStyleBackColor = false;
        // 
        // btnSessions
        // 
        btnSessions.BackColor = Color.White;
        btnSessions.Cursor = Cursors.Hand;
        btnSessions.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
        btnSessions.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnSessions.FlatStyle = FlatStyle.Flat;
        btnSessions.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnSessions.ForeColor = Color.FromArgb(50, 50, 50);
        btnSessions.Location = new Point(355, 15);
        btnSessions.Margin = new Padding(5);
        btnSessions.Name = "btnSessions";
        btnSessions.Size = new Size(160, 160);
        btnSessions.TabIndex = 2;
        btnSessions.Text = "📅\r\n\r\nSessions";
        btnSessions.UseVisualStyleBackColor = false;
        // 
        // btnInstructors
        // 
        btnInstructors.BackColor = Color.White;
        btnInstructors.Cursor = Cursors.Hand;
        btnInstructors.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
        btnInstructors.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnInstructors.FlatStyle = FlatStyle.Flat;
        btnInstructors.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnInstructors.ForeColor = Color.FromArgb(50, 50, 50);
        btnInstructors.Location = new Point(525, 15);
        btnInstructors.Margin = new Padding(5);
        btnInstructors.Name = "btnInstructors";
        btnInstructors.Size = new Size(160, 160);
        btnInstructors.TabIndex = 3;
        btnInstructors.Text = "👨‍🏫\r\n\r\nInstructors";
        btnInstructors.UseVisualStyleBackColor = false;
        // 
        // btnDepartments
        // 
        btnDepartments.BackColor = Color.White;
        btnDepartments.Cursor = Cursors.Hand;
        btnDepartments.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
        btnDepartments.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnDepartments.FlatStyle = FlatStyle.Flat;
        btnDepartments.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnDepartments.ForeColor = Color.FromArgb(50, 50, 50);
        btnDepartments.Location = new Point(695, 15);
        btnDepartments.Margin = new Padding(5);
        btnDepartments.Name = "btnDepartments";
        btnDepartments.Size = new Size(160, 160);
        btnDepartments.TabIndex = 4;
        btnDepartments.Text = "🏢\r\n\r\nDepartments";
        btnDepartments.UseVisualStyleBackColor = false;
        // 
        // lblFooter
        // 
        lblFooter.Dock = DockStyle.Bottom;
        lblFooter.Font = new Font("Segoe UI", 9F);
        lblFooter.ForeColor = Color.Gray;
        lblFooter.Location = new Point(0, 520);
        lblFooter.Name = "lblFooter";
        lblFooter.Size = new Size(1000, 40);
        lblFooter.TabIndex = 1;
        lblFooter.Text = "Select a module above to get started";
        lblFooter.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(250, 250, 250);
        ClientSize = new Size(1000, 700);
        Controls.Add(pnlContent);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(900, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Course Management System";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        pnlNavigation.ResumeLayout(false);
        ResumeLayout(false);
    }
}
