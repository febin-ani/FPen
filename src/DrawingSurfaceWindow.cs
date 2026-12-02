using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using ShapePath = System.Windows.Shapes.Path;

namespace FPen
{
    public interface IHistoryAction
    {
        void Undo(DrawingSurfaceWindow surface);
        void Redo(DrawingSurfaceWindow surface);
    }

    public class StrokeAddedAction : IHistoryAction
    {
        private readonly Stroke _stroke;
        public StrokeAddedAction(Stroke stroke) { _stroke = stroke; }
        public void Undo(DrawingSurfaceWindow surface) { surface.InkCanvas.Strokes.Remove(_stroke); }
        public void Redo(DrawingSurfaceWindow surface) { surface.InkCanvas.Strokes.Add(_stroke); }
    }

    public class ElementAddedAction : IHistoryAction
    {
        private readonly UIElement _element;
        public ElementAddedAction(UIElement element) { _element = element; }
        public void Undo(DrawingSurfaceWindow surface) { surface.ShapesCanvas.Children.Remove(_element); }
        public void Redo(DrawingSurfaceWindow surface) { surface.ShapesCanvas.Children.Add(_element); }
    }

    public class StrokeErasedAction : IHistoryAction
    {
        private readonly Stroke _stroke;
        public StrokeErasedAction(Stroke stroke) { _stroke = stroke; }
        public void Undo(DrawingSurfaceWindow surface) { surface.InkCanvas.Strokes.Add(_stroke); }
        public void Redo(DrawingSurfaceWindow surface) { surface.InkCanvas.Strokes.Remove(_stroke); }
    }

    public class ElementErasedAction : IHistoryAction
    {
        private readonly UIElement _element;
        public ElementErasedAction(UIElement element) { _element = element; }
        public void Undo(DrawingSurfaceWindow surface) { surface.ShapesCanvas.Children.Add(_element); }
        public void Redo(DrawingSurfaceWindow surface) { surface.ShapesCanvas.Children.Remove(_element); }
    }

    public class ClearAllAction : IHistoryAction
    {
        private readonly StrokeCollection _strokes;
        private readonly List<UIElement> _elements;

        public ClearAllAction(StrokeCollection strokes, List<UIElement> elements)
        {
            _strokes = new StrokeCollection(strokes);
            _elements = new List<UIElement>(elements);
        }

        public void Undo(DrawingSurfaceWindow surface)
        {
            surface.InkCanvas.Strokes.Add(_strokes);
            foreach (var el in _elements)
            {
                surface.ShapesCanvas.Children.Add(el);
            }
        }

        public void Redo(DrawingSurfaceWindow surface)
        {
            surface.InkCanvas.Strokes.Clear();
            surface.ShapesCanvas.Children.Clear();
        }
    }

    public class FadingItem
    {
        public Stroke Stroke { get; set; }
        public UIElement Element { get; set; }
        public DateTime CreatedAt { get; set; }
        public double DurationMs { get; set; }
    }

    public class DrawingSurfaceWindow : Window
    {
        private IntPtr _hwnd;
        private readonly DrawingSettings _settings;
        private Grid _rootGrid;
        private System.Windows.Shapes.Rectangle _boardRect;
        private InkCanvas _inkCanvas;
        private Canvas _shapesCanvas;
        private Canvas _snipCanvas;
        private Grid _laserPointerGrid;
        private System.Windows.Shapes.Ellipse _laserCore;
        private System.Windows.Shapes.Ellipse _laserHalo;

        // Shape drawing state
        private bool _isDrawingShape = false;
        private Point _shapeStartPoint;
        private Shape _previewShape;

        // History
        private readonly Stack<IHistoryAction> _undoStack = new Stack<IHistoryAction>();
        private readonly Stack<IHistoryAction> _redoStack = new Stack<IHistoryAction>();

        // Fading ink
        private readonly List<FadingItem> _fadingItems = new List<FadingItem>();
        private DispatcherTimer _fadingTimer;

        // Snipping
        private bool _isSnipping = false;
        private Point _snipStart;
        private System.Windows.Shapes.Rectangle _snipRect;
        private Border _snipBadge;
        private TextBlock _snipText;

        public InkCanvas InkCanvas { get { return _inkCanvas; } }
        public Canvas ShapesCanvas { get { return _shapesCanvas; } }

        public event Action<string> NotificationRequested;

        public DrawingSurfaceWindow(DrawingSettings settings)
        {
            _settings = settings;

            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            Title = "FPen Surface";

            // Multi-monitor virtual bounds using DPI-aware SystemParameters
            Left = SystemParameters.VirtualScreenLeft;
            Top = SystemParameters.VirtualScreenTop;
            Width = SystemParameters.VirtualScreenWidth;
            Height = SystemParameters.VirtualScreenHeight;

            _hwnd = new WindowInteropHelper(this).EnsureHandle();

            InitializeUI();
            InitializeFadingTimer();

            Loaded += OnLoaded;
        }

        private void InitializeUI()
        {
            _rootGrid = new Grid();
            _rootGrid.Background = Brushes.Transparent;

            // 1. Board background (Whiteboard / Blackboard)
            _boardRect = new System.Windows.Shapes.Rectangle();
            _boardRect.Visibility = Visibility.Collapsed;
            _rootGrid.Children.Add(_boardRect);

            // 2. InkCanvas for Pen / Highlighter / Eraser
            _inkCanvas = new InkCanvas();
            _inkCanvas.Background = Brushes.Transparent;
            _inkCanvas.EditingMode = InkCanvasEditingMode.None;
            _inkCanvas.StrokeCollected += OnStrokeCollected;
            _inkCanvas.StrokeErased += OnStrokeErased;
            _inkCanvas.StrokeErasing += OnStrokeErasing;
            _inkCanvas.PreviewMouseDown += OnInkCanvasPreviewMouseDown;
            _inkCanvas.PreviewMouseMove += OnInkCanvasPreviewMouseMove;
            _rootGrid.Children.Add(_inkCanvas);

            // 3. Shapes and text canvas
            _shapesCanvas = new Canvas();
            _shapesCanvas.Background = Brushes.Transparent;
            _shapesCanvas.MouseDown += OnShapesCanvasMouseDown;
            _shapesCanvas.MouseMove += OnShapesCanvasMouseMove;
            _shapesCanvas.MouseUp += OnShapesCanvasMouseUp;
            _rootGrid.Children.Add(_shapesCanvas);

            // 4. Laser Pointer
            _laserPointerGrid = new Grid();
            _laserPointerGrid.Width = 32;
            _laserPointerGrid.Height = 32;
            _laserPointerGrid.IsHitTestVisible = false;
            _laserPointerGrid.Visibility = Visibility.Collapsed;

            _laserHalo = new System.Windows.Shapes.Ellipse();
            _laserHalo.Width = 32;
            _laserHalo.Height = 32;
            _laserHalo.Fill = new SolidColorBrush(Color.FromArgb(90, 255, 45, 85));

            _laserCore = new System.Windows.Shapes.Ellipse();
            _laserCore.Width = 10;
            _laserCore.Height = 10;
            _laserCore.Fill = new SolidColorBrush(Color.FromRgb(255, 45, 85));
            _laserCore.HorizontalAlignment = HorizontalAlignment.Center;
            _laserCore.VerticalAlignment = VerticalAlignment.Center;

            _laserPointerGrid.Children.Add(_laserHalo);
            _laserPointerGrid.Children.Add(_laserCore);

            Canvas.SetLeft(_laserPointerGrid, -100);
            Canvas.SetTop(_laserPointerGrid, -100);
            _shapesCanvas.Children.Add(_laserPointerGrid);

            // 5. Snipping overlay canvas
            _snipCanvas = new Canvas();
            _snipCanvas.Background = new SolidColorBrush(Color.FromArgb(90, 0, 0, 0));
            _snipCanvas.Visibility = Visibility.Collapsed;
            _snipCanvas.MouseDown += OnSnipMouseDown;
            _snipCanvas.MouseMove += OnSnipMouseMove;
            _snipCanvas.MouseUp += OnSnipMouseUp;

            _snipRect = new System.Windows.Shapes.Rectangle();
            _snipRect.Stroke = Brushes.DeepSkyBlue;
            _snipRect.StrokeThickness = 2;
            _snipRect.StrokeDashArray = new DoubleCollection(new double[] { 3, 2 });
            _snipRect.Fill = new SolidColorBrush(Color.FromArgb(25, 0, 122, 255));
            _snipRect.Visibility = Visibility.Collapsed;
            _snipCanvas.Children.Add(_snipRect);

            _snipBadge = new Border();
            _snipBadge.Background = new SolidColorBrush(Color.FromArgb(200, 20, 20, 25));
            _snipBadge.CornerRadius = new CornerRadius(4);
            _snipBadge.Padding = new Thickness(6, 2, 6, 2);
            _snipBadge.Visibility = Visibility.Collapsed;
            _snipText = new TextBlock();
            _snipText.Foreground = Brushes.White;
            _snipText.FontSize = 11;
            _snipBadge.Child = _snipText;
            _snipCanvas.Children.Add(_snipBadge);

            _rootGrid.Children.Add(_snipCanvas);

            Content = _rootGrid;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _hwnd = new WindowInteropHelper(this).Handle;
            ApplySettings();
        }

        private void InitializeFadingTimer()
        {
            _fadingTimer = new DispatcherTimer();
            _fadingTimer.Interval = TimeSpan.FromMilliseconds(40);
            _fadingTimer.Tick += (s, ev) =>
            {
                if (_fadingItems.Count == 0) return;

                var now = DateTime.UtcNow;
                for (int i = _fadingItems.Count - 1; i >= 0; i--)
                {
                    var item = _fadingItems[i];
                    double elapsed = (now - item.CreatedAt).TotalMilliseconds;
                    double progress = elapsed / item.DurationMs;

                    if (progress >= 1.0)
                    {
                        if (item.Stroke != null && _inkCanvas.Strokes.Contains(item.Stroke))
                        {
                            _inkCanvas.Strokes.Remove(item.Stroke);
                        }
                        if (item.Element != null && _shapesCanvas.Children.Contains(item.Element))
                        {
                            _shapesCanvas.Children.Remove(item.Element);
                        }
                        _fadingItems.RemoveAt(i);
                    }
                    else
                    {
                        double opacity = 1.0 - progress;
                        if (item.Element != null)
                        {
                            item.Element.Opacity = opacity;
                        }
                        if (item.Stroke != null)
                        {
                            byte a = (byte)(255 * opacity);
                            var da = item.Stroke.DrawingAttributes.Clone();
                            var c = da.Color;
                            da.Color = Color.FromArgb(a, c.R, c.G, c.B);
                            item.Stroke.DrawingAttributes = da;
                        }
                    }
                }
            };
            _fadingTimer.Start();
        }

        public void ApplySettings()
        {
            if (_hwnd == IntPtr.Zero)
                _hwnd = new WindowInteropHelper(this).EnsureHandle();

            // Visibility of ink layers
            _inkCanvas.Visibility = _settings.IsInkVisible ? Visibility.Visible : Visibility.Hidden;
            _shapesCanvas.Visibility = _settings.IsInkVisible ? Visibility.Visible : Visibility.Hidden;

            // Board Mode
            switch (_settings.CurrentBoard)
            {
                case BoardMode.Transparent:
                    _boardRect.Visibility = Visibility.Collapsed;
                    break;
                case BoardMode.Whiteboard:
                    _boardRect.Visibility = Visibility.Visible;
                    _boardRect.Fill = new SolidColorBrush(Color.FromRgb(252, 252, 253));
                    break;
                case BoardMode.Blackboard:
                    _boardRect.Visibility = Visibility.Visible;
                    _boardRect.Fill = new SolidColorBrush(Color.FromRgb(28, 30, 34));
                    break;
            }

            // Laser Pointer visibility
            bool isLaser = (_settings.CurrentTool == ToolMode.LaserPointer);
            _laserPointerGrid.Visibility = isLaser ? Visibility.Visible : Visibility.Collapsed;
            if (isLaser)
            {
                _laserHalo.Fill = new SolidColorBrush(Color.FromArgb(90, _settings.CurrentColor.R, _settings.CurrentColor.G, _settings.CurrentColor.B));
                _laserCore.Fill = new SolidColorBrush(_settings.CurrentColor);
            }

            // Snipping mode check
            if (_isSnipping)
            {
                _snipCanvas.Visibility = Visibility.Visible;
                NativeMethods.SetClickThrough(_hwnd, false);
                return;
            }
            else
            {
                _snipCanvas.Visibility = Visibility.Collapsed;
            }

            // Invisible 1-alpha brush captures DWM mouse clicks on transparent WPF layered windows
            var hitBrush = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));

            // Click-through vs drawing capture
            if (_settings.CurrentTool == ToolMode.Cursor && _settings.CurrentBoard == BoardMode.Transparent)
            {
                _inkCanvas.EditingMode = InkCanvasEditingMode.None;
                _inkCanvas.IsHitTestVisible = false;
                _shapesCanvas.IsHitTestVisible = false;
                Background = Brushes.Transparent;
                _rootGrid.Background = Brushes.Transparent;
                _inkCanvas.Background = Brushes.Transparent;
                _shapesCanvas.Background = Brushes.Transparent;
                NativeMethods.SetClickThrough(_hwnd, true);
                Cursor = Cursors.Arrow;
                return;
            }

            // Non-cursor mode: capture clicks across screen
            NativeMethods.SetClickThrough(_hwnd, false);
            Background = hitBrush;
            _rootGrid.Background = hitBrush;

            // Configure drawing attributes
            var da = new DrawingAttributes();
            da.Color = _settings.CurrentColor;
            da.Width = _settings.StrokeThickness;
            da.Height = _settings.StrokeThickness;
            da.FitToCurve = true;
            da.StylusTip = StylusTip.Ellipse;

            switch (_settings.CurrentTool)
            {
                case ToolMode.Pen:
                    _shapesCanvas.IsHitTestVisible = false;
                    _inkCanvas.IsHitTestVisible = true;
                    _inkCanvas.Background = hitBrush;
                    _shapesCanvas.Background = Brushes.Transparent;
                    da.IsHighlighter = false;
                    _inkCanvas.DefaultDrawingAttributes = da;
                    _inkCanvas.EditingMode = InkCanvasEditingMode.Ink;
                    Cursor = Cursors.Pen;
                    break;
                case ToolMode.Highlighter:
                    _shapesCanvas.IsHitTestVisible = false;
                    _inkCanvas.IsHitTestVisible = true;
                    _inkCanvas.Background = hitBrush;
                    _shapesCanvas.Background = Brushes.Transparent;
                    da.IsHighlighter = true;
                    da.Width = Math.Max(12, _settings.StrokeThickness * 2.5);
                    da.Height = Math.Max(12, _settings.StrokeThickness * 2.5);
                    var hlColor = Color.FromArgb(120, _settings.CurrentColor.R, _settings.CurrentColor.G, _settings.CurrentColor.B);
                    da.Color = hlColor;
                    _inkCanvas.DefaultDrawingAttributes = da;
                    _inkCanvas.EditingMode = InkCanvasEditingMode.Ink;
                    Cursor = Cursors.Pen;
                    break;
                case ToolMode.FadingInk:
                    _shapesCanvas.IsHitTestVisible = false;
                    _inkCanvas.IsHitTestVisible = true;
                    _inkCanvas.Background = hitBrush;
                    _shapesCanvas.Background = Brushes.Transparent;
                    da.IsHighlighter = false;
                    _inkCanvas.DefaultDrawingAttributes = da;
                    _inkCanvas.EditingMode = InkCanvasEditingMode.Ink;
                    Cursor = Cursors.Pen;
                    break;
                case ToolMode.Eraser:
                    _shapesCanvas.IsHitTestVisible = false;
                    _inkCanvas.IsHitTestVisible = true;
                    _inkCanvas.Background = hitBrush;
                    _shapesCanvas.Background = Brushes.Transparent;
                    _inkCanvas.EditingMode = InkCanvasEditingMode.EraseByStroke;
                    _inkCanvas.EraserShape = new RectangleStylusShape(Math.Max(22, _settings.StrokeThickness * 2), Math.Max(22, _settings.StrokeThickness * 2));
                    Cursor = Cursors.Cross;
                    break;
                case ToolMode.Line:
                case ToolMode.Arrow:
                case ToolMode.Rectangle:
                case ToolMode.Ellipse:
                case ToolMode.Text:
                case ToolMode.NumberedStep:
                    _shapesCanvas.IsHitTestVisible = true;
                    _inkCanvas.IsHitTestVisible = false;
                    _shapesCanvas.Background = hitBrush;
                    _inkCanvas.Background = Brushes.Transparent;
                    _inkCanvas.EditingMode = InkCanvasEditingMode.None;
                    Cursor = Cursors.Cross;
                    break;
                case ToolMode.LaserPointer:
                    _shapesCanvas.IsHitTestVisible = true;
                    _inkCanvas.IsHitTestVisible = false;
                    _shapesCanvas.Background = hitBrush;
                    _inkCanvas.Background = Brushes.Transparent;
                    _inkCanvas.EditingMode = InkCanvasEditingMode.None;
                    Cursor = Cursors.Cross;
                    break;
                default:
                    _shapesCanvas.IsHitTestVisible = false;
                    _inkCanvas.IsHitTestVisible = false;
                    _inkCanvas.EditingMode = InkCanvasEditingMode.None;
                    Cursor = Cursors.Arrow;
                    break;
            }
        }

        private static StylusPointCollection SmoothStylusPoints(StylusPointCollection points)
        {
            if (points == null || points.Count < 3)
                return points;

            // 1. Minimum distance filter: removes micro-stutter and dense noise (< 3.2 DIPs)
            var filtered = new List<StylusPoint>();
            filtered.Add(points[0]);
            for (int i = 1; i < points.Count - 1; i++)
            {
                var prev = filtered[filtered.Count - 1];
                var cur = points[i];
                double dx = cur.X - prev.X;
                double dy = cur.Y - prev.Y;
                if ((dx * dx + dy * dy) >= 10.0) // ~3.2 DIPs threshold
                {
                    filtered.Add(cur);
                }
            }
            filtered.Add(points[points.Count - 1]);

            if (filtered.Count < 3)
                return points;

            // 2. Enhanced multi-pass binomial Gaussian smoothing (2 iterations)
            // Gently rounds out jerky corners and turns discrete mouse steps into flowing, organic curves
            List<StylusPoint> currentList = filtered;

            for (int pass = 0; pass < 2; pass++)
            {
                var nextList = new List<StylusPoint>(currentList.Count);
                nextList.Add(currentList[0]);

                for (int i = 1; i < currentList.Count - 1; i++)
                {
                    var pPrev = currentList[i - 1];
                    var pCur = currentList[i];
                    var pNext = currentList[i + 1];

                    // Weighted binomial kernel [0.25, 0.50, 0.25]
                    double nx = 0.25 * pPrev.X + 0.50 * pCur.X + 0.25 * pNext.X;
                    double ny = 0.25 * pPrev.Y + 0.50 * pCur.Y + 0.25 * pNext.Y;
                    float np = (float)(0.25 * pPrev.PressureFactor + 0.50 * pCur.PressureFactor + 0.25 * pNext.PressureFactor);

                    nextList.Add(new StylusPoint(nx, ny, np));
                }

                nextList.Add(currentList[currentList.Count - 1]);
                currentList = nextList;
            }

            return new StylusPointCollection(currentList);
        }

        private void OnStrokeCollected(object sender, InkCanvasStrokeCollectedEventArgs e)
        {
            if (e.Stroke != null && e.Stroke.StylusPoints.Count > 3)
            {
                e.Stroke.StylusPoints = SmoothStylusPoints(e.Stroke.StylusPoints);
            }

            if (_settings.CurrentTool == ToolMode.FadingInk)
            {
                _fadingItems.Add(new FadingItem
                {
                    Stroke = e.Stroke,
                    CreatedAt = DateTime.UtcNow,
                    DurationMs = 1500
                });
            }
            else
            {
                _undoStack.Push(new StrokeAddedAction(e.Stroke));
                _redoStack.Clear();
            }
        }

        private void OnStrokeErased(object sender, RoutedEventArgs e)
        {
            // Erased strokes notification if needed
        }

        private void OnStrokeErasing(object sender, InkCanvasStrokeErasingEventArgs e)
        {
            if (e.Stroke != null)
            {
                _undoStack.Push(new StrokeErasedAction(e.Stroke));
                _redoStack.Clear();
            }
        }

        private void OnInkCanvasPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_settings.CurrentTool == ToolMode.Eraser && e.LeftButton == MouseButtonState.Pressed)
            {
                Point pt = e.GetPosition(_shapesCanvas);
                EraseShapeAt(pt);
            }
        }

        private void OnInkCanvasPreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (_settings.CurrentTool == ToolMode.Eraser && e.LeftButton == MouseButtonState.Pressed)
            {
                Point pt = e.GetPosition(_shapesCanvas);
                EraseShapeAt(pt);
            }
        }

        #region Shape Drawing & Text

        private void OnShapesCanvasMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            Point pt = e.GetPosition(_shapesCanvas);

            switch (_settings.CurrentTool)
            {
                case ToolMode.Line:
                case ToolMode.Arrow:
                case ToolMode.Rectangle:
                case ToolMode.Ellipse:
                    _isDrawingShape = true;
                    _shapeStartPoint = pt;
                    CreatePreviewShape(pt);
                    _shapesCanvas.CaptureMouse();
                    break;

                case ToolMode.NumberedStep:
                    PlaceNumberedBadge(pt);
                    break;

                case ToolMode.Text:
                    PlaceTextBox(pt);
                    break;

                case ToolMode.Eraser:
                    EraseShapeAt(pt);
                    break;
            }
        }

        private void OnShapesCanvasMouseMove(object sender, MouseEventArgs e)
        {
            Point pt = e.GetPosition(_shapesCanvas);

            // Laser pointer tracking
            if (_settings.CurrentTool == ToolMode.LaserPointer)
            {
                Canvas.SetLeft(_laserPointerGrid, pt.X - 16);
                Canvas.SetTop(_laserPointerGrid, pt.Y - 16);
            }

            if (!_isDrawingShape || _previewShape == null) return;

            bool shiftPressed = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift;
            UpdatePreviewShape(_shapeStartPoint, pt, shiftPressed);
        }

        private void OnShapesCanvasMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDrawingShape) return;
            _isDrawingShape = false;
            _shapesCanvas.ReleaseMouseCapture();

            if (_previewShape != null)
            {
                var finalShape = _previewShape;
                _previewShape = null;

                _undoStack.Push(new ElementAddedAction(finalShape));
                _redoStack.Clear();
            }
        }

        private void CreatePreviewShape(Point start)
        {
            Brush strokeBrush = new SolidColorBrush(_settings.CurrentColor);
            double thickness = _settings.StrokeThickness;

            switch (_settings.CurrentTool)
            {
                case ToolMode.Line:
                    var line = new System.Windows.Shapes.Line();
                    line.Stroke = strokeBrush;
                    line.StrokeThickness = thickness;
                    line.StrokeStartLineCap = PenLineCap.Round;
                    line.StrokeEndLineCap = PenLineCap.Round;
                    line.X1 = start.X; line.Y1 = start.Y;
                    line.X2 = start.X; line.Y2 = start.Y;
                    _previewShape = line;
                    break;

                case ToolMode.Arrow:
                    var arrowPath = new ShapePath();
                    arrowPath.Stroke = strokeBrush;
                    arrowPath.Fill = strokeBrush;
                    arrowPath.StrokeThickness = thickness;
                    arrowPath.StrokeStartLineCap = PenLineCap.Round;
                    arrowPath.StrokeEndLineCap = PenLineCap.Round;
                    _previewShape = arrowPath;
                    break;

                case ToolMode.Rectangle:
                    var rect = new System.Windows.Shapes.Rectangle();
                    rect.Stroke = strokeBrush;
                    rect.StrokeThickness = thickness;
                    rect.RadiusX = 4;
                    rect.RadiusY = 4;
                    Canvas.SetLeft(rect, start.X);
                    Canvas.SetTop(rect, start.Y);
                    _previewShape = rect;
                    break;

                case ToolMode.Ellipse:
                    var ellipse = new System.Windows.Shapes.Ellipse();
                    ellipse.Stroke = strokeBrush;
                    ellipse.StrokeThickness = thickness;
                    Canvas.SetLeft(ellipse, start.X);
                    Canvas.SetTop(ellipse, start.Y);
                    _previewShape = ellipse;
                    break;
            }

            if (_previewShape != null)
            {
                _shapesCanvas.Children.Add(_previewShape);
            }
        }

        private void UpdatePreviewShape(Point start, Point current, bool snap)
        {
            if (_previewShape == null) return;

            if (snap)
            {
                double dx = current.X - start.X;
                double dy = current.Y - start.Y;
                if (_previewShape is System.Windows.Shapes.Line || _previewShape is ShapePath)
                {
                    double angle = Math.Atan2(dy, dx) * 180 / Math.PI;
                    double snappedAngle = Math.Round(angle / 45.0) * 45.0;
                    double rad = snappedAngle * Math.PI / 180.0;
                    double dist = Math.Sqrt(dx * dx + dy * dy);
                    current = new Point(start.X + dist * Math.Cos(rad), start.Y + dist * Math.Sin(rad));
                }
                else
                {
                    double maxSide = Math.Max(Math.Abs(dx), Math.Abs(dy));
                    current = new Point(start.X + (dx >= 0 ? maxSide : -maxSide), start.Y + (dy >= 0 ? maxSide : -maxSide));
                }
            }

            if (_previewShape is System.Windows.Shapes.Line)
            {
                var line = (System.Windows.Shapes.Line)_previewShape;
                line.X2 = current.X;
                line.Y2 = current.Y;
            }
            else if (_previewShape is ShapePath)
            {
                // Arrow
                var path = (ShapePath)_previewShape;
                path.Data = BuildArrowGeometry(start, current, _settings.StrokeThickness);
            }
            else if (_previewShape is System.Windows.Shapes.Rectangle)
            {
                var rect = (System.Windows.Shapes.Rectangle)_previewShape;
                double x = Math.Min(start.X, current.X);
                double y = Math.Min(start.Y, current.Y);
                double w = Math.Abs(current.X - start.X);
                double h = Math.Abs(current.Y - start.Y);
                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, y);
                rect.Width = Math.Max(1, w);
                rect.Height = Math.Max(1, h);
            }
            else if (_previewShape is System.Windows.Shapes.Ellipse)
            {
                var ell = (System.Windows.Shapes.Ellipse)_previewShape;
                double x = Math.Min(start.X, current.X);
                double y = Math.Min(start.Y, current.Y);
                double w = Math.Abs(current.X - start.X);
                double h = Math.Abs(current.Y - start.Y);
                Canvas.SetLeft(ell, x);
                Canvas.SetTop(ell, y);
                ell.Width = Math.Max(1, w);
                ell.Height = Math.Max(1, h);
            }
        }

        private Geometry BuildArrowGeometry(Point start, Point end, double thickness)
        {
            var geom = new PathGeometry();
            var lineFig = new PathFigure();
            lineFig.StartPoint = start;
            lineFig.Segments.Add(new LineSegment(end, true));
            geom.Figures.Add(lineFig);

            // Arrowhead tip calculation
            double arrowLength = Math.Max(14, thickness * 4.5);
            double arrowAngle = 26.0 * Math.PI / 180.0;
            double lineAngle = Math.Atan2(end.Y - start.Y, end.X - start.X);

            Point p1 = new Point(
                end.X - arrowLength * Math.Cos(lineAngle - arrowAngle),
                end.Y - arrowLength * Math.Sin(lineAngle - arrowAngle)
            );
            Point p2 = new Point(
                end.X - arrowLength * Math.Cos(lineAngle + arrowAngle),
                end.Y - arrowLength * Math.Sin(lineAngle + arrowAngle)
            );

            var headFig = new PathFigure();
            headFig.StartPoint = end;
            headFig.Segments.Add(new LineSegment(p1, true));
            headFig.Segments.Add(new LineSegment(p2, true));
            headFig.IsClosed = true;
            headFig.IsFilled = true;
            geom.Figures.Add(headFig);

            return geom;
        }

        private void PlaceNumberedBadge(Point pt)
        {
            int number = _settings.NextStepNumber++;
            double size = 32;

            var grid = new Grid();
            grid.Width = size;
            grid.Height = size;

            var circle = new System.Windows.Shapes.Ellipse();
            circle.Fill = new SolidColorBrush(_settings.CurrentColor);
            circle.Effect = new DropShadowEffect
            {
                BlurRadius = 8,
                ShadowDepth = 2,
                Opacity = 0.4,
                Color = Colors.Black
            };
            grid.Children.Add(circle);

            var text = new TextBlock();
            text.Text = number.ToString();
            text.FontWeight = FontWeights.Bold;
            text.FontSize = 16;
            text.Foreground = Brushes.White;
            text.HorizontalAlignment = HorizontalAlignment.Center;
            text.VerticalAlignment = VerticalAlignment.Center;
            grid.Children.Add(text);

            Canvas.SetLeft(grid, pt.X - size / 2);
            Canvas.SetTop(grid, pt.Y - size / 2);

            _shapesCanvas.Children.Add(grid);
            _undoStack.Push(new ElementAddedAction(grid));
            _redoStack.Clear();
        }

        private void PlaceTextBox(Point pt)
        {
            var border = new Border();
            border.Background = new SolidColorBrush(Color.FromArgb(190, 20, 20, 24));
            border.BorderBrush = new SolidColorBrush(_settings.CurrentColor);
            border.BorderThickness = new Thickness(1.5);
            border.CornerRadius = new CornerRadius(6);
            border.Padding = new Thickness(8, 4, 8, 4);

            var tb = new TextBox();
            tb.Background = Brushes.Transparent;
            tb.BorderThickness = new Thickness(0);
            tb.Foreground = new SolidColorBrush(_settings.CurrentColor);
            tb.FontSize = Math.Max(14, _settings.StrokeThickness * 4.0);
            tb.FontWeight = FontWeights.SemiBold;
            tb.Text = "Text Note";
            tb.SelectAll();
            tb.MinWidth = 80;

            border.Child = tb;
            Canvas.SetLeft(border, pt.X);
            Canvas.SetTop(border, pt.Y);

            // Allow dragging text box after creation
            border.MouseLeftButtonDown += (s, e) =>
            {
                if (e.ClickCount == 1 && !tb.IsKeyboardFocused)
                {
                    // Drag logic
                }
            };

            tb.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Shift) == 0)
                {
                    Keyboard.ClearFocus();
                    e.Handled = true;
                }
            };

            _shapesCanvas.Children.Add(border);
            _undoStack.Push(new ElementAddedAction(border));
            _redoStack.Clear();

            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                tb.Focus();
            }));
        }

        private void EraseShapeAt(Point pt)
        {
            const double tolerance = 18.0;
            for (int i = _shapesCanvas.Children.Count - 1; i >= 0; i--)
            {
                var child = _shapesCanvas.Children[i] as FrameworkElement;
                if (child == null || child == _laserPointerGrid) continue;

                bool hit = false;

                if (child is System.Windows.Shapes.Line)
                {
                    var line = (System.Windows.Shapes.Line)child;
                    hit = DistancePointToSegment(pt, new Point(line.X1, line.Y1), new Point(line.X2, line.Y2)) <= (line.StrokeThickness / 2.0 + tolerance);
                }
                else if (child is ShapePath)
                {
                    var path = (ShapePath)child;
                    if (path.Data != null)
                    {
                        var bounds = path.Data.Bounds;
                        bounds.Inflate(tolerance, tolerance);
                        hit = bounds.Contains(pt);
                    }
                }
                else
                {
                    double left = Canvas.GetLeft(child);
                    double top = Canvas.GetTop(child);
                    if (double.IsNaN(left)) left = 0;
                    if (double.IsNaN(top)) top = 0;

                    double width = child.ActualWidth > 0 ? child.ActualWidth : child.Width;
                    double height = child.ActualHeight > 0 ? child.ActualHeight : child.Height;
                    if (double.IsNaN(width) || width <= 0) width = 32;
                    if (double.IsNaN(height) || height <= 0) height = 32;

                    var rect = new Rect(left - tolerance, top - tolerance, width + tolerance * 2, height + tolerance * 2);
                    hit = rect.Contains(pt);
                }

                if (hit)
                {
                    _shapesCanvas.Children.RemoveAt(i);
                    _undoStack.Push(new ElementErasedAction(child));
                    _redoStack.Clear();
                    break;
                }
            }
        }

        private static double DistancePointToSegment(Point p, Point a, Point b)
        {
            double l2 = (b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y);
            if (l2 == 0) return (p - a).Length;
            double t = Math.Max(0, Math.Min(1, ((p.X - a.X) * (b.X - a.X) + (p.Y - a.Y) * (b.Y - a.Y)) / l2));
            Point projection = new Point(a.X + t * (b.X - a.X), a.Y + t * (b.Y - a.Y));
            return (p - projection).Length;
        }

        #endregion

        #region Screen Snipping

        public void StartSnipping()
        {
            _isSnipping = true;
            ApplySettings();
        }

        private void OnSnipMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            _snipStart = e.GetPosition(_snipCanvas);
            _snipRect.Visibility = Visibility.Visible;
            _snipBadge.Visibility = Visibility.Visible;
            Canvas.SetLeft(_snipRect, _snipStart.X);
            Canvas.SetTop(_snipRect, _snipStart.Y);
            _snipRect.Width = 0;
            _snipRect.Height = 0;
            _snipCanvas.CaptureMouse();
        }

        private void OnSnipMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isSnipping || _snipCanvas.IsMouseCaptured == false) return;
            Point cur = e.GetPosition(_snipCanvas);

            double x = Math.Min(_snipStart.X, cur.X);
            double y = Math.Min(_snipStart.Y, cur.Y);
            double w = Math.Abs(cur.X - _snipStart.X);
            double h = Math.Abs(cur.Y - _snipStart.Y);

            Canvas.SetLeft(_snipRect, x);
            Canvas.SetTop(_snipRect, y);
            _snipRect.Width = w;
            _snipRect.Height = h;

            Canvas.SetLeft(_snipBadge, x);
            Canvas.SetTop(_snipBadge, Math.Max(0, y - 24));
            _snipText.Text = string.Format("{0} x {1}", (int)w, (int)h);
        }

        private void OnSnipMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isSnipping || _snipCanvas.IsMouseCaptured == false) return;
            _snipCanvas.ReleaseMouseCapture();
            Point cur = e.GetPosition(_snipCanvas);

            double x = Math.Min(_snipStart.X, cur.X);
            double y = Math.Min(_snipStart.Y, cur.Y);
            double w = Math.Abs(cur.X - _snipStart.X);
            double h = Math.Abs(cur.Y - _snipStart.Y);

            _snipRect.Visibility = Visibility.Collapsed;
            _snipBadge.Visibility = Visibility.Collapsed;
            _isSnipping = false;

            if (w > 10 && h > 10)
            {
                // Capture region with high-DPI scaling awareness
                var source = PresentationSource.FromVisual(this);
                double dpiX = source != null && source.CompositionTarget != null ? source.CompositionTarget.TransformToDevice.M11 : 1.0;
                double dpiY = source != null && source.CompositionTarget != null ? source.CompositionTarget.TransformToDevice.M22 : 1.0;

                int physX = (int)Math.Round((Left + x) * dpiX);
                int physY = (int)Math.Round((Top + y) * dpiY);
                int physW = (int)Math.Round(w * dpiX);
                int physH = (int)Math.Round(h * dpiY);

                CaptureAndCopy(physX, physY, physW, physH);
            }

            ApplySettings();
        }

        private void CaptureAndCopy(int screenX, int screenY, int width, int height)
        {
            // Temporarily hide our window to capture underlying desktop or include ink if desired
            // In Epic Pen, snipping captures desktop + annotations!
            try
            {
                var region = new System.Drawing.Rectangle(screenX, screenY, width, height);
                var bmp = NativeMethods.CaptureScreenRegion(region);
                System.Windows.Forms.Clipboard.SetImage(bmp);

                if (NotificationRequested != null)
                {
                    NotificationRequested("Screenshot copied to clipboard!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to capture screenshot: " + ex.Message, "FPen Snip Error");
            }
        }

        #endregion

        #region Actions (Undo, Redo, Clear, Toggle)

        public void Undo()
        {
            if (_undoStack.Count > 0)
            {
                var action = _undoStack.Pop();
                action.Undo(this);
                _redoStack.Push(action);
            }
        }

        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                var action = _redoStack.Pop();
                action.Redo(this);
                _undoStack.Push(action);
            }
        }

        public void ClearAll()
        {
            if (_inkCanvas.Strokes.Count > 0 || _shapesCanvas.Children.Count > 1) // 1 because laser grid
            {
                var elements = new List<UIElement>();
                for (int i = _shapesCanvas.Children.Count - 1; i >= 0; i--)
                {
                    var c = _shapesCanvas.Children[i];
                    if (c != _laserPointerGrid)
                    {
                        elements.Add(c);
                        _shapesCanvas.Children.RemoveAt(i);
                    }
                }
                _undoStack.Push(new ClearAllAction(_inkCanvas.Strokes, elements));
                _redoStack.Clear();
                _inkCanvas.Strokes.Clear();
                _settings.NextStepNumber = 1;
            }
        }

        public void ToggleInkVisibility()
        {
            _settings.IsInkVisible = !_settings.IsInkVisible;
            ApplySettings();
        }

        #endregion
    }
}
