using System;
using System.Drawing;
using System.Windows.Forms;

namespace HelloTrayApp;

public sealed class MainForm : Form
{
    private readonly Label _titleLabel = new()
    {
        AutoSize = true,
        Text = "Welcome",
        Font = new Font("Segoe UI", 14, FontStyle.Bold)
    };

    private readonly Label _instructionLabel = new()
    {
        AutoSize = true,
        Text = "Please enter your first name and last name:"
    };

    private readonly Label _firstNameLabel = new() { AutoSize = true, Text = "First name" };
    private readonly Label _lastNameLabel = new() { AutoSize = true, Text = "Last name" };

    private readonly TextBox _firstNameTextBox = new() { PlaceholderText = "e.g., Jane" };
    private readonly TextBox _lastNameTextBox = new() { PlaceholderText = "e.g., Doe" };

    private readonly Button _greetButton = new() { Text = "Say hello" };
    private readonly Button _clearButton = new() { Text = "Clear" };
    private readonly Button _minimizeToTrayButton = new() { Text = "Minimize to tray" };

    private readonly Label _greetingLabel = new()
    {
        AutoSize = true,
        Text = "Your greeting will appear here.",
        Font = new Font("Segoe UI", 10, FontStyle.Italic)
    };

    private readonly NotifyIcon _notifyIcon = new();
    private bool _allowExit;

    public MainForm()
    {
        Text = "Hello Tray App";
        ClientSize = new Size(430, 260);
        MinimumSize = new Size(430, 260);
        StartPosition = FormStartPosition.CenterScreen;

        InitializeLayout();
        InitializeTrayIcon();

        AcceptButton = _greetButton;

        _greetButton.Click += (_, _) => Greet();
        _clearButton.Click += (_, _) => ClearInputs();
        _minimizeToTrayButton.Click += (_, _) => MinimizeToTray();

        Resize += (_, _) => OnResizeToTray();
        FormClosing += (_, e) => OnFormClosing(e);
    }

    private void InitializeLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            RowCount = 5,
            ColumnCount = 1
        };

        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var formGrid = new TableLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(0, 8, 0, 8)
        };

        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        formGrid.Controls.Add(_firstNameLabel, 0, 0);
        formGrid.Controls.Add(_firstNameTextBox, 1, 0);
        formGrid.Controls.Add(_lastNameLabel, 0, 1);
        formGrid.Controls.Add(_lastNameTextBox, 1, 1);

        _firstNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lastNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _firstNameTextBox.Width = 250;
        _lastNameTextBox.Width = 250;

        var buttonRow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight
        };

        buttonRow.Controls.Add(_greetButton);
        buttonRow.Controls.Add(_clearButton);
        buttonRow.Controls.Add(_minimizeToTrayButton);

        root.Controls.Add(_titleLabel, 0, 0);
        root.Controls.Add(_instructionLabel, 0, 1);
        root.Controls.Add(formGrid, 0, 2);
        root.Controls.Add(buttonRow, 0, 3);
        root.Controls.Add(_greetingLabel, 0, 4);

        Controls.Add(root);
    }

    private void InitializeTrayIcon()
    {
        var trayMenu = new ContextMenuStrip();
        trayMenu.Items.Add("Open", null, (_, _) => RestoreFromTray());
        trayMenu.Items.Add("Exit", null, (_, _) => ExitApplication());

        _notifyIcon.Icon = SystemIcons.Application;
        _notifyIcon.Text = "Hello Tray App";
        _notifyIcon.ContextMenuStrip = trayMenu;
        _notifyIcon.Visible = true;
        _notifyIcon.DoubleClick += (_, _) => RestoreFromTray();
    }

    private void Greet()
    {
        var firstName = _firstNameTextBox.Text.Trim();
        var lastName = _lastNameTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            _greetingLabel.Text = "Please provide both first and last name.";
            return;
        }

        _greetingLabel.Text = $"Hello, {firstName} {lastName}!";
        _notifyIcon.ShowBalloonTip(2500, "Greeting", _greetingLabel.Text, ToolTipIcon.Info);
    }

    private void ClearInputs()
    {
        _firstNameTextBox.Clear();
        _lastNameTextBox.Clear();
        _greetingLabel.Text = "Your greeting will appear here.";
        _firstNameTextBox.Focus();
    }

    private void MinimizeToTray()
    {
        WindowState = FormWindowState.Minimized;
        Hide();
        _notifyIcon.ShowBalloonTip(2000, "Hello Tray App", "Application minimized to tray.", ToolTipIcon.Info);
    }

    private void OnResizeToTray()
    {
        if (WindowState == FormWindowState.Minimized)
        {
            Hide();
        }
    }

    private void OnFormClosing(FormClosingEventArgs e)
    {
        if (_allowExit)
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            return;
        }

        e.Cancel = true;
        Hide();
        _notifyIcon.ShowBalloonTip(2000, "Hello Tray App", "Still running in notification tray.", ToolTipIcon.Info);
    }

    private void RestoreFromTray()
    {
        Show();
        WindowState = FormWindowState.Normal;
        BringToFront();
        Activate();
    }

    private void ExitApplication()
    {
        _allowExit = true;
        Close();
    }
}
