namespace GluaMdlCompiler.Gui;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        var titleLabel = new Label();
        var qcLabel = new Label();
        qcPathTextBox = new TextBox();
        browseQcButton = new Button();
        var studioMdlLabel = new Label();
        studioMdlTextBox = new TextBox();
        browseStudioMdlButton = new Button();
        var gameLabel = new Label();
        gamePathTextBox = new TextBox();
        browseGameButton = new Button();
        var addonLabel = new Label();
        addonPathTextBox = new TextBox();
        browseAddonButton = new Button();
        installLoaderCheckBox = new CheckBox();
        keepTempCheckBox = new CheckBox();
        compileButton = new Button();
        statusLabel = new Label();
        logTextBox = new TextBox();
        SuspendLayout();
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
        titleLabel.Location = new Point(18, 16);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(265, 30);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "GLua-in-MDL Compiler";
        // 
        // qcLabel
        // 
        qcLabel.AutoSize = true;
        qcLabel.Location = new Point(20, 67);
        qcLabel.Name = "qcLabel";
        qcLabel.Size = new Size(45, 15);
        qcLabel.TabIndex = 1;
        qcLabel.Text = "QC file";
        // 
        // qcPathTextBox
        // 
        qcPathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        qcPathTextBox.Location = new Point(132, 64);
        qcPathTextBox.Name = "qcPathTextBox";
        qcPathTextBox.Size = new Size(558, 23);
        qcPathTextBox.TabIndex = 2;
        // 
        // browseQcButton
        // 
        browseQcButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        browseQcButton.Location = new Point(700, 63);
        browseQcButton.Name = "browseQcButton";
        browseQcButton.Size = new Size(92, 25);
        browseQcButton.TabIndex = 3;
        browseQcButton.Text = "Browse";
        browseQcButton.UseVisualStyleBackColor = true;
        browseQcButton.Click += BrowseQcButton_Click;
        // 
        // studioMdlLabel
        // 
        studioMdlLabel.AutoSize = true;
        studioMdlLabel.Location = new Point(20, 105);
        studioMdlLabel.Name = "studioMdlLabel";
        studioMdlLabel.Size = new Size(58, 15);
        studioMdlLabel.TabIndex = 4;
        studioMdlLabel.Text = "studiomdl";
        // 
        // studioMdlTextBox
        // 
        studioMdlTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        studioMdlTextBox.Location = new Point(132, 102);
        studioMdlTextBox.Name = "studioMdlTextBox";
        studioMdlTextBox.PlaceholderText = "Optional: uses STUDIOMDL_PATH or PATH when empty";
        studioMdlTextBox.Size = new Size(558, 23);
        studioMdlTextBox.TabIndex = 5;
        // 
        // browseStudioMdlButton
        // 
        browseStudioMdlButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        browseStudioMdlButton.Location = new Point(700, 101);
        browseStudioMdlButton.Name = "browseStudioMdlButton";
        browseStudioMdlButton.Size = new Size(92, 25);
        browseStudioMdlButton.TabIndex = 6;
        browseStudioMdlButton.Text = "Browse";
        browseStudioMdlButton.UseVisualStyleBackColor = true;
        browseStudioMdlButton.Click += BrowseStudioMdlButton_Click;
        // 
        // gameLabel
        // 
        gameLabel.AutoSize = true;
        gameLabel.Location = new Point(20, 143);
        gameLabel.Name = "gameLabel";
        gameLabel.Size = new Size(101, 15);
        gameLabel.TabIndex = 7;
        gameLabel.Text = "GMod game path";
        // 
        // gamePathTextBox
        // 
        gamePathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        gamePathTextBox.Location = new Point(132, 140);
        gamePathTextBox.Name = "gamePathTextBox";
        gamePathTextBox.Size = new Size(558, 23);
        gamePathTextBox.TabIndex = 8;
        // 
        // browseGameButton
        // 
        browseGameButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        browseGameButton.Location = new Point(700, 139);
        browseGameButton.Name = "browseGameButton";
        browseGameButton.Size = new Size(92, 25);
        browseGameButton.TabIndex = 9;
        browseGameButton.Text = "Browse";
        browseGameButton.UseVisualStyleBackColor = true;
        browseGameButton.Click += BrowseGameButton_Click;
        // 
        // addonLabel
        // 
        addonLabel.AutoSize = true;
        addonLabel.Location = new Point(20, 181);
        addonLabel.Name = "addonLabel";
        addonLabel.Size = new Size(70, 15);
        addonLabel.TabIndex = 10;
        addonLabel.Text = "Addon path";
        // 
        // addonPathTextBox
        // 
        addonPathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        addonPathTextBox.Location = new Point(132, 178);
        addonPathTextBox.Name = "addonPathTextBox";
        addonPathTextBox.Size = new Size(558, 23);
        addonPathTextBox.TabIndex = 11;
        // 
        // browseAddonButton
        // 
        browseAddonButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        browseAddonButton.Location = new Point(700, 177);
        browseAddonButton.Name = "browseAddonButton";
        browseAddonButton.Size = new Size(92, 25);
        browseAddonButton.TabIndex = 12;
        browseAddonButton.Text = "Browse";
        browseAddonButton.UseVisualStyleBackColor = true;
        browseAddonButton.Click += BrowseAddonButton_Click;
        // 
        // installLoaderCheckBox
        // 
        installLoaderCheckBox.AutoSize = true;
        installLoaderCheckBox.Checked = true;
        installLoaderCheckBox.CheckState = CheckState.Checked;
        installLoaderCheckBox.Location = new Point(132, 216);
        installLoaderCheckBox.Name = "installLoaderCheckBox";
        installLoaderCheckBox.Size = new Size(217, 19);
        installLoaderCheckBox.TabIndex = 13;
        installLoaderCheckBox.Text = "Install runtime loader into addon";
        installLoaderCheckBox.UseVisualStyleBackColor = true;
        // 
        // keepTempCheckBox
        // 
        keepTempCheckBox.AutoSize = true;
        keepTempCheckBox.Location = new Point(366, 216);
        keepTempCheckBox.Name = "keepTempCheckBox";
        keepTempCheckBox.Size = new Size(188, 19);
        keepTempCheckBox.TabIndex = 14;
        keepTempCheckBox.Text = "Keep generated temporary QC";
        keepTempCheckBox.UseVisualStyleBackColor = true;
        // 
        // compileButton
        // 
        compileButton.Location = new Point(132, 251);
        compileButton.Name = "compileButton";
        compileButton.Size = new Size(120, 32);
        compileButton.TabIndex = 15;
        compileButton.Text = "Compile";
        compileButton.UseVisualStyleBackColor = true;
        compileButton.Click += CompileButton_Click;
        // 
        // statusLabel
        // 
        statusLabel.AutoSize = true;
        statusLabel.Location = new Point(269, 259);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(39, 15);
        statusLabel.TabIndex = 16;
        statusLabel.Text = "Ready";
        // 
        // logTextBox
        // 
        logTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        logTextBox.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
        logTextBox.Location = new Point(20, 303);
        logTextBox.Multiline = true;
        logTextBox.Name = "logTextBox";
        logTextBox.ReadOnly = true;
        logTextBox.ScrollBars = ScrollBars.Both;
        logTextBox.Size = new Size(772, 221);
        logTextBox.TabIndex = 17;
        logTextBox.WordWrap = false;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(814, 541);
        Controls.Add(logTextBox);
        Controls.Add(statusLabel);
        Controls.Add(compileButton);
        Controls.Add(keepTempCheckBox);
        Controls.Add(installLoaderCheckBox);
        Controls.Add(browseAddonButton);
        Controls.Add(addonPathTextBox);
        Controls.Add(addonLabel);
        Controls.Add(browseGameButton);
        Controls.Add(gamePathTextBox);
        Controls.Add(gameLabel);
        Controls.Add(browseStudioMdlButton);
        Controls.Add(studioMdlTextBox);
        Controls.Add(studioMdlLabel);
        Controls.Add(browseQcButton);
        Controls.Add(qcPathTextBox);
        Controls.Add(qcLabel);
        Controls.Add(titleLabel);
        MinimumSize = new Size(720, 520);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "GLua-in-MDL Compiler";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox qcPathTextBox;
    private Button browseQcButton;
    private TextBox studioMdlTextBox;
    private Button browseStudioMdlButton;
    private TextBox gamePathTextBox;
    private Button browseGameButton;
    private TextBox addonPathTextBox;
    private Button browseAddonButton;
    private CheckBox installLoaderCheckBox;
    private CheckBox keepTempCheckBox;
    private Button compileButton;
    private Label statusLabel;
    private TextBox logTextBox;
}
