namespace Presentation.Helpers;

/// <summary>
/// Helper class for DataGridView configuration and styling
/// </summary>
public static class DataGridViewHelper
{
    /// <summary>
    /// Configure a single column
    /// </summary>
    public static void ConfigureColumn(
        this DataGridView grid,
        string columnName,
        string headerText,
        int displayIndex,
        int fillWeight = 100,
        bool visible = true)
    {
        if (grid.Columns[columnName] is DataGridViewColumn col)
        {
            col.HeaderText = headerText;
            col.DisplayIndex = displayIndex;
            col.FillWeight = fillWeight;
            col.Visible = visible;
        }
    }

    /// <summary>
    /// Configure multiple columns at once using a fluent builder pattern
    /// </summary>
    public static ColumnConfigurator ConfigureColumns(this DataGridView grid)
    {
        return new ColumnConfigurator(grid);
    }

    /// <summary>
    /// Hide multiple columns by name
    /// </summary>
    public static void HideColumns(this DataGridView grid, params string[] columnNames)
    {
        foreach (var name in columnNames)
        {
            if (grid.Columns[name] is DataGridViewColumn col)
                col.Visible = false;
        }
    }

    /// <summary>
    /// Apply a consistent modern style to the DataGridView
    /// </summary>
    public static void ApplyModernStyle(this DataGridView grid)
    {
        grid.BorderStyle = BorderStyle.None;
        grid.BackgroundColor = SystemColors.Window;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowTemplate.Height = 30;

        // Header style
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 51, 76);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
        grid.ColumnHeadersHeight = 40;

        // Row style
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
    }
}

/// <summary>
/// Fluent builder for configuring multiple columns
/// </summary>
public class ColumnConfigurator
{
    private readonly DataGridView _grid;
    private int _currentIndex = 0;

    public ColumnConfigurator(DataGridView grid)
    {
        _grid = grid;
    }

    /// <summary>
    /// Add a column configuration
    /// </summary>
    public ColumnConfigurator Column(string name, string header, int fillWeight = 100)
    {
        if (_grid.Columns[name] is DataGridViewColumn col)
        {
            col.HeaderText = header;
            col.DisplayIndex = _currentIndex++;
            col.FillWeight = fillWeight;
            col.Visible = true;
        }
        return this;
    }

    /// <summary>
    /// Hide a column
    /// </summary>
    public ColumnConfigurator Hide(string name)
    {
        if (_grid.Columns[name] is DataGridViewColumn col)
            col.Visible = false;
        return this;
    }
}
