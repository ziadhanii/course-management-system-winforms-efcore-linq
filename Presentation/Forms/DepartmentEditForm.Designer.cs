namespace Presentation.Forms;

partial class DepartmentEditForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblName;
    private Label lblLocation;
    private Label lblManager;
    private TextBox txtName;
    private TextBox txtLocation;
    private ComboBox cmbManager;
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
        this.lblLocation = new Label();
        this.lblManager = new Label();
        this.txtName = new TextBox();
        this.txtLocation = new TextBox();
        this.cmbManager = new ComboBox();
        this.btnSave = new Button();
        this.btnCancel = new Button();
        this.errorProvider = new ErrorProvider(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
        this.pnlContent.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlContent
        // 
        this.pnlContent.Controls.Add(this.lblName);
        this.pnlContent.Controls.Add(this.txtName);
        this.pnlContent.Controls.Add(this.lblLocation);
        this.pnlContent.Controls.Add(this.txtLocation);
        this.pnlContent.Controls.Add(this.lblManager);
        this.pnlContent.Controls.Add(this.cmbManager);
        this.pnlContent.Controls.Add(this.btnSave);
        this.pnlContent.Controls.Add(this.btnCancel);
        this.pnlContent.Dock = DockStyle.Fill;
        this.pnlContent.Location = new Point(0, 0);
        this.pnlContent.Name = "pnlContent";
        this.pnlContent.Padding = new Padding(30);
        this.pnlContent.Size = new Size(500, 320);
        this.pnlContent.TabIndex = 0;
        // 
        // lblName
        // 
        this.lblName.AutoSize = true;
        this.lblName.Font = new Font("Segoe UI", 10F);
        this.lblName.Location = new Point(30, 40);
        this.lblName.Name = "lblName";
        this.lblName.Size = new Size(120, 23);
        this.lblName.TabIndex = 0;
        this.lblName.Text = "Department Name";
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
        // lblLocation
        // 
        this.lblLocation.AutoSize = true;
        this.lblLocation.Font = new Font("Segoe UI", 10F);
        this.lblLocation.Location = new Point(30, 110);
        this.lblLocation.Name = "lblLocation";
        this.lblLocation.Size = new Size(68, 23);
        this.lblLocation.TabIndex = 2;
        this.lblLocation.Text = "Location";
        // 
        // txtLocation
        // 
        this.txtLocation.Font = new Font("Segoe UI", 10F);
        this.txtLocation.Location = new Point(30, 138);
        this.txtLocation.MaxLength = 100;
        this.txtLocation.Name = "txtLocation";
        this.txtLocation.Size = new Size(420, 30);
        this.txtLocation.TabIndex = 3;
        // 
        // lblManager
        // 
        this.lblManager.AutoSize = true;
        this.lblManager.Font = new Font("Segoe UI", 10F);
        this.lblManager.Location = new Point(30, 180);
        this.lblManager.Name = "lblManager";
        this.lblManager.Size = new Size(68, 23);
        this.lblManager.TabIndex = 4;
        this.lblManager.Text = "Manager";
        // 
        // cmbManager
        // 
        this.cmbManager.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbManager.Font = new Font("Segoe UI", 10F);
        this.cmbManager.FormattingEnabled = true;
        this.cmbManager.Location = new Point(30, 208);
        this.cmbManager.Name = "cmbManager";
        this.cmbManager.Size = new Size(420, 31);
        this.cmbManager.TabIndex = 5;
        // 
        // btnSave
        // 
        this.btnSave.Font = new Font("Segoe UI", 10F);
        this.btnSave.Location = new Point(230, 260);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new Size(105, 38);
        this.btnSave.TabIndex = 6;
        this.btnSave.Text = "Save";
        this.btnSave.UseVisualStyleBackColor = true;
        // 
        // btnCancel
        // 
        this.btnCancel.DialogResult = DialogResult.Cancel;
        this.btnCancel.Font = new Font("Segoe UI", 10F);
        this.btnCancel.Location = new Point(345, 260);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new Size(105, 38);
        this.btnCancel.TabIndex = 7;
        this.btnCancel.Text = "Cancel";
        this.btnCancel.UseVisualStyleBackColor = true;
        // 
        // errorProvider
        // 
        this.errorProvider.ContainerControl = this;
        // 
        // DepartmentEditForm
        // 
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new SizeF(8F, 20F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new Size(500, 320);
        this.Controls.Add(this.pnlContent);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "DepartmentEditForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Add Department";
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
        this.pnlContent.ResumeLayout(false);
        this.pnlContent.PerformLayout();
        this.ResumeLayout(false);
    }
}
