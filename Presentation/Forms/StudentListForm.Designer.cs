namespace Presentation.Forms;

partial class StudentListForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlToolbar;
    private TextBox txtSearch;
    private Button btnSearch;
    private Button btnRefresh;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnViewDetails;
    private DataGridView dgvStudents;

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
        pnlToolbar = new Panel();
        txtSearch = new TextBox();
        btnSearch = new Button();
        btnRefresh = new Button();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnViewDetails = new Button();
        dgvStudents = new DataGridView();
        pnlToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
        SuspendLayout();
        // 
        // pnlToolbar
        // 
        pnlToolbar.Controls.Add(btnViewDetails);
        pnlToolbar.Controls.Add(btnRefresh);
        pnlToolbar.Controls.Add(btnDelete);
        pnlToolbar.Controls.Add(btnEdit);
        pnlToolbar.Controls.Add(btnAdd);
        pnlToolbar.Controls.Add(btnSearch);
        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 0);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Padding = new Padding(20, 15, 20, 15);
        pnlToolbar.Size = new Size(1000, 70);
        pnlToolbar.TabIndex = 0;
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(20, 18);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search by name or phone...";
        txtSearch.Size = new Size(250, 30);
        txtSearch.TabIndex = 0;
        // 
        // btnSearch
        // 
        btnSearch.Font = new Font("Segoe UI", 10F);
        btnSearch.Location = new Point(280, 15);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(100, 40);
        btnSearch.TabIndex = 1;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        // 
        // btnAdd
        // 
        btnAdd.Font = new Font("Segoe UI", 10F);
        btnAdd.Location = new Point(420, 15);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(120, 40);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "Add New";
        btnAdd.UseVisualStyleBackColor = true;
        // 
        // btnEdit
        // 
        btnEdit.Font = new Font("Segoe UI", 10F);
        btnEdit.Location = new Point(550, 15);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(100, 40);
        btnEdit.TabIndex = 3;
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = true;
        // 
        // btnDelete
        // 
        btnDelete.Font = new Font("Segoe UI", 10F);
        btnDelete.Location = new Point(660, 15);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(100, 40);
        btnDelete.TabIndex = 4;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        // 
        // btnRefresh
        // 
        btnRefresh.Font = new Font("Segoe UI", 10F);
        btnRefresh.Location = new Point(770, 15);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(100, 40);
        btnRefresh.TabIndex = 5;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        // 
        // btnViewDetails
        // 
        btnViewDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnViewDetails.Font = new Font("Segoe UI", 10F);
        btnViewDetails.Location = new Point(880, 15);
        btnViewDetails.Name = "btnViewDetails";
        btnViewDetails.Size = new Size(100, 40);
        btnViewDetails.TabIndex = 6;
        btnViewDetails.Text = "Details";
        btnViewDetails.UseVisualStyleBackColor = true;
        // 
        // dgvStudents
        // 
        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.AllowUserToDeleteRows = false;
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStudents.BackgroundColor = SystemColors.Window;
        dgvStudents.BorderStyle = BorderStyle.None;
        dgvStudents.ColumnHeadersHeight = 35;
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvStudents.Dock = DockStyle.Fill;
        dgvStudents.Font = new Font("Segoe UI", 10F);
        dgvStudents.Location = new Point(0, 70);
        dgvStudents.MultiSelect = false;
        dgvStudents.Name = "dgvStudents";
        dgvStudents.ReadOnly = true;
        dgvStudents.RowHeadersVisible = false;
        dgvStudents.RowTemplate.Height = 35;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.Size = new Size(1000, 630);
        dgvStudents.TabIndex = 1;
        // 
        // StudentListForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 700);
        Controls.Add(dgvStudents);
        Controls.Add(pnlToolbar);
        Name = "StudentListForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Student Management";
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
        ResumeLayout(false);
    }
}
