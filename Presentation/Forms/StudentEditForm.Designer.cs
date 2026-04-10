namespace Presentation.Forms;

partial class StudentEditForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblFirstName;
    private Label lblLastName;
    private Label lblPhone;
    private TextBox txtFirstName;
    private TextBox txtLastName;
    private TextBox txtPhone;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errorProvider;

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
        this.lblFirstName = new Label();
        this.lblLastName = new Label();
        this.lblPhone = new Label();
        this.txtFirstName = new TextBox();
        this.txtLastName = new TextBox();
        this.txtPhone = new TextBox();
        this.btnSave = new Button();
        this.btnCancel = new Button();
        this.errorProvider = new ErrorProvider(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
        this.SuspendLayout();
        // 
        // lblFirstName
        // 
        this.lblFirstName.AutoSize = true;
        this.lblFirstName.Location = new Point(20, 30);
        this.lblFirstName.Name = "lblFirstName";
        this.lblFirstName.Size = new Size(67, 15);
        this.lblFirstName.TabIndex = 0;
        this.lblFirstName.Text = "First Name:";
        // 
        // txtFirstName
        // 
        this.txtFirstName.Location = new Point(120, 27);
        this.txtFirstName.MaxLength = 100;
        this.txtFirstName.Name = "txtFirstName";
        this.txtFirstName.Size = new Size(230, 23);
        this.txtFirstName.TabIndex = 1;
        // 
        // lblLastName
        // 
        this.lblLastName.AutoSize = true;
        this.lblLastName.Location = new Point(20, 70);
        this.lblLastName.Name = "lblLastName";
        this.lblLastName.Size = new Size(66, 15);
        this.lblLastName.TabIndex = 2;
        this.lblLastName.Text = "Last Name:";
        // 
        // txtLastName
        // 
        this.txtLastName.Location = new Point(120, 67);
        this.txtLastName.MaxLength = 100;
        this.txtLastName.Name = "txtLastName";
        this.txtLastName.Size = new Size(230, 23);
        this.txtLastName.TabIndex = 3;
        // 
        // lblPhone
        // 
        this.lblPhone.AutoSize = true;
        this.lblPhone.Location = new Point(20, 110);
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Size = new Size(44, 15);
        this.lblPhone.TabIndex = 4;
        this.lblPhone.Text = "Phone:";
        // 
        // txtPhone
        // 
        this.txtPhone.Location = new Point(120, 107);
        this.txtPhone.MaxLength = 20;
        this.txtPhone.Name = "txtPhone";
        this.txtPhone.Size = new Size(230, 23);
        this.txtPhone.TabIndex = 5;
        // 
        // btnSave
        // 
        this.btnSave.Location = new Point(120, 180);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new Size(100, 35);
        this.btnSave.TabIndex = 6;
        this.btnSave.Text = "Save";
        this.btnSave.UseVisualStyleBackColor = true;
        // 
        // btnCancel
        // 
        this.btnCancel.DialogResult = DialogResult.Cancel;
        this.btnCancel.Location = new Point(230, 180);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new Size(100, 35);
        this.btnCancel.TabIndex = 7;
        this.btnCancel.Text = "Cancel";
        this.btnCancel.UseVisualStyleBackColor = true;
        // 
        // errorProvider
        // 
        this.errorProvider.ContainerControl = this;
        // 
        // StudentEditForm
        // 
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new Size(384, 261);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.txtPhone);
        this.Controls.Add(this.lblPhone);
        this.Controls.Add(this.txtLastName);
        this.Controls.Add(this.lblLastName);
        this.Controls.Add(this.txtFirstName);
        this.Controls.Add(this.lblFirstName);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "StudentEditForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Add Student";
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
