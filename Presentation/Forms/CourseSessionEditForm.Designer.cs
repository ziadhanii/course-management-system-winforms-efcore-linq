namespace Presentation.Forms;

partial class CourseSessionEditForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Label lblDate;
    private Label lblCourse;
    private Label lblInstructor;
    private TextBox txtTitle;
    private DateTimePicker dtpDate;
    private ComboBox cmbCourse;
    private ComboBox cmbInstructor;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errorProvider;
    private Panel pnlContent;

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
        this.components = new System.ComponentModel.Container();
        this.pnlContent = new Panel();
        this.lblTitle = new Label();
        this.lblDate = new Label();
        this.lblCourse = new Label();
        this.lblInstructor = new Label();
        this.txtTitle = new TextBox();
        this.dtpDate = new DateTimePicker();
        this.cmbCourse = new ComboBox();
        this.cmbInstructor = new ComboBox();
        this.btnSave = new Button();
        this.btnCancel = new Button();
        this.errorProvider = new ErrorProvider(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
        this.pnlContent.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlContent
        // 
        this.pnlContent.Controls.Add(this.lblTitle);
        this.pnlContent.Controls.Add(this.txtTitle);
        this.pnlContent.Controls.Add(this.lblDate);
        this.pnlContent.Controls.Add(this.dtpDate);
        this.pnlContent.Controls.Add(this.lblCourse);
        this.pnlContent.Controls.Add(this.cmbCourse);
        this.pnlContent.Controls.Add(this.lblInstructor);
        this.pnlContent.Controls.Add(this.cmbInstructor);
        this.pnlContent.Controls.Add(this.btnSave);
        this.pnlContent.Controls.Add(this.btnCancel);
        this.pnlContent.Dock = DockStyle.Fill;
        this.pnlContent.Location = new Point(0, 0);
        this.pnlContent.Name = "pnlContent";
        this.pnlContent.Padding = new Padding(30);
        this.pnlContent.Size = new Size(500, 400);
        this.pnlContent.TabIndex = 0;
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new Font("Segoe UI", 10F);
        this.lblTitle.Location = new Point(30, 40);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(99, 23);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Session Title";
        // 
        // txtTitle
        // 
        this.txtTitle.Font = new Font("Segoe UI", 10F);
        this.txtTitle.Location = new Point(30, 68);
        this.txtTitle.MaxLength = 200;
        this.txtTitle.Name = "txtTitle";
        this.txtTitle.Size = new Size(420, 30);
        this.txtTitle.TabIndex = 1;
        // 
        // lblDate
        // 
        this.lblDate.AutoSize = true;
        this.lblDate.Font = new Font("Segoe UI", 10F);
        this.lblDate.Location = new Point(30, 110);
        this.lblDate.Name = "lblDate";
        this.lblDate.Size = new Size(43, 23);
        this.lblDate.TabIndex = 2;
        this.lblDate.Text = "Date";
        // 
        // dtpDate
        // 
        this.dtpDate.Font = new Font("Segoe UI", 10F);
        this.dtpDate.Format = DateTimePickerFormat.Short;
        this.dtpDate.Location = new Point(30, 138);
        this.dtpDate.Name = "dtpDate";
        this.dtpDate.Size = new Size(420, 30);
        this.dtpDate.TabIndex = 3;
        // 
        // lblCourse
        // 
        this.lblCourse.AutoSize = true;
        this.lblCourse.Font = new Font("Segoe UI", 10F);
        this.lblCourse.Location = new Point(30, 180);
        this.lblCourse.Name = "lblCourse";
        this.lblCourse.Size = new Size(57, 23);
        this.lblCourse.TabIndex = 4;
        this.lblCourse.Text = "Course";
        // 
        // cmbCourse
        // 
        this.cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbCourse.Font = new Font("Segoe UI", 10F);
        this.cmbCourse.FormattingEnabled = true;
        this.cmbCourse.Location = new Point(30, 208);
        this.cmbCourse.Name = "cmbCourse";
        this.cmbCourse.Size = new Size(420, 31);
        this.cmbCourse.TabIndex = 5;
        // 
        // lblInstructor
        // 
        this.lblInstructor.AutoSize = true;
        this.lblInstructor.Font = new Font("Segoe UI", 10F);
        this.lblInstructor.Location = new Point(30, 250);
        this.lblInstructor.Name = "lblInstructor";
        this.lblInstructor.Size = new Size(77, 23);
        this.lblInstructor.TabIndex = 6;
        this.lblInstructor.Text = "Instructor";
        // 
        // cmbInstructor
        // 
        this.cmbInstructor.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbInstructor.Font = new Font("Segoe UI", 10F);
        this.cmbInstructor.FormattingEnabled = true;
        this.cmbInstructor.Location = new Point(30, 278);
        this.cmbInstructor.Name = "cmbInstructor";
        this.cmbInstructor.Size = new Size(420, 31);
        this.cmbInstructor.TabIndex = 7;
        // 
        // btnSave
        // 
        this.btnSave.Font = new Font("Segoe UI", 10F);
        this.btnSave.Location = new Point(230, 340);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new Size(105, 38);
        this.btnSave.TabIndex = 8;
        this.btnSave.Text = "Save";
        this.btnSave.UseVisualStyleBackColor = true;
        // 
        // btnCancel
        // 
        this.btnCancel.DialogResult = DialogResult.Cancel;
        this.btnCancel.Font = new Font("Segoe UI", 10F);
        this.btnCancel.Location = new Point(345, 340);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new Size(105, 38);
        this.btnCancel.TabIndex = 9;
        this.btnCancel.Text = "Cancel";
        this.btnCancel.UseVisualStyleBackColor = true;
        // 
        // errorProvider
        // 
        this.errorProvider.ContainerControl = this;
        // 
        // CourseSessionEditForm
        // 
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new SizeF(8F, 20F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new Size(500, 400);
        this.Controls.Add(this.pnlContent);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "CourseSessionEditForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Add Session";
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
        this.pnlContent.ResumeLayout(false);
        this.pnlContent.PerformLayout();
        this.ResumeLayout(false);
    }
}
