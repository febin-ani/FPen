using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace FPen;

public class SettingsWindow : Window
{
	private static readonly Brush TextMain = new SolidColorBrush(Color.FromRgb(232, 233, 242));

	private static readonly Brush TextDim = new SolidColorBrush(Color.FromRgb(160, 162, 180));

	public SettingsWindow()
	{
		base.WindowStyle = WindowStyle.None;
		base.AllowsTransparency = true;
		base.Background = Brushes.Transparent;
		base.Width = 520.0;
		base.Height = 600.0;
		base.WindowStartupLocation = WindowStartupLocation.CenterScreen;
		base.Topmost = true;
		base.ShowInTaskbar = true;
		base.Title = "FPen Settings & Shortcuts";
		base.Icon = FPenShared.Ui.Logo;
		base.KeyDown += delegate(object s, KeyEventArgs e)
		{
			if (e.Key == Key.Escape)
			{
				Close();
			}
		};
		InitializeUI();
	}

	private void InitializeUI()
	{
		Border card = new Border
		{
			Background = new SolidColorBrush(Color.FromRgb(22, 22, 28)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(140, 75, 75, 90)),
			BorderThickness = new Thickness(1.5),
			CornerRadius = new CornerRadius(18.0),
			Padding = new Thickness(24.0, 20.0, 24.0, 20.0),
			Margin = new Thickness(14.0),
			Effect = new DropShadowEffect { BlurRadius = 24.0, ShadowDepth = 5.0, Opacity = 0.6, Color = Colors.Black }
		};
		Grid grid = new Grid();
		grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.0, GridUnitType.Star) });
		grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		// Header (also the drag handle)
		DockPanel header = new DockPanel { Margin = new Thickness(0.0, 0.0, 0.0, 14.0), Background = Brushes.Transparent };
		header.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			if (e.ButtonState == MouseButtonState.Pressed)
			{
				DragMove();
			}
		};
		Button close = FPenShared.Ui.Flat(new Button
		{
			Content = "✕",
			Foreground = TextDim,
			FontSize = 13.0,
			Width = 30.0,
			Height = 30.0,
			Background = Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			VerticalAlignment = VerticalAlignment.Top,
			ToolTip = "Close (Esc)"
		}, 15.0);
		close.Click += delegate
		{
			Close();
		};
		DockPanel.SetDock(close, Dock.Right);
		header.Children.Add(close);
		Image logo = FPenShared.Ui.LogoImage(46.0);
		logo.Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		DockPanel.SetDock(logo, Dock.Left);
		header.Children.Add(logo);
		StackPanel titles = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
		titles.Children.Add(new TextBlock { Text = "FPen", FontSize = 21.0, FontWeight = FontWeights.Bold, Foreground = Brushes.White });
		titles.Children.Add(new TextBlock
		{
			Text = "Screen Annotation & Presentation  ·  v" + FPenShared.AppInfo.Version + "  ·  by " + FPenShared.AppInfo.Publisher,
			FontSize = 11.5,
			Foreground = TextDim,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		});
		header.Children.Add(titles);
		Grid.SetRow(header, 0);
		grid.Children.Add(header);

		ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0.0, 0.0, 6.0, 0.0) };
		StackPanel body = new StackPanel();

		AddSectionHeader(body, "GENERAL");
		CheckBox startup = FPenShared.Ui.DarkCheckBox("Start FPen with Windows", TrayIconManager.IsStartupEnabledPublic(), TextMain);
		startup.FontSize = 12.5;
		startup.Margin = new Thickness(0.0, 2.0, 0.0, 4.0);
		startup.Click += delegate
		{
			TrayIconManager.SetStartupEnabledPublic(startup.IsChecked == true);
		};
		body.Children.Add(startup);
		body.Children.Add(new TextBlock
		{
			Text = "Colour, pen size and toolbar position are remembered between sessions. Screenshots saved with Ctrl+Alt+Shift+S go to Pictures\\FPen.",
			TextWrapping = TextWrapping.Wrap,
			Foreground = TextDim,
			FontSize = 11.0,
			Margin = new Thickness(26.0, 0.0, 0.0, 4.0)
		});

		AddSectionHeader(body, "TOOLS");
		AddShortcutItem(body, "Ctrl + Alt + C", "Cursor / click-through (use apps underneath)");
		AddShortcutItem(body, "Ctrl + Alt + P", "Pen (smoothed freehand ink)");
		AddShortcutItem(body, "Ctrl + Alt + H", "Highlighter (translucent)");
		AddShortcutItem(body, "Ctrl + Alt + E", "Eraser (ink, shapes, text and steps)");
		AddShortcutItem(body, "Ctrl + Alt + L", "Line (hold Shift to snap to 45°)");
		AddShortcutItem(body, "Ctrl + Alt + A", "Arrow (hold Shift to snap to 45°)");
		AddShortcutItem(body, "Ctrl + Alt + R", "Rectangle (hold Shift for a square)");
		AddShortcutItem(body, "Ctrl + Alt + O", "Ellipse (hold Shift for a circle)");
		AddShortcutItem(body, "Ctrl + Alt + T", "Text (Enter/Esc to finish, Shift+Enter new line)");
		AddShortcutItem(body, "Ctrl + Alt + N", "Numbered step badges 1, 2, 3…");
		AddShortcutItem(body, "Ctrl + Alt + F", "Fading ink (vanishes after 1.5 s)");
		AddShortcutItem(body, "Ctrl + Alt + X", "Laser pointer spotlight");
		AddShortcutItem(body, "Ctrl + Alt + 1…8", "Quick colours (first eight palette colours)");

		AddSectionHeader(body, "BOARD, CAPTURE & VIEW");
		AddShortcutItem(body, "Ctrl + Alt + W", "Toggle whiteboard");
		AddShortcutItem(body, "Ctrl + Alt + B", "Toggle blackboard");
		AddShortcutItem(body, "Ctrl + Alt + S", "Snip a region to the clipboard (Esc cancels)");
		AddShortcutItem(body, "Ctrl + Alt + Shift + S", "Save full-screen screenshot to Pictures\\FPen");
		AddShortcutItem(body, "Ctrl + Alt + V", "Hide / show all ink");
		AddShortcutItem(body, "Ctrl + Alt + D", "Collapse / expand toolbar");

		AddSectionHeader(body, "EDIT");
		AddShortcutItem(body, "Ctrl + Alt + Z", "Undo");
		AddShortcutItem(body, "Ctrl + Alt + Y", "Redo");
		AddShortcutItem(body, "Ctrl + Alt + K", "Clear all (undoable)");

		AddSectionHeader(body, "HIGHLIGHTS");
		AddFeatureItem(body, "Multi-monitor overlay", "Covers every connected display with Per-Monitor v2 DPI awareness.");
		AddFeatureItem(body, "Natural stroke smoothing", "Two-pass Gaussian smoothing removes mouse jitter but keeps your shape.");
		AddFeatureItem(body, "DPI-accurate snipping", "Drag a region with a live size readout; it lands straight on the clipboard.");
		AddFeatureItem(body, "Tray menu", "Right-click the tray icon for boards, screenshots, step reset and startup options.");

		scroller.Content = body;
		Grid.SetRow(scroller, 1);
		grid.Children.Add(scroller);

		Button done = FPenShared.Ui.Flat(new Button
		{
			Content = "Done",
			Width = 110.0,
			Height = 34.0,
			HorizontalAlignment = HorizontalAlignment.Right,
			Background = new SolidColorBrush(FPenShared.Ui.Accent),
			Foreground = Brushes.White,
			FontWeight = FontWeights.SemiBold,
			BorderThickness = new Thickness(0.0),
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
		}, 8.0);
		done.Click += delegate
		{
			Close();
		};
		Grid.SetRow(done, 2);
		grid.Children.Add(done);
		card.Child = grid;
		base.Content = card;
	}

	private static void AddSectionHeader(StackPanel parent, string title)
	{
		parent.Children.Add(new TextBlock
		{
			Text = title,
			FontSize = 10.5,
			FontWeight = FontWeights.Bold,
			Foreground = new SolidColorBrush(Color.FromRgb(90, 160, 255)),
			Margin = new Thickness(0.0, 14.0, 0.0, 7.0)
		});
	}

	private static void AddShortcutItem(StackPanel parent, string keyCombo, string description)
	{
		DockPanel row = new DockPanel { Margin = new Thickness(0.0, 2.5, 0.0, 2.5) };
		Border key = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(70, 255, 255, 255)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(5.0),
			Padding = new Thickness(7.0, 3.0, 7.0, 3.0),
			Width = 148.0,
			Child = new TextBlock
			{
				Text = keyCombo,
				Foreground = new SolidColorBrush(Color.FromRgb(245, 245, 255)),
				FontWeight = FontWeights.SemiBold,
				FontSize = 11.0,
				HorizontalAlignment = HorizontalAlignment.Center
			}
		};
		DockPanel.SetDock(key, Dock.Left);
		row.Children.Add(key);
		row.Children.Add(new TextBlock
		{
			Text = description,
			Foreground = new SolidColorBrush(Color.FromRgb(205, 206, 220)),
			FontSize = 12.0,
			Margin = new Thickness(12.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		});
		parent.Children.Add(row);
	}

	private static void AddFeatureItem(StackPanel parent, string name, string description)
	{
		StackPanel item = new StackPanel { Margin = new Thickness(0.0, 4.0, 0.0, 4.0) };
		item.Children.Add(new TextBlock
		{
			Text = name,
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush(Color.FromRgb(52, 199, 89)),
			FontSize = 12.0
		});
		item.Children.Add(new TextBlock
		{
			Text = description,
			Foreground = TextDim,
			FontSize = 11.0,
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		});
		parent.Children.Add(item);
	}
}
