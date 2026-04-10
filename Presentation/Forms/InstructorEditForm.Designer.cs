namespace Presentation.Forms;

partial class InstructorEditForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblFirstName;
    private Label lblLastName;
    private Label lblPhone;
    private Label lblDepartment;
    private TextBox txtFirstName;
    private TextBox txtLastName;
    private TextBox txtPhone;
    private ComboBox cmbDepartment;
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
        this.lblFirstName = new Label();
        this.lblLastName = new Label();
        this.lblPhone = new Label();
        this.lblDepartment = new Label();
        this.txtFirstName = new TextBox();
        this.txtLastName = new TextBox();
        this.txtPhone = new TextBox();
        this.cmbDepartment = new ComboBox();
        this.btnSave = new Button();
        this.btnCancel = new Button();
        this.errorProvider = new ErrorProvider(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
        this.pnlContent.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlContent
        // 
        this.pnlContent.Controls.Add(this.lblFirstName);
        this.pnlContent.Controls.Add(this.txtFirstName);
        this.pnlContent.Controls.Add(this.lblLastName);
        this.pnlContent.Controls.Add(this.txtLastName);
        this.pnlContent.Controls.Add(this.lblPhone);
        this.pnlContent.Controls.Add(this.txtPhone);
        this.pnlContent.Controls.Add(this.lblDepartment);
        this.pnlContent.Controls.Add(this.cmbDepartment);
        this.pnlContent.Controls.Add(this.btnSave);
        this.pnlContent.Controls.Add(this.btnCancel);
        this.pnlContent.Dock = DockStyle.Fill;
        this.pnlContent.Location = new Point(0, 0);
        this.pnlContent.Name = "pnlContent";
        this.pnlContent.Padding = new Padding(30);
        this.pnlContent.Size = new Size(500, 400);
        this.pnlContent.TabIndex = 0;
        // 
        // lblFirstName
        // 
        this.lblFirstName.AutoSize = true;
        this.lblFirstName.Font = new Font("Segoe UI", 10F);
        this.lblFirstName.Location = new Point(30, 40);
        this.lblFirstName.Name = "lblFirstName";
        this.lblFirstName.Size = new Size(82, 23);
        this.lblFirstName.TabIndex = 0;
        this.lblFirstName.Text = "First Name";
        // 
        // txtFirstName
        // 
        this.txtFirstName.Font = new Font("Segoe UI", 10F);
        this.txtFirstName.Location = new Point(30, 68);
        this.txtFirstName.MaxLength = 100;
        this.txtFirstName.Name = "txtFirstName";
        this.txtFirstName.Size = new Size(420, 30);
        this.txtFirstName.TabIndex = 1;
        // 
        // lblLastName
        // 
        this.lblLastName.AutoSize = true;
        this.lblLastName.Font = new Font("Segoe UI", 10F);
        this.lblLastName.Location = new Point(30, 110);
        this.lblLastName.Name = "lblLastName";
        this.lblLastName.Size = new Size(81, 23);
        this.lblLastName.TabIndex = 2;
        this.lblLastName.Text = "Last Name";
        // 
        // txtLastName
        // 
        this.txtLastName.Font = new Font("Segoe UI", 10F);
        this.txtLastName.Location = new Point(30, 138);
        this.txtLastName.MaxLength = 100;
        this.txtLastName.Name = "txtLastName";
        this.txtLastName.Size = new Size(420, 30);
        this.txtLastName.TabIndex = 3;
        // 
        // lblPhone
        // 
        this.lblPhone.AutoSize = true;
        this.lblPhone.Font = new Font("Segoe UI", 10F);
        this.lblPhone.Location = new Point(30, 180);
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Size = new Size(53, 23);
        this.lblPhone.TabIndex = 4;
        this.lblPhone.Text = "Phone";
        // 
        // txtPhone
        // 
        this.txtPhone.Font = new Font("Segoe UI", 10F);
        this.txtPhone.Location = new Point(30, 208);
        this.txtPhone.MaxLength = 20;
        this.txtPhone.Name = "txtPhone";
        this.txtPhone.Size = new Size(420, 30);
        this.txtPhone.TabIndex = 5;
        // 
        // lblDepartment
        // 
        this.lblDepartment.AutoSize = true;
        this.lblDepartment.Font = new Font("Segoe UI", 10F);
        this.lblDepartment.Location = new Point(30, 250);
        this.lblDepartment.Name = "lblDepartment";
        this.lblDepartment.Size = new Size(92, 23);
        this.lblDepartment.TabIndex = 6;
        this.lblDepartment.Text = "Department";
        // 
        // cmbDepartment
        // 
        this.cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbDepartment.Font = new Font("Segoe UI", 10F);
        this.cmbDepartment.FormattingEnabled = true;
        this.cmbDepartment.Location = new Point(30, 278);
        this.cmbDepartment.Name = "cmbDepartment";
        this.cmbDepartment.Size = new Size(420, 31);
        this.cmbDepartment.TabIndex = 7;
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
        // InstructorEditForm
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
        this.Name = "InstructorEditForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Add Instructor";
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
        this.pnlContent.ResumeLayout(false);
        this.pnlContent.PerformLayout();
        this.ResumeLayout(false);
    }
}
