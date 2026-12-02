using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace FPen
{
    public class ToolbarButton : Button
    {
        private readonly Path _iconPath;
        private readonly Border _border;
        private bool _isActive;
        private Color _activeColor = Color.FromRgb(0, 122, 255); // Default Apple Royal Blue
        private Color _hoverColor = Color.FromArgb(32, 255, 255, 255);
        private Color _inactiveIconColor = Color.FromRgb(190, 192, 205);
        private Color _hoverIconColor = Color.FromRgb(255, 255, 255);

        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                _isActive = value;
                UpdateVisualState();
            }
        }

        public ToolbarButton(Geometry iconGeometry, string tooltipText, Action onClick, Color? customActiveColor = null, Color? customHoverIcon = null, double width = 28, double height = 25, double iconSize = 13)
        {
            if (customActiveColor.HasValue)
                _activeColor = customActiveColor.Value;
            if (customHoverIcon.HasValue)
                _hoverIconColor = customHoverIcon.Value;

            Width = width;
            Height = height;
            Margin = new Thickness(1, 1, 1, 1);
            Background = Brushes.Transparent;
            BorderThickness = new Thickness(0);
            Cursor = Cursors.Hand;
            ToolTip = tooltipText;

            // Remove default WPF button template & focus styling completely
            var template = new ControlTemplate(typeof(Button));
            var factory = new FrameworkElementFactory(typeof(ContentPresenter));
            factory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            factory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            template.VisualTree = factory;
            Template = template;
            FocusVisualStyle = null;

            _border = new Border();
            _border.CornerRadius = new CornerRadius(5); // Modern crisp box
            _border.Background = Brushes.Transparent;
            _border.BorderThickness = new Thickness(0);
            _border.BorderBrush = Brushes.Transparent;

            _iconPath = new Path();
            _iconPath.Data = iconGeometry;
            _iconPath.Fill = new SolidColorBrush(_inactiveIconColor);
            _iconPath.Stretch = Stretch.Uniform;
            _iconPath.Width = iconSize;
            _iconPath.Height = iconSize;
            _iconPath.HorizontalAlignment = HorizontalAlignment.Center;
            _iconPath.VerticalAlignment = VerticalAlignment.Center;

            _border.Child = _iconPath;
            Content = _border;

            MouseEnter += (s, e) =>
            {
                if (!_isActive)
                {
                    _border.Background = new SolidColorBrush(_hoverColor);
                    _iconPath.Fill = new SolidColorBrush(_hoverIconColor);
                }
            };

            MouseLeave += (s, e) =>
            {
                if (!_isActive)
                {
                    _border.Background = Brushes.Transparent;
                    _iconPath.Fill = new SolidColorBrush(_inactiveIconColor);
                }
            };

            Click += (s, e) =>
            {
                if (onClick != null) onClick();
            };
        }

        public void SetIconGeometry(Geometry geom, string tooltip)
        {
            _iconPath.Data = geom;
            ToolTip = tooltip;
        }

        public void SetIconBrush(Brush brush)
        {
            _iconPath.Fill = brush;
        }

        private void UpdateVisualState()
        {
            if (_isActive)
            {
                // Solid full box filled with a standalone color, no circular effects
                _border.Background = new SolidColorBrush(_activeColor);
                _border.BorderThickness = new Thickness(0);
                _border.BorderBrush = Brushes.Transparent;
                _border.CornerRadius = new CornerRadius(5);
                _iconPath.Fill = Brushes.White;
                _border.Effect = null;
            }
            else
            {
                _border.Background = Brushes.Transparent;
                _border.BorderThickness = new Thickness(0);
                _border.BorderBrush = Brushes.Transparent;
                _border.CornerRadius = new CornerRadius(5);
                _iconPath.Fill = new SolidColorBrush(_inactiveIconColor);
                _border.Effect = null;
            }
        }
    }

    public class ToolbarWindow : Window
    {
        private readonly DrawingSettings _settings;
        private readonly DrawingSurfaceWindow _surface;
        private StackPanel _mainStack;
        private StackPanel _collapsibleContainer;
        private StackPanel _toolsStack;
        private Border _mainCard;
        private ToolbarButton _toggleCollapseBtn;
        private bool _isCollapsed = false;

        private Popup _colorPopup;
        private Popup _sizePopup;
        private Popup _shapesPopup;
        private Border _activeColorIndicator;
        private Border _activeSizeIndicator;
        private System.Windows.Shapes.Ellipse _sizeDot;

        // Button tracking for active state
        private readonly Dictionary<ToolMode, ToolbarButton> _toolButtons = new Dictionary<ToolMode, ToolbarButton>();
        private ToolbarButton _shapesLauncherButton;
        private ToolbarButton _boardButton;
        private ToolbarButton _eyeButton;

        public event Action SettingsRequested;

        public ToolbarWindow(DrawingSettings settings, DrawingSurfaceWindow surface)
        {
            _settings = settings;
            _surface = surface;

            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = true;
            Title = "FPen";
            Width = 66;
            SizeToContent = SizeToContent.Height;

            // Start docked comfortably at top-right of primary screen
            Left = SystemParameters.WorkArea.Left + SystemParameters.WorkArea.Width - 85;
            Top = SystemParameters.WorkArea.Top + 40;

            InitializeUI();
            UpdateActiveToolUI();
        }

        private void InitializeUI()
        {
            // Main Toolbar Card (Locked 66px width, never jumps or fluctuates)
            _mainCard = new Border();
            _mainCard.Width = 66;
            _mainCard.CornerRadius = new CornerRadius(14);
            _mainCard.Background = new SolidColorBrush(Color.FromArgb(245, 20, 20, 26)); // Deep obsidian
            _mainCard.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 60, 60, 75)); // Subtle border
            _mainCard.BorderThickness = new Thickness(1.5);
            _mainCard.Padding = new Thickness(3, 4, 3, 4);
            _mainCard.Effect = new DropShadowEffect
            {
                BlurRadius = 20,
                ShadowDepth = 4,
                Opacity = 0.55,
                Color = Colors.Black
            };

            _mainStack = new StackPanel();
            _mainCard.Child = _mainStack;

            // 1. Drag handle at top (always visible)
            var dragHandle = new Border();
            dragHandle.Height = 10;
            dragHandle.Margin = new Thickness(0, 0, 0, 2);
            dragHandle.Background = Brushes.Transparent;
            dragHandle.Cursor = Cursors.SizeAll;
            dragHandle.ToolTip = "Drag to reposition toolbar anywhere";
            dragHandle.MouseLeftButtonDown += (s, e) =>
            {
                if (e.ButtonState == MouseButtonState.Pressed)
                {
                    DragMove();
                }
            };

            var gripLine = new Border();
            gripLine.Width = 24;
            gripLine.Height = 3;
            gripLine.CornerRadius = new CornerRadius(1.5);
            gripLine.Background = new SolidColorBrush(Color.FromArgb(160, 130, 130, 145));
            gripLine.HorizontalAlignment = HorizontalAlignment.Center;
            gripLine.VerticalAlignment = VerticalAlignment.Center;
            dragHandle.Child = gripLine;
            _mainStack.Children.Add(dragHandle);

            // 2. Collapse / Expand Button (always visible at top of card)
            _toggleCollapseBtn = new ToolbarButton(IconGeometries.ChevronUp, "Collapse / Expand Toolbar (Ctrl+Alt+D)", ToggleCollapse, null, null, 58, 18, 12);
            _mainStack.Children.Add(_toggleCollapseBtn);

            // 3. Collapsible Container
            _collapsibleContainer = new StackPanel();
            _collapsibleContainer.Children.Add(CreateSeparator());

            // Core Tools Grid (2-column paired layout)
            _toolsStack = new StackPanel();
            _collapsibleContainer.Children.Add(_toolsStack);

            // Row 1: Cursor (Click-through) & Pen
            var cursorBtn = CreateToolButton(ToolMode.Cursor, IconGeometries.Cursor, "Cursor / Click-through Mode (Ctrl+Alt+C)", Color.FromRgb(0, 122, 255));
            var penBtn = CreateToolButton(ToolMode.Pen, IconGeometries.Pen, "Pen Tool (Ctrl+Alt+P)", Color.FromRgb(0, 122, 255));
            _toolsStack.Children.Add(CreatePairRow(cursorBtn, penBtn));

            // Row 2: Highlighter & Eraser
            var highBtn = CreateToolButton(ToolMode.Highlighter, IconGeometries.Highlighter, "Highlighter Tool (Ctrl+Alt+H)", Color.FromRgb(255, 149, 0));
            var eraserBtn = CreateToolButton(ToolMode.Eraser, IconGeometries.Eraser, "Eraser Tool (Ctrl+Alt+E)", Color.FromRgb(255, 45, 85));
            _toolsStack.Children.Add(CreatePairRow(highBtn, eraserBtn));

            // Row 3: Shapes Menu Launcher & Text Annotation
            _shapesLauncherButton = new ToolbarButton(IconGeometries.Shapes, "Geometric Shapes (Line, Arrow, Box, Circle)", ToggleShapesPopup, Color.FromRgb(50, 173, 230), null, 28, 25, 13);
            var textBtn = CreateToolButton(ToolMode.Text, IconGeometries.Text, "Text Annotation Note (Ctrl+Alt+T)", Color.FromRgb(52, 199, 89));
            _toolsStack.Children.Add(CreatePairRow(_shapesLauncherButton, textBtn));

            // Row 4: Numbered Step Stamp & Fading Ink
            var stepBtn = CreateToolButton(ToolMode.NumberedStep, IconGeometries.NumberedStep, "Numbered Step Stamp: ①, ②, ③...", Color.FromRgb(48, 209, 88));
            var fadeBtn = CreateToolButton(ToolMode.FadingInk, IconGeometries.Sparkle, "Fading Ink (Disappears in 1.5s - Ctrl+Alt+F)", Color.FromRgb(255, 204, 0));
            _toolsStack.Children.Add(CreatePairRow(stepBtn, fadeBtn));

            // Row 5: Laser Pointer Spotlight & Board Mode (Whiteboard/Blackboard)
            var laserBtn = CreateToolButton(ToolMode.LaserPointer, IconGeometries.Laser, "Laser Pointer Spotlight (Cursor Tracking)", Color.FromRgb(255, 45, 136));
            _boardButton = new ToolbarButton(IconGeometries.Board, "Board Mode: Screen / Whiteboard / Blackboard (Ctrl+Alt+W)", CycleBoardMode, Color.FromRgb(88, 86, 214), null, 28, 25, 13);
            _toolsStack.Children.Add(CreatePairRow(laserBtn, _boardButton));

            // Row 6: Screen Snipping & Settings
            var snipBtn = new ToolbarButton(IconGeometries.Camera, "Screen Snip to Clipboard (Ctrl+Alt+S)", () =>
            {
                if (_surface != null) _surface.StartSnipping();
            }, Color.FromRgb(0, 122, 255), null, 28, 25, 13);
            var settingsBtn = new ToolbarButton(IconGeometries.Settings, "FPen Settings & Hotkeys", () =>
            {
                if (SettingsRequested != null) SettingsRequested();
            }, null, null, 28, 25, 13);
            _toolsStack.Children.Add(CreatePairRow(snipBtn, settingsBtn));

            _collapsibleContainer.Children.Add(CreateSeparator());

            // Row 7: Color Swatch & Stroke Thickness Pickers
            var colorBtn = new Button();
            colorBtn.Width = 28;
            colorBtn.Height = 25;
            colorBtn.Margin = new Thickness(1);
            colorBtn.Background = Brushes.Transparent;
            colorBtn.BorderThickness = new Thickness(0);
            colorBtn.Cursor = Cursors.Hand;
            colorBtn.ToolTip = "Color Palette";
            colorBtn.FocusVisualStyle = null;

            _activeColorIndicator = new Border();
            _activeColorIndicator.Width = 24;
            _activeColorIndicator.Height = 20;
            _activeColorIndicator.CornerRadius = new CornerRadius(5);
            _activeColorIndicator.Background = new SolidColorBrush(_settings.CurrentColor);
            _activeColorIndicator.BorderBrush = new SolidColorBrush(Color.FromArgb(90, 255, 255, 255));
            _activeColorIndicator.BorderThickness = new Thickness(1);
            _activeColorIndicator.HorizontalAlignment = HorizontalAlignment.Center;
            _activeColorIndicator.VerticalAlignment = VerticalAlignment.Center;

            colorBtn.Content = _activeColorIndicator;
            colorBtn.Click += (s, e) => ToggleColorPopup(colorBtn);

            var sizeBtn = new Button();
            sizeBtn.Width = 28;
            sizeBtn.Height = 25;
            sizeBtn.Margin = new Thickness(1);
            sizeBtn.Background = Brushes.Transparent;
            sizeBtn.BorderThickness = new Thickness(0);
            sizeBtn.Cursor = Cursors.Hand;
            sizeBtn.ToolTip = "Pen Size / Stroke Thickness";
            sizeBtn.FocusVisualStyle = null;

            _activeSizeIndicator = new Border();
            _activeSizeIndicator.Width = 24;
            _activeSizeIndicator.Height = 20;
            _activeSizeIndicator.CornerRadius = new CornerRadius(5);
            _activeSizeIndicator.Background = new SolidColorBrush(Color.FromArgb(35, 255, 255, 255));
            _activeSizeIndicator.BorderBrush = new SolidColorBrush(Color.FromArgb(80, 255, 255, 255));
            _activeSizeIndicator.BorderThickness = new Thickness(1);

            _sizeDot = new System.Windows.Shapes.Ellipse();
            _sizeDot.Width = Math.Min(14, Math.Max(3, _settings.StrokeThickness * 1.2));
            _sizeDot.Height = _sizeDot.Width;
            _sizeDot.Fill = Brushes.White;
            _sizeDot.HorizontalAlignment = HorizontalAlignment.Center;
            _sizeDot.VerticalAlignment = VerticalAlignment.Center;
            _activeSizeIndicator.Child = _sizeDot;

            sizeBtn.Content = _activeSizeIndicator;
            sizeBtn.Click += (s, e) => ToggleSizePopup(sizeBtn);

            _collapsibleContainer.Children.Add(CreatePairRow(colorBtn, sizeBtn));

            _collapsibleContainer.Children.Add(CreateSeparator());

            // Row 8: Undo & Redo
            var undoBtn = new ToolbarButton(IconGeometries.Undo, "Undo (Ctrl+Alt+Z)", () => { if (_surface != null) _surface.Undo(); }, null, null, 28, 23, 12);
            var redoBtn = new ToolbarButton(IconGeometries.Redo, "Redo (Ctrl+Alt+Y)", () => { if (_surface != null) _surface.Redo(); }, null, null, 28, 23, 12);
            _collapsibleContainer.Children.Add(CreatePairRow(undoBtn, redoBtn));

            // Row 9: Eye (Hide/Show) & Trash (Clear All)
            _eyeButton = new ToolbarButton(IconGeometries.Eye, "Toggle Hide/Show Ink (Ctrl+Alt+V)", () =>
            {
                if (_surface != null)
                {
                    _surface.ToggleInkVisibility();
                    _eyeButton.IsActive = !_settings.IsInkVisible;
                }
            }, Color.FromRgb(255, 149, 0), null, 28, 23, 12);
            var trashBtn = new ToolbarButton(IconGeometries.Trash, "Clear All Ink (Ctrl+Alt+K)", () =>
            {
                if (_surface != null) _surface.ClearAll();
            }, Color.FromRgb(255, 59, 48), Color.FromRgb(255, 69, 58), 28, 23, 12);
            _collapsibleContainer.Children.Add(CreatePairRow(_eyeButton, trashBtn));

            _mainStack.Children.Add(_collapsibleContainer);
            Content = _mainCard;

            BuildPopups();
        }

        private ToolbarButton CreateToolButton(ToolMode mode, Geometry geom, string tooltip, Color activeColor)
        {
            var btn = new ToolbarButton(geom, tooltip, () =>
            {
                SelectTool(mode);
            }, activeColor, null, 28, 25, 13);
            _toolButtons[mode] = btn;
            return btn;
        }

        private StackPanel CreatePairRow(UIElement left, UIElement right)
        {
            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            if (left != null) row.Children.Add(left);
            if (right != null) row.Children.Add(right);
            return row;
        }

        private Border CreateSeparator()
        {
            var sep = new Border();
            sep.Height = 1;
            sep.Margin = new Thickness(4, 2, 4, 2);
            sep.Background = new SolidColorBrush(Color.FromArgb(35, 255, 255, 255));
            return sep;
        }

        public void SelectTool(ToolMode mode)
        {
            _settings.CurrentTool = mode;
            if (_surface != null) _surface.ApplySettings();
            UpdateActiveToolUI();
        }

        public void UpdateActiveToolUI()
        {
            foreach (var kvp in _toolButtons)
            {
                kvp.Value.IsActive = (kvp.Key == _settings.CurrentTool);
            }

            // Check if active tool is one of the shapes
            bool isShape = (_settings.CurrentTool == ToolMode.Line ||
                            _settings.CurrentTool == ToolMode.Arrow ||
                            _settings.CurrentTool == ToolMode.Rectangle ||
                            _settings.CurrentTool == ToolMode.Ellipse);
            _shapesLauncherButton.IsActive = isShape;

            if (_settings.CurrentTool == ToolMode.Line)
                _shapesLauncherButton.SetIconGeometry(IconGeometries.Line, "Line Tool Active (Ctrl+Alt+L)");
            else if (_settings.CurrentTool == ToolMode.Arrow)
                _shapesLauncherButton.SetIconGeometry(IconGeometries.Arrow, "Arrow Tool Active (Ctrl+Alt+A)");
            else if (_settings.CurrentTool == ToolMode.Rectangle)
                _shapesLauncherButton.SetIconGeometry(IconGeometries.Rectangle, "Rectangle Tool Active (Ctrl+Alt+R)");
            else if (_settings.CurrentTool == ToolMode.Ellipse)
                _shapesLauncherButton.SetIconGeometry(IconGeometries.Ellipse, "Ellipse Tool Active");
            else
                _shapesLauncherButton.SetIconGeometry(IconGeometries.Shapes, "Geometric Shapes (Line, Arrow, Box, Circle)");

            // Board button state
            _boardButton.IsActive = (_settings.CurrentBoard != BoardMode.Transparent);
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
            if (_surface != null) _surface.ApplySettings();
            UpdateActiveToolUI();
        }

        public void CollapseToolbar()
        {
            _isCollapsed = true;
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
                ExpandToolbar();
            else
                CollapseToolbar();
        }

        #region Popups (Color, Size, Shapes)

        private void BuildPopups()
        {
            // 1. Color Palette Popup
            _colorPopup = new Popup();
            _colorPopup.Placement = PlacementMode.Left;
            _colorPopup.StaysOpen = false;

            var colorCard = new Border();
            colorCard.Background = new SolidColorBrush(Color.FromArgb(245, 22, 22, 28));
            colorCard.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 75, 75, 90));
            colorCard.BorderThickness = new Thickness(1.5);
            colorCard.CornerRadius = new CornerRadius(12);
            colorCard.Padding = new Thickness(8);
            colorCard.Effect = new DropShadowEffect { BlurRadius = 18, ShadowDepth = 4, Opacity = 0.55 };

            var colorGrid = new UniformGrid();
            colorGrid.Columns = 2;

            foreach (var c in AppPalette.Colors)
            {
                var item = c;
                var swatch = new Button();
                swatch.Width = 30;
                swatch.Height = 30;
                swatch.Margin = new Thickness(2);
                swatch.Cursor = Cursors.Hand;
                swatch.ToolTip = item.Name;
                swatch.Background = Brushes.Transparent;
                swatch.BorderThickness = new Thickness(0);

                var swatchBox = new Border();
                swatchBox.Width = 24;
                swatchBox.Height = 24;
                swatchBox.CornerRadius = new CornerRadius(5);
                swatchBox.Background = new SolidColorBrush(item.Color);
                swatchBox.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 255, 255, 255));
                swatchBox.BorderThickness = new Thickness(1);
                swatch.Content = swatchBox;

                swatch.Click += (s, e) =>
                {
                    _settings.CurrentColor = item.Color;
                    _activeColorIndicator.Background = new SolidColorBrush(item.Color);
                    if (_surface != null) _surface.ApplySettings();
                    _colorPopup.IsOpen = false;
                };

                colorGrid.Children.Add(swatch);
            }

            colorCard.Child = colorGrid;
            _colorPopup.Child = colorCard;

            // 2. Stroke Thickness Popup
            _sizePopup = new Popup();
            _sizePopup.Placement = PlacementMode.Left;
            _sizePopup.StaysOpen = false;

            var sizeCard = new Border();
            sizeCard.Background = new SolidColorBrush(Color.FromArgb(245, 22, 22, 28));
            sizeCard.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 75, 75, 90));
            sizeCard.BorderThickness = new Thickness(1.5);
            sizeCard.CornerRadius = new CornerRadius(12);
            sizeCard.Padding = new Thickness(6);
            sizeCard.Effect = new DropShadowEffect { BlurRadius = 18, ShadowDepth = 4, Opacity = 0.55 };

            var sizeStack = new StackPanel();

            double[] sizes = new double[] { 2.5, 5.0, 10.0, 20.0 };
            string[] labels = new string[] { "Fine (2.5px)", "Medium (5px)", "Bold (10px)", "Heavy (20px)" };

            for (int i = 0; i < sizes.Length; i++)
            {
                double sz = sizes[i];
                string lbl = labels[i];

                var btn = new Button();
                btn.Height = 30;
                btn.Width = 110;
                btn.Margin = new Thickness(1);
                btn.Background = Brushes.Transparent;
                btn.BorderThickness = new Thickness(0);
                btn.Cursor = Cursors.Hand;
                btn.ToolTip = lbl;

                var sp = new StackPanel();
                sp.Orientation = Orientation.Horizontal;

                var dot = new System.Windows.Shapes.Ellipse();
                dot.Width = Math.Min(16, Math.Max(4, sz));
                dot.Height = dot.Width;
                dot.Fill = Brushes.White;
                dot.Margin = new Thickness(6, 0, 10, 0);
                dot.VerticalAlignment = VerticalAlignment.Center;
                sp.Children.Add(dot);

                var txt = new TextBlock();
                txt.Text = lbl;
                txt.Foreground = Brushes.White;
                txt.FontSize = 11;
                txt.FontWeight = FontWeights.Medium;
                txt.VerticalAlignment = VerticalAlignment.Center;
                sp.Children.Add(txt);

                btn.Content = sp;
                btn.Click += (s, e) =>
                {
                    _settings.StrokeThickness = sz;
                    _sizeDot.Width = Math.Min(14, Math.Max(3, sz * 1.2));
                    _sizeDot.Height = _sizeDot.Width;
                    if (_surface != null) _surface.ApplySettings();
                    _sizePopup.IsOpen = false;
                };

                sizeStack.Children.Add(btn);
            }

            sizeCard.Child = sizeStack;
            _sizePopup.Child = sizeCard;

            // 3. Shapes Menu Popup
            _shapesPopup = new Popup();
            _shapesPopup.Placement = PlacementMode.Left;
            _shapesPopup.StaysOpen = false;

            var shapesCard = new Border();
            shapesCard.Background = new SolidColorBrush(Color.FromArgb(245, 22, 22, 28));
            shapesCard.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 75, 75, 90));
            shapesCard.BorderThickness = new Thickness(1.5);
            shapesCard.CornerRadius = new CornerRadius(12);
            shapesCard.Padding = new Thickness(5);
            shapesCard.Effect = new DropShadowEffect { BlurRadius = 18, ShadowDepth = 4, Opacity = 0.55 };

            var shapesStack = new StackPanel();

            var lineBtn = new ToolbarButton(IconGeometries.Line, "Line Tool (Ctrl+Alt+L)", () =>
            {
                SelectTool(ToolMode.Line);
                _shapesPopup.IsOpen = false;
            }, Color.FromRgb(50, 173, 230), null, 32, 28, 14);

            var arrowBtn = new ToolbarButton(IconGeometries.Arrow, "Arrow Tool (Ctrl+Alt+A)", () =>
            {
                SelectTool(ToolMode.Arrow);
                _shapesPopup.IsOpen = false;
            }, Color.FromRgb(50, 173, 230), null, 32, 28, 14);

            var rectBtn = new ToolbarButton(IconGeometries.Rectangle, "Rectangle Tool (Ctrl+Alt+R)", () =>
            {
                SelectTool(ToolMode.Rectangle);
                _shapesPopup.IsOpen = false;
            }, Color.FromRgb(50, 173, 230), null, 32, 28, 14);

            var ellipseBtn = new ToolbarButton(IconGeometries.Ellipse, "Ellipse Tool", () =>
            {
                SelectTool(ToolMode.Ellipse);
                _shapesPopup.IsOpen = false;
            }, Color.FromRgb(50, 173, 230), null, 32, 28, 14);

            shapesStack.Children.Add(lineBtn);
            shapesStack.Children.Add(arrowBtn);
            shapesStack.Children.Add(rectBtn);
            shapesStack.Children.Add(ellipseBtn);

            shapesCard.Child = shapesStack;
            _shapesPopup.Child = shapesCard;
        }

        private void ToggleColorPopup(UIElement placementTarget)
        {
            _colorPopup.PlacementTarget = placementTarget;
            _colorPopup.IsOpen = !_colorPopup.IsOpen;
        }

        private void ToggleSizePopup(UIElement placementTarget)
        {
            _sizePopup.PlacementTarget = placementTarget;
            _sizePopup.IsOpen = !_sizePopup.IsOpen;
        }

        private void ToggleShapesPopup()
        {
            _shapesPopup.PlacementTarget = _shapesLauncherButton;
            _shapesPopup.IsOpen = !_shapesPopup.IsOpen;
        }

        #endregion

        public void ShowToast(string message)
        {
            // Intentionally silent - zero intrusive toast popups
        }
    }
}
