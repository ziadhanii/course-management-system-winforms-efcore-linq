namespace Presentation.Forms;

partial class InstructorListForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlButtons;
    private Button btnRefresh;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private DataGridView dgvInstructors;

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
        components = new System.ComponentModel.Container();
        pnlButtons = new Panel();
        btnRefresh = new Button();
        btnDelete = new Button();
        btnEdit = new Button();
        btnAdd = new Button();
        dgvInstructors = new DataGridView();
        pnlButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvInstructors).BeginInit();
        SuspendLayout();
        // 
        // pnlButtons
        // 
        pnlButtons.Controls.Add(btnRefresh);
        pnlButtons.Controls.Add(btnDelete);
        pnlButtons.Controls.Add(btnEdit);
        pnlButtons.Controls.Add(btnAdd);
        pnlButtons.Dock = DockStyle.Top;
        pnlButtons.Location = new Point(0, 0);
        pnlButtons.Name = "pnlButtons";
        pnlButtons.Padding = new Padding(20, 15, 20, 15);
        pnlButtons.Size = new Size(1000, 70);
        pnlButtons.TabIndex = 0;
        // 
        // btnAdd
        // 
        btnAdd.Font = new Font("Segoe UI", 10F);
        btnAdd.Location = new Point(20, 15);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(120, 40);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "Add New";
        btnAdd.UseVisualStyleBackColor = true;
        // 
        // btnEdit
        // 
        btnEdit.Font = new Font("Segoe UI", 10F);
        btnEdit.Location = new Point(150, 15);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(120, 40);
        btnEdit.TabIndex = 1;
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = true;
        // 
        // btnDelete
        // 
        btnDelete.Font = new Font("Segoe UI", 10F);
        btnDelete.Location = new Point(280, 15);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(120, 40);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        // 
        // btnRefresh
        // 
        btnRefresh.Font = new Font("Segoe UI", 10F);
        btnRefresh.Location = new Point(410, 15);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(120, 40);
        btnRefresh.TabIndex = 3;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        // 
        // dgvInstructors
        // 
        dgvInstructors.AllowUserToAddRows = false;
        dgvInstructors.AllowUserToDeleteRows = false;
        dgvInstructors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvInstructors.BackgroundColor = SystemColors.Window;
        dgvInstructors.BorderStyle = BorderStyle.None;
        dgvInstructors.ColumnHeadersHeight = 35;
        dgvInstructors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvInstructors.Dock = DockStyle.Fill;
        dgvInstructors.Font = new Font("Segoe UI", 10F);
        dgvInstructors.Location = new Point(0, 70);
        dgvInstructors.MultiSelect = false;
        dgvInstructors.Name = "dgvInstructors";
        dgvInstructors.ReadOnly = true;
        dgvInstructors.RowHeadersVisible = false;
        dgvInstructors.RowTemplate.Height = 35;
        dgvInstructors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvInstructors.Size = new Size(1000, 630);
        dgvInstructors.TabIndex = 1;
        // 
        // InstructorListForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 700);
        Controls.Add(dgvInstructors);
        Controls.Add(pnlButtons);
        Name = "InstructorListForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Instructor Management";
        pnlButtons.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvInstructors).EndInit();
        ResumeLayout(false);
    }
}
