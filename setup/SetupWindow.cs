using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace FPenSetup;

public class SetupWindow : Window
{
	private readonly bool _isUninstall;

	private System.Windows.Controls.TextBox _pathBox;

	private System.Windows.Controls.CheckBox _startupCheck;

	private System.Windows.Controls.CheckBox _desktopCheck;

	private System.Windows.Controls.CheckBox _startMenuCheck;

	private System.Windows.Controls.CheckBox _launchCheck;

	private TextBlock _statusText;

	private System.Windows.Controls.Button _primaryBtn;

	private System.Windows.Controls.Button _cancelBtn;

	private bool _completed;

	public SetupWindow(bool isUninstall, string customDir)
	{
		_isUninstall = isUninstall;
		base.WindowStyle = WindowStyle.None;
		base.AllowsTransparency = true;
		base.Background = Brushes.Transparent;
		base.Width = 460.0;
		base.SizeToContent = SizeToContent.Height;
		base.WindowStartupLocation = WindowStartupLocation.CenterScreen;
		base.Title = (isUninstall ? "Uninstall FPen" : "FPen Setup");
		base.Icon = FPenShared.Ui.Logo;
		base.KeyDown += delegate(object s, System.Windows.Input.KeyEventArgs e)
		{
			if (e.Key == Key.Escape)
			{
				Close();
			}
		};
		BuildUI(customDir);
	}

	private void BuildUI(string customDir)
	{
		Border border = new Border();
		border.Background = new SolidColorBrush(Color.FromRgb(20, 20, 26));
		border.BorderBrush = new SolidColorBrush(Color.FromArgb(140, 75, 75, 95));
		border.BorderThickness = new Thickness(1.5);
		border.CornerRadius = new CornerRadius(16.0);
		border.Padding = new Thickness(24.0);
		border.Margin = new Thickness(12.0);
		border.Effect = new DropShadowEffect
		{
			BlurRadius = 22.0,
			ShadowDepth = 4.0,
			Opacity = 0.55,
			Color = Colors.Black
		};
		border.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			if (e.ButtonState == MouseButtonState.Pressed && !(e.OriginalSource is System.Windows.Controls.TextBox))
			{
				try
				{
					DragMove();
				}
				catch
				{
				}
			}
		};
		StackPanel stackPanel = new StackPanel();
		DockPanel dockPanel = new DockPanel();
		dockPanel.Margin = new Thickness(0.0, 0.0, 0.0, 18.0);
		System.Windows.Controls.Button button = new System.Windows.Controls.Button();
		button.Content = "✕";
		button.Width = 28.0;
		button.Height = 28.0;
		button.Background = Brushes.Transparent;
		button.BorderThickness = new Thickness(0.0);
		button.Foreground = new SolidColorBrush(Color.FromRgb(160, 162, 178));
		button.FontSize = 13.0;
		button.Cursor = System.Windows.Input.Cursors.Hand;
		button.Click += delegate
		{
			Close();
		};
		button.VerticalAlignment = VerticalAlignment.Top;
		FPenShared.Ui.Flat(button, 14.0);
		DockPanel.SetDock(button, Dock.Right);
		dockPanel.Children.Add(button);
		System.Windows.Controls.Image border2 = FPenShared.Ui.LogoImage(44.0);
		border2.Margin = new Thickness(0.0, 0.0, 12.0, 0.0);
		DockPanel.SetDock(border2, Dock.Left);
		dockPanel.Children.Add(border2);
		StackPanel stackPanel2 = new StackPanel();
		stackPanel2.VerticalAlignment = VerticalAlignment.Center;
		TextBlock textBlock2 = new TextBlock();
		textBlock2.Text = (_isUninstall ? "Uninstall FPen" : "Install FPen v" + FPenShared.AppInfo.Version);
		textBlock2.FontSize = 18.0;
		textBlock2.FontWeight = FontWeights.Bold;
		textBlock2.Foreground = Brushes.White;
		stackPanel2.Children.Add(textBlock2);
		TextBlock textBlock3 = new TextBlock();
		textBlock3.Text = (_isUninstall ? "Remove FPen and its startup & shortcut entries" : "Screen Annotation Tool by Febin Ani");
		textBlock3.FontSize = 11.5;
		textBlock3.Foreground = new SolidColorBrush(Color.FromRgb(150, 152, 170));
		textBlock3.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		stackPanel2.Children.Add(textBlock3);
		dockPanel.Children.Add(stackPanel2);
		stackPanel.Children.Add(dockPanel);
		if (_isUninstall)
		{
			string installedDir = (string.IsNullOrEmpty(customDir) ? SetupApp.GetInstalledDirOrDefault() : customDir);
			TextBlock textBlock4 = new TextBlock();
			textBlock4.Text = "This will uninstall FPen from:\n" + installedDir + "\n\nand remove Windows startup entries and shortcuts.";
			textBlock4.TextWrapping = TextWrapping.Wrap;
			textBlock4.Foreground = new SolidColorBrush(Color.FromRgb(210, 212, 224));
			textBlock4.FontSize = 12.5;
			textBlock4.Margin = new Thickness(0.0, 4.0, 0.0, 18.0);
			stackPanel.Children.Add(textBlock4);
			_statusText = new TextBlock();
			_statusText.Foreground = new SolidColorBrush(Color.FromRgb(52, 199, 89));
			_statusText.FontSize = 12.0;
			_statusText.Visibility = Visibility.Collapsed;
			_statusText.Margin = new Thickness(0.0, 0.0, 0.0, 12.0);
			stackPanel.Children.Add(_statusText);
			StackPanel element = CreateActionRow("Uninstall", Color.FromRgb(byte.MaxValue, 59, 48), delegate
			{
				if (_completed)
				{
					Close();
				}
				else
				{
					try
					{
						SetupApp.PerformUninstall(installedDir);
					}
					catch (Exception ex)
					{
						_statusText.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 69, 58));
						_statusText.Text = "Uninstall failed: " + ex.Message;
						_statusText.Visibility = Visibility.Visible;
						return;
					}
					_completed = true;
					_statusText.Foreground = new SolidColorBrush(Color.FromRgb(52, 199, 89));
					_statusText.Text = "FPen has been uninstalled cleanly.";
					_statusText.Visibility = Visibility.Visible;
					_primaryBtn.Content = "Finish";
					_primaryBtn.Background = new SolidColorBrush(Color.FromRgb(0, 122, byte.MaxValue));
					_cancelBtn.Visibility = Visibility.Collapsed;
				}
			});
			stackPanel.Children.Add(element);
		}
		else
		{
			TextBlock textBlock5 = new TextBlock();
			textBlock5.Text = "Install Location";
			textBlock5.Foreground = new SolidColorBrush(Color.FromRgb(180, 182, 198));
			textBlock5.FontSize = 11.5;
			textBlock5.FontWeight = FontWeights.SemiBold;
			textBlock5.Margin = new Thickness(0.0, 0.0, 0.0, 6.0);
			stackPanel.Children.Add(textBlock5);
			Grid grid = new Grid();
			grid.Margin = new Thickness(0.0, 0.0, 0.0, 16.0);
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			_pathBox = new System.Windows.Controls.TextBox();
			_pathBox.Text = (string.IsNullOrEmpty(customDir) ? SetupApp.GetDefaultInstallDir() : customDir);
			_pathBox.Background = new SolidColorBrush(Color.FromRgb(30, 30, 38));
			_pathBox.Foreground = Brushes.White;
		_pathBox.CaretBrush = Brushes.White;
			_pathBox.BorderBrush = new SolidColorBrush(Color.FromRgb(65, 65, 82));
			_pathBox.BorderThickness = new Thickness(1.0);
			_pathBox.Padding = new Thickness(8.0, 6.0, 8.0, 6.0);
			_pathBox.FontSize = 12.0;
			_pathBox.VerticalContentAlignment = VerticalAlignment.Center;
			Grid.SetColumn(_pathBox, 0);
			grid.Children.Add(_pathBox);
			System.Windows.Controls.Button button2 = CreateSecondaryButton("Browse...", delegate
			{
				using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
				folderBrowserDialog.Description = "Choose FPen installation folder";
				folderBrowserDialog.SelectedPath = _pathBox.Text;
				if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
				{
					_pathBox.Text = Path.Combine(folderBrowserDialog.SelectedPath, "FPen");
				}
			});
			button2.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
			Grid.SetColumn(button2, 1);
			grid.Children.Add(button2);
			stackPanel.Children.Add(grid);
			Border border3 = new Border();
			border3.Background = new SolidColorBrush(Color.FromRgb(26, 26, 34));
			border3.BorderBrush = new SolidColorBrush(Color.FromRgb(50, 50, 65));
			border3.BorderThickness = new Thickness(1.0);
			border3.CornerRadius = new CornerRadius(10.0);
			border3.Padding = new Thickness(12.0, 10.0, 12.0, 10.0);
			border3.Margin = new Thickness(0.0, 0.0, 0.0, 16.0);
			StackPanel stackPanel3 = new StackPanel();
			_startupCheck = CreateOptionCheckBox("Launch FPen automatically at Windows startup", isChecked: true);
			_desktopCheck = CreateOptionCheckBox("Create Desktop shortcut", isChecked: true);
			_startMenuCheck = CreateOptionCheckBox("Create Start Menu shortcut", isChecked: true);
			_launchCheck = CreateOptionCheckBox("Launch FPen right after installation", isChecked: true);
			stackPanel3.Children.Add(_startupCheck);
			stackPanel3.Children.Add(_desktopCheck);
			stackPanel3.Children.Add(_startMenuCheck);
			stackPanel3.Children.Add(_launchCheck);
			border3.Child = stackPanel3;
			stackPanel.Children.Add(border3);
			_statusText = new TextBlock();
			_statusText.Foreground = new SolidColorBrush(Color.FromRgb(52, 199, 89));
			_statusText.FontSize = 12.0;
			_statusText.TextWrapping = TextWrapping.Wrap;
			_statusText.Visibility = Visibility.Collapsed;
			_statusText.Margin = new Thickness(0.0, 0.0, 0.0, 12.0);
			stackPanel.Children.Add(_statusText);
			StackPanel element2 = CreateActionRow("Install", Color.FromRgb(0, 122, byte.MaxValue), delegate
			{
				if (_completed)
				{
					Close();
					return;
				}
				try
				{
					string text = _pathBox.Text.Trim();
					if (string.IsNullOrEmpty(text))
					{
						text = SetupApp.GetDefaultInstallDir();
					}
					SetupApp.PerformInstall(text, _startupCheck.IsChecked == true, _desktopCheck.IsChecked == true, _startMenuCheck.IsChecked == true, _launchCheck.IsChecked == true);
					_completed = true;
					_statusText.Foreground = new SolidColorBrush(Color.FromRgb(52, 199, 89));
					_statusText.Text = ((_startupCheck.IsChecked == true) ? "Installed successfully! FPen is registered to start with Windows." : "Installed successfully!");
					_statusText.Visibility = Visibility.Visible;
					_primaryBtn.Content = "Finish";
					_cancelBtn.Visibility = Visibility.Collapsed;
				}
				catch (Exception ex)
				{
					_statusText.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 69, 58));
					_statusText.Text = "Installation failed: " + ex.Message;
					_statusText.Visibility = Visibility.Visible;
				}
			});
			stackPanel.Children.Add(element2);
		}
		border.Child = stackPanel;
		base.Content = border;
	}

	private System.Windows.Controls.CheckBox CreateOptionCheckBox(string text, bool isChecked)
	{
		System.Windows.Controls.CheckBox checkBox = FPenShared.Ui.DarkCheckBox(text, isChecked, new SolidColorBrush(Color.FromRgb(225, 227, 238)));
		checkBox.FontSize = 12.5;
		checkBox.Margin = new Thickness(0.0, 5.0, 0.0, 5.0);
		return checkBox;
	}

	private StackPanel CreateActionRow(string primaryLabel, Color primaryColor, Action onPrimary)
	{
		StackPanel stackPanel = new StackPanel();
		stackPanel.Orientation = System.Windows.Controls.Orientation.Horizontal;
		stackPanel.HorizontalAlignment = System.Windows.HorizontalAlignment.Right;
		_cancelBtn = CreateSecondaryButton("Cancel", delegate
		{
			Close();
		});
		_cancelBtn.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
		stackPanel.Children.Add(_cancelBtn);
		_primaryBtn = new System.Windows.Controls.Button();
		_primaryBtn.Content = primaryLabel;
		_primaryBtn.Width = 108.0;
		_primaryBtn.Height = 34.0;
		_primaryBtn.Background = new SolidColorBrush(primaryColor);
		_primaryBtn.Foreground = Brushes.White;
		_primaryBtn.FontWeight = FontWeights.SemiBold;
		_primaryBtn.FontSize = 12.5;
		_primaryBtn.BorderThickness = new Thickness(0.0);
		_primaryBtn.Cursor = System.Windows.Input.Cursors.Hand;
		FPenShared.Ui.Flat(_primaryBtn, 8.0);
		_primaryBtn.Click += delegate
		{
			onPrimary();
		};
		stackPanel.Children.Add(_primaryBtn);
		return stackPanel;
	}

	private System.Windows.Controls.Button CreateSecondaryButton(string label, Action onClick)
	{
		System.Windows.Controls.Button button = new System.Windows.Controls.Button();
		button.Content = label;
		button.Padding = new Thickness(14.0, 6.0, 14.0, 6.0);
		button.Height = 34.0;
		button.Background = new SolidColorBrush(Color.FromRgb(42, 42, 54));
		button.Foreground = new SolidColorBrush(Color.FromRgb(220, 222, 235));
		button.BorderBrush = new SolidColorBrush(Color.FromRgb(65, 65, 82));
		button.BorderThickness = new Thickness(1.0);
		button.FontSize = 12.0;
		FPenShared.Ui.Flat(button, 8.0);
		button.Click += delegate
		{
			onClick();
		};
		return button;
	}
}
