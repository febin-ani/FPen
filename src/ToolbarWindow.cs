using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace FPen;

public class ToolbarWindow : Window
{
	private readonly DrawingSettings _settings;

	private readonly DrawingSurfaceWindow _surface;

	private StackPanel _mainStack;

	private StackPanel _collapsibleContainer;

	private StackPanel _toolsStack;

	private Border _mainCard;

	private ToolbarButton _toggleCollapseBtn;

	private bool _isCollapsed;

	private Popup _colorPopup;

	private Popup _sizePopup;

	private Popup _shapesPopup;

	private Border _activeColorIndicator;

	private Border _activeSizeIndicator;

	private Ellipse _sizeDot;

	private readonly Dictionary<ToolMode, ToolbarButton> _toolButtons = new Dictionary<ToolMode, ToolbarButton>();

	private ToolbarButton _shapesLauncherButton;

	private ToolbarButton _boardButton;

	private ToolbarButton _eyeButton;

	private ToastWindow _toast;

	private readonly List<Color> _swatchColors = new List<Color>();

	public bool IsCollapsed => _isCollapsed;

	public event Action SaveScreenshotRequested;

	public event Action SettingsRequested;

	public ToolbarWindow(DrawingSettings settings, DrawingSurfaceWindow surface)
	{
		_settings = settings;
		_surface = surface;
		base.WindowStyle = WindowStyle.None;
		base.AllowsTransparency = true;
		base.Background = Brushes.Transparent;
		base.Topmost = true;
		base.ShowInTaskbar = true;
		base.Title = "FPen";
		base.Width = 66.0;
		base.SizeToContent = SizeToContent.Height;
		base.Icon = FPenShared.Ui.Logo;
		base.Left = SystemParameters.WorkArea.Left + SystemParameters.WorkArea.Width - 85.0;
		base.Top = SystemParameters.WorkArea.Top + 40.0;
		InitializeUI();
		UpdateActiveToolUI();
		RefreshColorAndSize();
	}

	/// <summary>Moves the toolbar to a saved spot, pulling it back on-screen if that monitor is gone.</summary>
	public void RestorePosition(double? left, double? top)
	{
		if (!left.HasValue || !top.HasValue)
		{
			return;
		}
		double minX = SystemParameters.VirtualScreenLeft;
		double minY = SystemParameters.VirtualScreenTop;
		double maxX = minX + SystemParameters.VirtualScreenWidth - base.Width;
		double maxY = minY + SystemParameters.VirtualScreenHeight - 60.0;
		base.Left = Math.Max(minX, Math.Min(maxX, left.Value));
		base.Top = Math.Max(minY, Math.Min(maxY, top.Value));
	}

	private void InitializeUI()
	{
		_mainCard = new Border();
		_mainCard.Width = 66.0;
		_mainCard.CornerRadius = new CornerRadius(14.0);
		_mainCard.Background = new SolidColorBrush(Color.FromArgb(245, 20, 20, 26));
		_mainCard.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 60, 60, 75));
		_mainCard.BorderThickness = new Thickness(1.5);
		_mainCard.Padding = new Thickness(3.0, 4.0, 3.0, 4.0);
		_mainCard.Effect = new DropShadowEffect
		{
			BlurRadius = 20.0,
			ShadowDepth = 4.0,
			Opacity = 0.55,
			Color = Colors.Black
		};
		_mainStack = new StackPanel();
		_mainCard.Child = _mainStack;
		Border border = new Border();
		border.Height = 10.0;
		border.Margin = new Thickness(0.0, 0.0, 0.0, 2.0);
		border.Background = Brushes.Transparent;
		border.Cursor = Cursors.SizeAll;
		border.ToolTip = "Drag to reposition toolbar anywhere";
		border.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			if (e.ButtonState == MouseButtonState.Pressed)
			{
				DragMove();
			}
		};
		Border border2 = new Border();
		border2.Width = 24.0;
		border2.Height = 3.0;
		border2.CornerRadius = new CornerRadius(1.5);
		border2.Background = new SolidColorBrush(Color.FromArgb(160, 130, 130, 145));
		border2.HorizontalAlignment = HorizontalAlignment.Center;
		border2.VerticalAlignment = VerticalAlignment.Center;
		border.Child = border2;
		_mainStack.Children.Add(border);
		_toggleCollapseBtn = new ToolbarButton(IconGeometries.ChevronUp, "Collapse Toolbar (Ctrl+Alt+D)", ToggleCollapse, null, null, 28.0, 20.0, 11.0);
		ToolbarButton settingsBtn = new ToolbarButton(IconGeometries.Settings, "FPen Settings & Shortcuts", delegate
		{
			this.SettingsRequested?.Invoke();
		}, null, null, 28.0, 20.0, 12.0);
		_mainStack.Children.Add(CreatePairRow(_toggleCollapseBtn, settingsBtn));
		_collapsibleContainer = new StackPanel();
		_collapsibleContainer.Children.Add(CreateSeparator());
		_toolsStack = new StackPanel();
		_collapsibleContainer.Children.Add(_toolsStack);
		ToolbarButton left = CreateToolButton(ToolMode.Cursor, IconGeometries.Cursor, "Cursor / Click-through Mode (Ctrl+Alt+C)", Color.FromRgb(0, 122, byte.MaxValue));
		ToolbarButton right = CreateToolButton(ToolMode.Pen, IconGeometries.Pen, "Pen Tool (Ctrl+Alt+P)", Color.FromRgb(0, 122, byte.MaxValue));
		_toolsStack.Children.Add(CreatePairRow(left, right));
		ToolbarButton left2 = CreateToolButton(ToolMode.Highlighter, IconGeometries.Highlighter, "Highlighter Tool (Ctrl+Alt+H)", Color.FromRgb(byte.MaxValue, 149, 0));
		ToolbarButton right2 = CreateToolButton(ToolMode.Eraser, IconGeometries.Eraser, "Eraser Tool (Ctrl+Alt+E)", Color.FromRgb(byte.MaxValue, 45, 85));
		_toolsStack.Children.Add(CreatePairRow(left2, right2));
		_shapesLauncherButton = new ToolbarButton(IconGeometries.Shapes, "Shapes: Line, Arrow, Rectangle, Ellipse", ToggleShapesPopup, Color.FromRgb(50, 173, 230));
		ToolbarButton right3 = CreateToolButton(ToolMode.Text, IconGeometries.Text, "Text Annotation Note (Ctrl+Alt+T)", Color.FromRgb(52, 199, 89));
		_toolsStack.Children.Add(CreatePairRow(_shapesLauncherButton, right3));
		ToolbarButton left3 = CreateToolButton(ToolMode.NumberedStep, IconGeometries.NumberedStep, "Numbered Step Stamp 1, 2, 3... (Ctrl+Alt+N)", Color.FromRgb(48, 209, 88));
		ToolbarButton right4 = CreateToolButton(ToolMode.FadingInk, IconGeometries.Sparkle, "Fading Ink (Disappears in 1.5s - Ctrl+Alt+F)", Color.FromRgb(byte.MaxValue, 204, 0));
		_toolsStack.Children.Add(CreatePairRow(left3, right4));
		ToolbarButton left4 = CreateToolButton(ToolMode.LaserPointer, IconGeometries.Laser, "Laser Pointer Spotlight (Ctrl+Alt+X)", Color.FromRgb(byte.MaxValue, 45, 136));
		_boardButton = new ToolbarButton(IconGeometries.Board, "Board Mode: Screen / Whiteboard / Blackboard (Ctrl+Alt+W)", CycleBoardMode, Color.FromRgb(88, 86, 214));
		_toolsStack.Children.Add(CreatePairRow(left4, _boardButton));
		ToolbarButton left5 = new ToolbarButton(IconGeometries.Camera, "Screen Snip to Clipboard (Ctrl+Alt+S)", delegate
		{
			if (_surface != null)
			{
				_surface.StartSnipping();
			}
		}, Color.FromRgb(0, 122, byte.MaxValue));
		ToolbarButton right5 = new ToolbarButton(IconGeometries.Save, "Save Full-Screen Screenshot to Pictures\\FPen (Ctrl+Alt+Shift+S)", delegate
		{
			this.SaveScreenshotRequested?.Invoke();
		}, Color.FromRgb(52, 199, 89));
		_toolsStack.Children.Add(CreatePairRow(left5, right5));
		_collapsibleContainer.Children.Add(CreateSeparator());
		Button colorBtn = new Button();
		colorBtn.Width = 28.0;
		colorBtn.Height = 25.0;
		colorBtn.Margin = new Thickness(1.0);
		colorBtn.Background = Brushes.Transparent;
		colorBtn.BorderThickness = new Thickness(0.0);
		colorBtn.Cursor = Cursors.Hand;
		colorBtn.ToolTip = "Color Palette";
		colorBtn.ToolTip = "Color Palette (Ctrl+Alt+1..8 for quick colors)";
		FPenShared.Ui.Flat(colorBtn, 5.0);
		_activeColorIndicator = new Border();
		_activeColorIndicator.Width = 24.0;
		_activeColorIndicator.Height = 20.0;
		_activeColorIndicator.CornerRadius = new CornerRadius(5.0);
		_activeColorIndicator.Background = new SolidColorBrush(_settings.CurrentColor);
		_activeColorIndicator.BorderBrush = new SolidColorBrush(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		_activeColorIndicator.BorderThickness = new Thickness(1.0);
		_activeColorIndicator.HorizontalAlignment = HorizontalAlignment.Center;
		_activeColorIndicator.VerticalAlignment = VerticalAlignment.Center;
		colorBtn.Content = _activeColorIndicator;
		colorBtn.Click += delegate
		{
			ToggleColorPopup(colorBtn);
		};
		Button sizeBtn = new Button();
		sizeBtn.Width = 28.0;
		sizeBtn.Height = 25.0;
		sizeBtn.Margin = new Thickness(1.0);
		sizeBtn.Background = Brushes.Transparent;
		sizeBtn.BorderThickness = new Thickness(0.0);
		sizeBtn.Cursor = Cursors.Hand;
		sizeBtn.ToolTip = "Pen Size / Stroke Thickness";
		FPenShared.Ui.Flat(sizeBtn, 5.0);
		_activeSizeIndicator = new Border();
		_activeSizeIndicator.Width = 24.0;
		_activeSizeIndicator.Height = 20.0;
		_activeSizeIndicator.CornerRadius = new CornerRadius(5.0);
		_activeSizeIndicator.Background = new SolidColorBrush(Color.FromArgb(35, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		_activeSizeIndicator.BorderBrush = new SolidColorBrush(Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		_activeSizeIndicator.BorderThickness = new Thickness(1.0);
		_sizeDot = new Ellipse();
		_sizeDot.Width = Math.Min(14.0, Math.Max(3.0, _settings.StrokeThickness * 1.2));
		_sizeDot.Height = _sizeDot.Width;
		_sizeDot.Fill = Brushes.White;
		_sizeDot.HorizontalAlignment = HorizontalAlignment.Center;
		_sizeDot.VerticalAlignment = VerticalAlignment.Center;
		_activeSizeIndicator.Child = _sizeDot;
		sizeBtn.Content = _activeSizeIndicator;
		sizeBtn.Click += delegate
		{
			ToggleSizePopup(sizeBtn);
		};
		_collapsibleContainer.Children.Add(CreatePairRow(colorBtn, sizeBtn));
		_collapsibleContainer.Children.Add(CreateSeparator());
		ToolbarButton left6 = new ToolbarButton(IconGeometries.Undo, "Undo (Ctrl+Alt+Z)", delegate
		{
			if (_surface != null)
			{
				_surface.Undo();
			}
		}, null, null, 28.0, 23.0, 12.0);
		ToolbarButton right6 = new ToolbarButton(IconGeometries.Redo, "Redo (Ctrl+Alt+Y)", delegate
		{
			if (_surface != null)
			{
				_surface.Redo();
			}
		}, null, null, 28.0, 23.0, 12.0);
		_collapsibleContainer.Children.Add(CreatePairRow(left6, right6));
		_eyeButton = new ToolbarButton(IconGeometries.Eye, "Toggle Hide/Show Ink (Ctrl+Alt+V)", delegate
		{
			if (_surface != null)
			{
				_surface.ToggleInkVisibility();
				SyncInkVisibility();
			}
		}, Color.FromRgb(byte.MaxValue, 149, 0), null, 28.0, 23.0, 12.0);
		ToolbarButton right7 = new ToolbarButton(IconGeometries.Trash, "Clear All Ink (Ctrl+Alt+K)", delegate
		{
			if (_surface != null)
			{
				_surface.ClearAll();
			}
		}, Color.FromRgb(byte.MaxValue, 59, 48), Color.FromRgb(byte.MaxValue, 69, 58), 28.0, 23.0, 12.0);
		_collapsibleContainer.Children.Add(CreatePairRow(_eyeButton, right7));
		_mainStack.Children.Add(_collapsibleContainer);
		base.Content = _mainCard;
		BuildPopups();
	}

	private ToolbarButton CreateToolButton(ToolMode mode, Geometry geom, string tooltip, Color activeColor)
	{
		ToolbarButton toolbarButton = new ToolbarButton(geom, tooltip, delegate
		{
			SelectTool(mode);
		}, activeColor);
		_toolButtons[mode] = toolbarButton;
		return toolbarButton;
	}

	private StackPanel CreatePairRow(UIElement left, UIElement right)
	{
		StackPanel stackPanel = new StackPanel();
		stackPanel.Orientation = Orientation.Horizontal;
		stackPanel.HorizontalAlignment = HorizontalAlignment.Center;
		StackPanel stackPanel2 = stackPanel;
		if (left != null)
		{
			stackPanel2.Children.Add(left);
		}
		if (right != null)
		{
			stackPanel2.Children.Add(right);
		}
		return stackPanel2;
	}

	private Border CreateSeparator()
	{
		Border border = new Border();
		border.Height = 1.0;
		border.Margin = new Thickness(4.0, 2.0, 4.0, 2.0);
		border.Background = new SolidColorBrush(Color.FromArgb(35, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		return border;
	}

	public void SelectTool(ToolMode mode)
	{
		_settings.CurrentTool = mode;
		if (_surface != null)
		{
			_surface.ApplySettings();
		}
		UpdateActiveToolUI();
	}

	public void UpdateActiveToolUI()
	{
		foreach (KeyValuePair<ToolMode, ToolbarButton> toolButton in _toolButtons)
		{
			toolButton.Value.IsActive = toolButton.Key == _settings.CurrentTool;
		}
		bool isActive = _settings.CurrentTool == ToolMode.Line || _settings.CurrentTool == ToolMode.Arrow || _settings.CurrentTool == ToolMode.Rectangle || _settings.CurrentTool == ToolMode.Ellipse;
		_shapesLauncherButton.IsActive = isActive;
		foreach (KeyValuePair<ToolMode, ToolbarButton> shapeButton in _shapeButtons)
		{
			shapeButton.Value.IsActive = shapeButton.Key == _settings.CurrentTool;
		}
		if (_settings.CurrentTool == ToolMode.Line)
		{
			_shapesLauncherButton.SetIconGeometry(IconGeometries.Line, "Line Tool Active (Ctrl+Alt+L)");
		}
		else if (_settings.CurrentTool == ToolMode.Arrow)
		{
			_shapesLauncherButton.SetIconGeometry(IconGeometries.Arrow, "Arrow Tool Active (Ctrl+Alt+A)");
		}
		else if (_settings.CurrentTool == ToolMode.Rectangle)
		{
			_shapesLauncherButton.SetIconGeometry(IconGeometries.Rectangle, "Rectangle Tool Active (Ctrl+Alt+R)");
		}
		else if (_settings.CurrentTool == ToolMode.Ellipse)
		{
			_shapesLauncherButton.SetIconGeometry(IconGeometries.Ellipse, "Ellipse Tool Active (Ctrl+Alt+O)");
		}
		else
		{
			_shapesLauncherButton.SetIconGeometry(IconGeometries.Shapes, "Shapes: Line, Arrow, Rectangle, Ellipse");
		}
		_boardButton.IsActive = _settings.CurrentBoard != BoardMode.Transparent;
		switch (_settings.CurrentBoard)
		{
		case BoardMode.Whiteboard:
			_boardButton.SetIconGeometry(IconGeometries.Whiteboard, "Whiteboard active: click for Blackboard (Ctrl+Alt+W / B)");
			break;
		case BoardMode.Blackboard:
			_boardButton.SetIconGeometry(IconGeometries.Board, "Blackboard active: click to return to Desktop (Ctrl+Alt+W / B)");
			break;
		default:
			_boardButton.SetIconGeometry(IconGeometries.Board, "Board Mode: Desktop / Whiteboard / Blackboard (Ctrl+Alt+W / B)");
			break;
		}
	}

	private void CycleBoardMode()
	{
		if (_settings.CurrentBoard == BoardMode.Transparent)
		{
			_settings.CurrentBoard = BoardMode.Whiteboard;
		}
		else if (_settings.CurrentBoard == BoardMode.Whiteboard)
		{
			_settings.CurrentBoard = BoardMode.Blackboard;
		}
		else
		{
			_settings.CurrentBoard = BoardMode.Transparent;
		}
		if (_surface != null)
		{
			_surface.ApplySettings();
		}
		UpdateActiveToolUI();
		ShowToast((_settings.CurrentBoard == BoardMode.Whiteboard) ? "Whiteboard Mode" : ((_settings.CurrentBoard == BoardMode.Blackboard) ? "Blackboard Mode" : "Desktop Mode"));
	}

	public void CollapseToolbar()
	{
		_isCollapsed = true;
		_colorPopup.IsOpen = false;
		_sizePopup.IsOpen = false;
		_shapesPopup.IsOpen = false;
		_collapsibleContainer.Visibility = Visibility.Collapsed;
		_toggleCollapseBtn.SetIconGeometry(IconGeometries.ChevronDown, "Expand Toolbar (Ctrl+Alt+D)");
	}

	public void ExpandToolbar()
	{
		_isCollapsed = false;
		_collapsibleContainer.Visibility = Visibility.Visible;
		_toggleCollapseBtn.SetIconGeometry(IconGeometries.ChevronUp, "Collapse Toolbar (Ctrl+Alt+D)");
	}

	public void ToggleCollapse()
	{
		if (_isCollapsed)
		{
			ExpandToolbar();
		}
		else
		{
			CollapseToolbar();
		}
	}

	private void BuildPopups()
	{
		_colorPopup = new Popup();
		_colorPopup.AllowsTransparency = true;
		_colorPopup.Placement = PlacementMode.Left;
		_colorPopup.StaysOpen = false;
		Border border = new Border();
		border.Background = new SolidColorBrush(Color.FromArgb(245, 22, 22, 28));
		border.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 75, 75, 90));
		border.BorderThickness = new Thickness(1.5);
		border.CornerRadius = new CornerRadius(12.0);
		border.Padding = new Thickness(8.0);
		border.Margin = new Thickness(10.0);
		border.Effect = new DropShadowEffect
		{
			BlurRadius = 18.0,
			ShadowDepth = 4.0,
			Opacity = 0.55
		};
		UniformGrid uniformGrid = new UniformGrid();
		uniformGrid.Columns = 2;
		foreach (ColorItem color in AppPalette.Colors)
		{
			ColorItem item = color;
			Button button = new Button();
			button.Width = 30.0;
			button.Height = 30.0;
			button.Margin = new Thickness(2.0);
			button.Cursor = Cursors.Hand;
			button.ToolTip = item.Name;
			button.Background = Brushes.Transparent;
			button.BorderThickness = new Thickness(2.0);
			button.BorderBrush = Brushes.Transparent;
			FPenShared.Ui.Flat(button, 8.0);
			_swatchColors.Add(item.Color);
			Border border2 = new Border();
			border2.Width = 24.0;
			border2.Height = 24.0;
			border2.CornerRadius = new CornerRadius(5.0);
			border2.Background = new SolidColorBrush(item.Color);
			border2.BorderBrush = new SolidColorBrush(Color.FromArgb(120, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			border2.BorderThickness = new Thickness(1.0);
			button.Content = border2;
			_swatchButtons.Add(button);
			button.Click += delegate
			{
				SetColor(item.Color);
				_colorPopup.IsOpen = false;
			};
			uniformGrid.Children.Add(button);
		}
		border.Child = uniformGrid;
		_colorPopup.Child = border;
		_sizePopup = new Popup();
		_sizePopup.AllowsTransparency = true;
		_sizePopup.Placement = PlacementMode.Left;
		_sizePopup.StaysOpen = false;
		Border border3 = new Border();
		border3.Background = new SolidColorBrush(Color.FromArgb(245, 22, 22, 28));
		border3.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 75, 75, 90));
		border3.BorderThickness = new Thickness(1.5);
		border3.CornerRadius = new CornerRadius(12.0);
		border3.Padding = new Thickness(6.0);
		border3.Margin = new Thickness(10.0);
		border3.Effect = new DropShadowEffect
		{
			BlurRadius = 18.0,
			ShadowDepth = 4.0,
			Opacity = 0.55
		};
		StackPanel stackPanel = new StackPanel();
		double[] array = new double[4] { 2.5, 5.0, 10.0, 20.0 };
		string[] array2 = new string[4] { "Fine (2.5px)", "Medium (5px)", "Bold (10px)", "Heavy (20px)" };
		for (int i = 0; i < array.Length; i++)
		{
			double sz = array[i];
			string text = array2[i];
			Button button2 = new Button();
			button2.Height = 30.0;
			button2.Width = 110.0;
			button2.Margin = new Thickness(1.0);
			button2.Background = Brushes.Transparent;
			button2.BorderThickness = new Thickness(0.0);
			button2.ToolTip = text;
			button2.HorizontalContentAlignment = HorizontalAlignment.Left;
			FPenShared.Ui.Flat(button2, 7.0);
			_sizeButtons.Add(new KeyValuePair<double, Button>(sz, button2));
			StackPanel stackPanel2 = new StackPanel();
			stackPanel2.Orientation = Orientation.Horizontal;
			stackPanel2.HorizontalAlignment = HorizontalAlignment.Left;
			stackPanel2.Width = 104.0;
			Ellipse ellipse = new Ellipse();
			ellipse.Width = Math.Min(16.0, Math.Max(4.0, sz));
			ellipse.Height = ellipse.Width;
			ellipse.Fill = Brushes.White;
			ellipse.Margin = new Thickness(6.0, 0.0, 10.0, 0.0);
			ellipse.VerticalAlignment = VerticalAlignment.Center;
			stackPanel2.Children.Add(ellipse);
			TextBlock textBlock = new TextBlock();
			textBlock.Text = text;
			textBlock.Foreground = Brushes.White;
			textBlock.FontSize = 11.0;
			textBlock.FontWeight = FontWeights.Medium;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			stackPanel2.Children.Add(textBlock);
			button2.Content = stackPanel2;
			button2.Click += delegate
			{
				SetThickness(sz);
				_sizePopup.IsOpen = false;
			};
			stackPanel.Children.Add(button2);
		}
		border3.Child = stackPanel;
		_sizePopup.Child = border3;
		_shapesPopup = new Popup();
		_shapesPopup.AllowsTransparency = true;
		_shapesPopup.Placement = PlacementMode.Left;
		_shapesPopup.StaysOpen = false;
		Border border4 = new Border();
		border4.Background = new SolidColorBrush(Color.FromArgb(245, 22, 22, 28));
		border4.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 75, 75, 90));
		border4.BorderThickness = new Thickness(1.5);
		border4.CornerRadius = new CornerRadius(12.0);
		border4.Padding = new Thickness(5.0);
		border4.Margin = new Thickness(10.0);
		border4.Effect = new DropShadowEffect
		{
			BlurRadius = 18.0,
			ShadowDepth = 4.0,
			Opacity = 0.55
		};
		StackPanel stackPanel3 = new StackPanel();
		ToolbarButton element = new ToolbarButton(IconGeometries.Line, "Line Tool (Ctrl+Alt+L)", delegate
		{
			SelectTool(ToolMode.Line);
			_shapesPopup.IsOpen = false;
		}, Color.FromRgb(50, 173, 230), null, 32.0, 28.0, 14.0);
		ToolbarButton element2 = new ToolbarButton(IconGeometries.Arrow, "Arrow Tool (Ctrl+Alt+A)", delegate
		{
			SelectTool(ToolMode.Arrow);
			_shapesPopup.IsOpen = false;
		}, Color.FromRgb(50, 173, 230), null, 32.0, 28.0, 14.0);
		ToolbarButton element3 = new ToolbarButton(IconGeometries.Rectangle, "Rectangle Tool (Ctrl+Alt+R)", delegate
		{
			SelectTool(ToolMode.Rectangle);
			_shapesPopup.IsOpen = false;
		}, Color.FromRgb(50, 173, 230), null, 32.0, 28.0, 14.0);
		ToolbarButton element4 = new ToolbarButton(IconGeometries.Ellipse, "Ellipse Tool (Ctrl+Alt+O)", delegate
		{
			SelectTool(ToolMode.Ellipse);
			_shapesPopup.IsOpen = false;
		}, Color.FromRgb(50, 173, 230), null, 32.0, 28.0, 14.0);
		_shapeButtons[ToolMode.Line] = element;
		_shapeButtons[ToolMode.Arrow] = element2;
		_shapeButtons[ToolMode.Rectangle] = element3;
		_shapeButtons[ToolMode.Ellipse] = element4;
		stackPanel3.Children.Add(element);
		stackPanel3.Children.Add(element2);
		stackPanel3.Children.Add(element3);
		stackPanel3.Children.Add(element4);
		border4.Child = stackPanel3;
		_shapesPopup.Child = border4;
	}

	private readonly Dictionary<ToolMode, ToolbarButton> _shapeButtons = new Dictionary<ToolMode, ToolbarButton>();

	private readonly List<Button> _swatchButtons = new List<Button>();

	private readonly List<KeyValuePair<double, Button>> _sizeButtons = new List<KeyValuePair<double, Button>>();

	public void SetColor(Color color)
	{
		_settings.CurrentColor = color;
		_surface?.ApplySettings();
		RefreshColorAndSize();
	}

	public void SetThickness(double thickness)
	{
		_settings.StrokeThickness = thickness;
		_surface?.ApplySettings();
		RefreshColorAndSize();
	}

	/// <summary>Updates the colour chip, size dot and the selection rings inside both pickers.</summary>
	public void RefreshColorAndSize()
	{
		_activeColorIndicator.Background = new SolidColorBrush(_settings.CurrentColor);
		_sizeDot.Width = Math.Min(14.0, Math.Max(3.0, _settings.StrokeThickness * 1.2));
		_sizeDot.Height = _sizeDot.Width;
		Brush ring = new SolidColorBrush(Color.FromRgb(255, 255, 255));
		for (int i = 0; i < _swatchButtons.Count; i++)
		{
			Color c = _swatchColors[i];
			bool selected = c.R == _settings.CurrentColor.R && c.G == _settings.CurrentColor.G && c.B == _settings.CurrentColor.B;
			_swatchButtons[i].BorderBrush = selected ? ring : Brushes.Transparent;
		}
		foreach (KeyValuePair<double, Button> row in _sizeButtons)
		{
			bool selected = Math.Abs(row.Key - _settings.StrokeThickness) < 0.01;
			row.Value.Background = selected ? new SolidColorBrush(Color.FromArgb(255, 0, 122, 255)) : Brushes.Transparent;
		}
	}

	public void SyncInkVisibility()
	{
		_eyeButton.IsActive = !_settings.IsInkVisible;
		_eyeButton.ToolTip = _settings.IsInkVisible ? "Hide Ink (Ctrl+Alt+V)" : "Show Ink (Ctrl+Alt+V)";
	}

	/// <summary>Open pickers towards the side of the screen that has room.</summary>
	private PlacementMode PopupSide()
	{
		Rect area = SystemParameters.WorkArea;
		return (base.Left + base.ActualWidth / 2.0 < area.Left + area.Width / 2.0) ? PlacementMode.Right : PlacementMode.Left;
	}

	private void ToggleColorPopup(UIElement placementTarget)
	{
		TogglePopup(_colorPopup, placementTarget);
	}

	private void ToggleSizePopup(UIElement placementTarget)
	{
		TogglePopup(_sizePopup, placementTarget);
	}

	private void ToggleShapesPopup()
	{
		TogglePopup(_shapesPopup, _shapesLauncherButton);
	}

	private readonly Dictionary<Popup, DateTime> _popupClosedAt = new Dictionary<Popup, DateTime>();

	/// <summary>Opens one picker and closes the others; a second click on its button closes it.</summary>
	private void TogglePopup(Popup popup, UIElement placementTarget)
	{
		foreach (Popup other in new Popup[3] { _colorPopup, _sizePopup, _shapesPopup })
		{
			if (!_popupClosedAt.ContainsKey(other))
			{
				Popup tracked = other;
				_popupClosedAt[tracked] = DateTime.MinValue;
				// The popup closes itself on mouse-down, before the button's click arrives.
				System.ComponentModel.DependencyPropertyDescriptor.FromProperty(Popup.IsOpenProperty, typeof(Popup)).AddValueChanged(tracked, delegate
				{
					if (!tracked.IsOpen)
					{
						_popupClosedAt[tracked] = DateTime.UtcNow;
					}
				});
			}
			if (other != popup)
			{
				other.IsOpen = false;
			}
		}
		if (popup.IsOpen)
		{
			popup.IsOpen = false;
			return;
		}
		if ((DateTime.UtcNow - _popupClosedAt[popup]).TotalMilliseconds < 400.0)
		{
			return;
		}
		popup.Placement = PopupSide();
		popup.PlacementTarget = placementTarget;
		popup.IsOpen = true;
	}

	public void ShowToast(string message)
	{
		if (_toast == null)
		{
			_toast = new ToastWindow();
		}
		_toast.ShowMessage(message);
	}

	protected override void OnClosed(EventArgs e)
	{
		_toast?.Close();
		base.OnClosed(e);
	}
}
