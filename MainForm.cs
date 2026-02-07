using System;
using System.Drawing;
using System.Windows.Forms;

namespace HelloTrayApp;

public sealed class MainForm : Form
{
    private readonly TextBox _firstNameTextBox = new() { PlaceholderText = "First name" };
    private readonly TextBox _lastNameTextBox = new() { PlaceholderText = "Last name" };
    private readonly Button _greetButton = new() { Text = "Say hello" };
    private readonly Label _greetingLabel = new() { AutoSize = true, Text = "Enter your name and click 'Say hello'." };

    private readonly NotifyIcon _notifyIcon = new();
    private bool _allowExit;

    public MainForm()
    {
        Text = "Hello Tray App";
        ClientSize = new Size(360, 180);
        MinimumSize = new Size(360, 180);
        StartPosition = FormStartPosition.CenterScreen;

        InitializeLayout();
        InitializeTrayIcon();

        _greetButton.Click += (_, _) => Greet();
        Resize += (_, _) => OnResizeToTray();
        FormClosing += (_, e) => OnFormClosing(e);
    }

    private void InitializeLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            RowCount = 4,
            ColumnCount = 1
        };

        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        _firstNameTextBox.Dock = DockStyle.Top;
        _lastNameTextBox.Dock = DockStyle.Top;
        _greetButton.Dock = DockStyle.Top;

        layout.Controls.Add(_firstNameTextBox, 0, 0);
        layout.Controls.Add(_lastNameTextBox, 0, 1);
        layout.Controls.Add(_greetButton, 0, 2);
        layout.Controls.Add(_greetingLabel, 0, 3);

        Controls.Add(layout);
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

    private void OnResizeToTray()
    {
        if (WindowState != FormWindowState.Minimized)
        {
            return;
        }

        Hide();
        _notifyIcon.ShowBalloonTip(2000, "Hello Tray App", "Application minimized to tray.", ToolTipIcon.Info);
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
