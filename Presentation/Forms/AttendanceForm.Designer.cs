namespace Presentation.Forms;

partial class AttendanceForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlTop;
    private Panel pnlAddStudent;
    private Panel pnlGrade;
    private Label lblSessionInfo;
    private Label lblStudent;
    private Label lblGrade;
    private Label lblNotes;
    private ComboBox cmbStudent;
    private TextBox txtGrade;
    private TextBox txtNotes;
    private Button btnAddStudent;
    private Button btnRemove;
    private Button btnSaveGrade;
    private DataGridView dgvAttendance;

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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        pnlTop = new Panel();
        lblSessionInfo = new Label();
        pnlAddStudent = new Panel();
        lblStudent = new Label();
        cmbStudent = new ComboBox();
        btnAddStudent = new Button();
        btnRemove = new Button();
        pnlGrade = new Panel();
        lblGrade = new Label();
        txtGrade = new TextBox();
        lblNotes = new Label();
        txtNotes = new TextBox();
        btnSaveGrade = new Button();
        dgvAttendance = new DataGridView();
        pnlTop.SuspendLayout();
        pnlAddStudent.SuspendLayout();
        pnlGrade.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
        SuspendLayout();
        // 
        // pnlTop
        // 
        pnlTop.BackColor = SystemColors.ControlLight;
        pnlTop.Controls.Add(lblSessionInfo);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(20, 15, 20, 15);
        pnlTop.Size = new Size(1000, 60);
        pnlTop.TabIndex = 3;
        // 
        // lblSessionInfo
        // 
        lblSessionInfo.AutoSize = true;
        lblSessionInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblSessionInfo.Location = new Point(20, 15);
        lblSessionInfo.Name = "lblSessionInfo";
        lblSessionInfo.Size = new Size(201, 28);
        lblSessionInfo.TabIndex = 0;
        lblSessionInfo.Text = "Session Information";
        // 
        // pnlAddStudent
        // 
        pnlAddStudent.Controls.Add(lblStudent);
        pnlAddStudent.Controls.Add(cmbStudent);
        pnlAddStudent.Controls.Add(btnAddStudent);
        pnlAddStudent.Controls.Add(btnRemove);
        pnlAddStudent.Dock = DockStyle.Top;
        pnlAddStudent.Location = new Point(0, 60);
        pnlAddStudent.Name = "pnlAddStudent";
        pnlAddStudent.Padding = new Padding(20, 15, 20, 15);
        pnlAddStudent.Size = new Size(1000, 70);
        pnlAddStudent.TabIndex = 2;
        // 
        // lblStudent
        // 
        lblStudent.AutoSize = true;
        lblStudent.Font = new Font("Segoe UI", 10F);
        lblStudent.Location = new Point(20, 20);
        lblStudent.Name = "lblStudent";
        lblStudent.Size = new Size(109, 23);
        lblStudent.TabIndex = 0;
        lblStudent.Text = "Add Student:";
        // 
        // cmbStudent
        // 
        cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStudent.Font = new Font("Segoe UI", 10F);
        cmbStudent.Location = new Point(130, 17);
        cmbStudent.Name = "cmbStudent";
        cmbStudent.Size = new Size(280, 31);
        cmbStudent.TabIndex = 1;
        // 
        // btnAddStudent
        // 
        btnAddStudent.Font = new Font("Segoe UI", 10F);
        btnAddStudent.Location = new Point(420, 17);
        btnAddStudent.Name = "btnAddStudent";
        btnAddStudent.Size = new Size(90, 34);
        btnAddStudent.TabIndex = 2;
        btnAddStudent.Text = "Add";

        // 
        // btnRemove
        // 
        btnRemove.Font = new Font("Segoe UI", 10F);
        btnRemove.Location = new Point(520, 17);
        btnRemove.Name = "btnRemove";
        btnRemove.Size = new Size(110, 34);
        btnRemove.TabIndex = 3;
        btnRemove.Text = "Remove";
        // 
        // pnlGrade
        // 
        pnlGrade.Controls.Add(lblGrade);
        pnlGrade.Controls.Add(txtGrade);
        pnlGrade.Controls.Add(lblNotes);
        pnlGrade.Controls.Add(txtNotes);
        pnlGrade.Controls.Add(btnSaveGrade);
        pnlGrade.Dock = DockStyle.Bottom;
        pnlGrade.Location = new Point(0, 630);
        pnlGrade.Name = "pnlGrade";
        pnlGrade.Padding = new Padding(20, 15, 20, 15);
        pnlGrade.Size = new Size(1000, 70);
        pnlGrade.TabIndex = 1;
        // 
        // lblGrade
        // 
        lblGrade.AutoSize = true;
        lblGrade.Font = new Font("Segoe UI", 10F);
        lblGrade.Location = new Point(20, 20);
        lblGrade.Name = "lblGrade";
        lblGrade.Size = new Size(60, 23);
        lblGrade.TabIndex = 0;
        lblGrade.Text = "Grade:";
        // 
        // txtGrade
        // 
        txtGrade.Font = new Font("Segoe UI", 10F);
        txtGrade.Location = new Point(80, 17);
        txtGrade.Name = "txtGrade";
        txtGrade.Size = new Size(80, 30);
        txtGrade.TabIndex = 1;
        // 
        // lblNotes
        // 
        lblNotes.AutoSize = true;
        lblNotes.Font = new Font("Segoe UI", 10F);
        lblNotes.Location = new Point(180, 20);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(59, 23);
        lblNotes.TabIndex = 2;
        lblNotes.Text = "Notes:";
        // 
        // txtNotes
        // 
        txtNotes.Font = new Font("Segoe UI", 10F);
        txtNotes.Location = new Point(240, 17);
        txtNotes.Name = "txtNotes";
        txtNotes.Size = new Size(420, 30);
        txtNotes.TabIndex = 3;
        // 
        // btnSaveGrade
        // 
        btnSaveGrade.Font = new Font("Segoe UI", 10F);
        btnSaveGrade.Location = new Point(680, 17);
        btnSaveGrade.Name = "btnSaveGrade";
        btnSaveGrade.Size = new Size(100, 34);
        btnSaveGrade.TabIndex = 4;
        btnSaveGrade.Text = "Save";
        // 
        // dgvAttendance
        // 
        dgvAttendance.AllowUserToAddRows = false;
        dgvAttendance.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 245, 245);
        dgvAttendance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAttendance.BackgroundColor = SystemColors.Window;
        dgvAttendance.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = SystemColors.Control;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvAttendance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvAttendance.ColumnHeadersHeight = 29;
        dgvAttendance.Dock = DockStyle.Fill;
        dgvAttendance.EnableHeadersVisualStyles = false;
        dgvAttendance.Font = new Font("Segoe UI", 10F);
        dgvAttendance.Location = new Point(0, 130);
        dgvAttendance.MultiSelect = false;
        dgvAttendance.Name = "dgvAttendance";
        dgvAttendance.ReadOnly = true;
        dgvAttendance.RowHeadersVisible = false;
        dgvAttendance.RowHeadersWidth = 51;
        dgvAttendance.RowTemplate.Height = 35;
        dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAttendance.Size = new Size(1000, 500);
        dgvAttendance.TabIndex = 0;
        // 
        // AttendanceForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 700);
        Controls.Add(dgvAttendance);
        Controls.Add(pnlGrade);
        Controls.Add(pnlAddStudent);
        Controls.Add(pnlTop);
        MinimumSize = new Size(900, 600);
        Name = "AttendanceForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Attendance";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlAddStudent.ResumeLayout(false);
        pnlAddStudent.PerformLayout();
        pnlGrade.ResumeLayout(false);
        pnlGrade.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAttendance).EndInit();
        ResumeLayout(false);
    }
}