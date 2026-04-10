namespace Presentation.Forms;

partial class CourseEditForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblName;
    private Label lblDuration;
    private Label lblDepartment;
    private Label lblInstructor;
    private TextBox txtName;
    private NumericUpDown numDuration;
    private ComboBox cmbDepartment;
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
        this.lblName = new Label();
        this.lblDuration = new Label();
        this.lblDepartment = new Label();
        this.lblInstructor = new Label();
        this.txtName = new TextBox();
        this.numDuration = new NumericUpDown();
        this.cmbDepartment = new ComboBox();
        this.cmbInstructor = new ComboBox();
        this.btnSave = new Button();
        this.btnCancel = new Button();
        this.errorProvider = new ErrorProvider(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
        this.pnlContent.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlContent
        // 
        this.pnlContent.Controls.Add(this.lblName);
        this.pnlContent.Controls.Add(this.txtName);
        this.pnlContent.Controls.Add(this.lblDuration);
        this.pnlContent.Controls.Add(this.numDuration);
        this.pnlContent.Controls.Add(this.lblDepartment);
        this.pnlContent.Controls.Add(this.cmbDepartment);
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
        // lblName
        // 
        this.lblName.AutoSize = true;
        this.lblName.Font = new Font("Segoe UI", 10F);
        this.lblName.Location = new Point(30, 40);
        this.lblName.Name = "lblName";
        this.lblName.Size = new Size(102, 23);
        this.lblName.TabIndex = 0;
        this.lblName.Text = "Course Name";
        // 
        // txtName
        // 
        this.txtName.Font = new Font("Segoe UI", 10F);
        this.txtName.Location = new Point(30, 68);
        this.txtName.MaxLength = 100;
        this.txtName.Name = "txtName";
        this.txtName.Size = new Size(420, 30);
        this.txtName.TabIndex = 1;
        // 
        // lblDuration
        // 
        this.lblDuration.AutoSize = true;
        this.lblDuration.Font = new Font("Segoe UI", 10F);
        this.lblDuration.Location = new Point(30, 110);
        this.lblDuration.Name = "lblDuration";
        this.lblDuration.Size = new Size(125, 23);
        this.lblDuration.TabIndex = 2;
        this.lblDuration.Text = "Duration (Hours)";
        // 
        // numDuration
        // 
        this.numDuration.Font = new Font("Segoe UI", 10F);
        this.numDuration.Location = new Point(30, 138);
        this.numDuration.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        this.numDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numDuration.Name = "numDuration";
        this.numDuration.Size = new Size(420, 30);
        this.numDuration.TabIndex = 3;
        this.numDuration.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblDepartment
        // 
        this.lblDepartment.AutoSize = true;
        this.lblDepartment.Font = new Font("Segoe UI", 10F);
        this.lblDepartment.Location = new Point(30, 180);
        this.lblDepartment.Name = "lblDepartment";
        this.lblDepartment.Size = new Size(92, 23);
        this.lblDepartment.TabIndex = 4;
        this.lblDepartment.Text = "Department";
        // 
        // cmbDepartment
        // 
        this.cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbDepartment.Font = new Font("Segoe UI", 10F);
        this.cmbDepartment.FormattingEnabled = true;
        this.cmbDepartment.Location = new Point(30, 208);
        this.cmbDepartment.Name = "cmbDepartment";
        this.cmbDepartment.Size = new Size(420, 31);
        this.cmbDepartment.TabIndex = 5;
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
        // CourseEditForm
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
        this.Name = "CourseEditForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Add Course";
        ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
        this.pnlContent.ResumeLayout(false);
        this.pnlContent.PerformLayout();
        this.ResumeLayout(false);
    }
}
