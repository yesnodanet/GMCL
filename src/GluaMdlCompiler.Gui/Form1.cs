using System.Text;

namespace GluaMdlCompiler.Gui;

public partial class Form1 : Form
{
    private readonly UiTextWriter _logWriter;

    public Form1()
    {
        InitializeComponent();
        _logWriter = new UiTextWriter(AppendLog);
    }

    private void BrowseQcButton_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "QC files (*.qc)|*.qc|All files (*.*)|*.*",
            Title = "Select QC file",
        };

        if (File.Exists(qcPathTextBox.Text))
        {
            dialog.FileName = qcPathTextBox.Text;
        }

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            qcPathTextBox.Text = dialog.FileName;
        }
    }

    private void BrowseStudioMdlButton_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "studiomdl executable|studiomdl.exe;studiomdl|Executables (*.exe)|*.exe|All files (*.*)|*.*",
            Title = "Select studiomdl",
        };

        if (File.Exists(studioMdlTextBox.Text))
        {
            dialog.FileName = studioMdlTextBox.Text;
        }

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            studioMdlTextBox.Text = dialog.FileName;
        }
    }

    private void BrowseGameButton_Click(object sender, EventArgs e)
    {
        BrowseFolderInto(gamePathTextBox, "Select Garry's Mod game folder");
    }

    private void BrowseAddonButton_Click(object sender, EventArgs e)
    {
        BrowseFolderInto(addonPathTextBox, "Select addon root folder");
    }

    private static void BrowseFolderInto(TextBox textBox, string description)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = description,
            UseDescriptionForTitle = true,
            SelectedPath = Directory.Exists(textBox.Text) ? textBox.Text : string.Empty,
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            textBox.Text = dialog.SelectedPath;
        }
    }

    private async void CompileButton_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs())
        {
            return;
        }

        SetBusy(true);
        logTextBox.Clear();
        AppendLog("Starting compile...");

        try
        {
            var options = new CompileOptions(
                qcPathTextBox.Text.Trim(),
                gamePathTextBox.Text.Trim(),
                string.IsNullOrWhiteSpace(studioMdlTextBox.Text) ? null : studioMdlTextBox.Text.Trim(),
                installLoaderCheckBox.Checked && !string.IsNullOrWhiteSpace(addonPathTextBox.Text)
                    ? addonPathTextBox.Text.Trim()
                    : null,
                keepTempCheckBox.Checked);

            var command = new CompileCommand(new SystemProcessRunner());
            var exitCode = await command.ExecuteAsync(options, _logWriter, _logWriter, CancellationToken.None);

            AppendLog(exitCode == 0
                ? "Compile finished successfully."
                : $"Compile finished with exit code {exitCode}.");

            statusLabel.Text = exitCode == 0 ? "Ready" : $"Failed: {exitCode}";
        }
        catch (Exception ex)
        {
            AppendLog("Error: " + ex.Message);
            statusLabel.Text = "Failed";
            MessageBox.Show(this, ex.Message, "Compile failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private bool ValidateInputs()
    {
        if (!File.Exists(qcPathTextBox.Text.Trim()))
        {
            MessageBox.Show(this, "Select an existing QC file.", "Missing QC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!string.IsNullOrWhiteSpace(studioMdlTextBox.Text) && !File.Exists(studioMdlTextBox.Text.Trim()))
        {
            MessageBox.Show(this, "The selected studiomdl path does not exist.", "Missing studiomdl", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!Directory.Exists(gamePathTextBox.Text.Trim()))
        {
            MessageBox.Show(this, "Select an existing Garry's Mod game folder.", "Missing game folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (installLoaderCheckBox.Checked && !Directory.Exists(addonPathTextBox.Text.Trim()))
        {
            MessageBox.Show(this, "Select an existing addon folder or disable loader installation.", "Missing addon folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private void SetBusy(bool busy)
    {
        compileButton.Enabled = !busy;
        browseQcButton.Enabled = !busy;
        browseStudioMdlButton.Enabled = !busy;
        browseGameButton.Enabled = !busy;
        browseAddonButton.Enabled = !busy;
        keepTempCheckBox.Enabled = !busy;
        installLoaderCheckBox.Enabled = !busy;
        statusLabel.Text = busy ? "Compiling..." : statusLabel.Text;
        UseWaitCursor = busy;
    }

    private void AppendLog(string? message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(() => AppendLog(message));
            return;
        }

        logTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
    }

    private sealed class UiTextWriter(Action<string?> append) : TextWriter
    {
        public override Encoding Encoding => Encoding.UTF8;

        public override void WriteLine(string? value)
        {
            append(value);
        }

        public override Task WriteLineAsync(string? value)
        {
            append(value);
            return Task.CompletedTask;
        }
    }
}
