namespace Presentation.Helpers;

public static class UIHelper
{
    public static void ShowSuccess(string message) =>
        MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void ShowError(string message) =>
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void ShowWarning(string message) =>
        MessageBox.Show(message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void ShowInfo(string message) =>
        MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void ShowValidationErrors(IEnumerable<string> errors) =>
        MessageBox.Show(
            string.Join(Environment.NewLine, errors),
            "Validation Errors",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

    public static bool Confirm(string message, string title = "Confirm") =>
        MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
