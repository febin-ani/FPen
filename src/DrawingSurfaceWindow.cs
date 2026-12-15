using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace FPen;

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

	private Ellipse _laserCore;

	private Ellipse _laserHalo;

	private bool _isDrawingShape;

	private System.Windows.Point _shapeStartPoint;

	private Shape _previewShape;

	private readonly Stack<IHistoryAction> _undoStack = new Stack<IHistoryAction>();

	private readonly Stack<IHistoryAction> _redoStack = new Stack<IHistoryAction>();

	private readonly List<FadingItem> _fadingItems = new List<FadingItem>();

	private DispatcherTimer _fadingTimer;

	private bool _isSnipping;

	private System.Windows.Point _snipStart;

	private System.Windows.Shapes.Rectangle _snipRect;

	private Border _snipBadge;

	private TextBlock _snipText;

	public InkCanvas InkCanvas => _inkCanvas;

	public Canvas ShapesCanvas => _shapesCanvas;

	public DrawingSettings Settings => _settings;

	public event Action<string> NotificationRequested;

	public DrawingSurfaceWindow(DrawingSettings settings)
	{
		_settings = settings;
		base.WindowStyle = WindowStyle.None;
		base.AllowsTransparency = true;
		base.Background = System.Windows.Media.Brushes.Transparent;
		base.Topmost = true;
		base.ShowInTaskbar = false;
		base.Title = "FPen Surface";
		base.Left = SystemParameters.VirtualScreenLeft;
		base.Top = SystemParameters.VirtualScreenTop;
		base.Width = SystemParameters.VirtualScreenWidth;
		base.Height = SystemParameters.VirtualScreenHeight;
		_hwnd = new WindowInteropHelper(this).EnsureHandle();
		InitializeUI();
		InitializeFadingTimer();
		base.Loaded += OnLoaded;
		base.PreviewKeyDown += delegate(object s, System.Windows.Input.KeyEventArgs e)
		{
			if (e.Key == Key.Escape && _isSnipping)
			{
				CancelSnipping();
				e.Handled = true;
			}
		};
	}

	private void InitializeUI()
	{
		_rootGrid = new Grid();
		_rootGrid.Background = System.Windows.Media.Brushes.Transparent;
		_boardRect = new System.Windows.Shapes.Rectangle();
		_boardRect.Visibility = Visibility.Collapsed;
		_rootGrid.Children.Add(_boardRect);
		_inkCanvas = new InkCanvas();
		_inkCanvas.Background = System.Windows.Media.Brushes.Transparent;
		_inkCanvas.EditingMode = InkCanvasEditingMode.None;
		_inkCanvas.StrokeCollected += OnStrokeCollected;
		_inkCanvas.StrokeErased += OnStrokeErased;
		_inkCanvas.StrokeErasing += OnStrokeErasing;
		_inkCanvas.PreviewMouseDown += OnInkCanvasPreviewMouseDown;
		_inkCanvas.PreviewMouseMove += OnInkCanvasPreviewMouseMove;
		_rootGrid.Children.Add(_inkCanvas);
		_shapesCanvas = new Canvas();
		_shapesCanvas.Background = System.Windows.Media.Brushes.Transparent;
		_shapesCanvas.MouseDown += OnShapesCanvasMouseDown;
		_shapesCanvas.MouseMove += OnShapesCanvasMouseMove;
		_shapesCanvas.MouseUp += OnShapesCanvasMouseUp;
		_rootGrid.Children.Add(_shapesCanvas);
		_laserPointerGrid = new Grid();
		_laserPointerGrid.Width = 32.0;
		_laserPointerGrid.Height = 32.0;
		_laserPointerGrid.IsHitTestVisible = false;
		_laserPointerGrid.Visibility = Visibility.Collapsed;
		_laserHalo = new Ellipse();
		_laserHalo.Width = 32.0;
		_laserHalo.Height = 32.0;
		_laserHalo.Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, byte.MaxValue, 45, 85));
		_laserCore = new Ellipse();
		_laserCore.Width = 10.0;
		_laserCore.Height = 10.0;
		_laserCore.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 45, 85));
		_laserCore.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
		_laserCore.VerticalAlignment = VerticalAlignment.Center;
		_laserPointerGrid.Children.Add(_laserHalo);
		_laserPointerGrid.Children.Add(_laserCore);
		Canvas.SetLeft(_laserPointerGrid, -100.0);
		Canvas.SetTop(_laserPointerGrid, -100.0);
		_shapesCanvas.Children.Add(_laserPointerGrid);
		_snipCanvas = new Canvas();
		_snipCanvas.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, 0, 0, 0));
		_snipCanvas.Visibility = Visibility.Collapsed;
		_snipCanvas.MouseDown += OnSnipMouseDown;
		_snipCanvas.MouseMove += OnSnipMouseMove;
		_snipCanvas.MouseUp += OnSnipMouseUp;
		_snipCanvas.MouseRightButtonUp += delegate
		{
			CancelSnipping();
		};
		_snipRect = new System.Windows.Shapes.Rectangle();
		_snipRect.Stroke = System.Windows.Media.Brushes.DeepSkyBlue;
		_snipRect.StrokeThickness = 2.0;
		_snipRect.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 2.0 });
		_snipRect.Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(25, 0, 122, byte.MaxValue));
		_snipRect.Visibility = Visibility.Collapsed;
		_snipCanvas.Children.Add(_snipRect);
		_snipBadge = new Border();
		_snipBadge.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 20, 20, 25));
		_snipBadge.CornerRadius = new CornerRadius(4.0);
		_snipBadge.Padding = new Thickness(6.0, 2.0, 6.0, 2.0);
		_snipBadge.Visibility = Visibility.Collapsed;
		_snipText = new TextBlock();
		_snipText.Foreground = System.Windows.Media.Brushes.White;
		_snipText.FontSize = 11.0;
		_snipBadge.Child = _snipText;
		_snipCanvas.Children.Add(_snipBadge);
		_rootGrid.Children.Add(_snipCanvas);
		base.Content = _rootGrid;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		_hwnd = new WindowInteropHelper(this).Handle;
		ApplySettings();
	}

	private void InitializeFadingTimer()
	{
		_fadingTimer = new DispatcherTimer();
		_fadingTimer.Interval = TimeSpan.FromMilliseconds(40.0);
		_fadingTimer.Tick += delegate
		{
			if (_fadingItems.Count != 0)
			{
				DateTime utcNow = DateTime.UtcNow;
				for (int num = _fadingItems.Count - 1; num >= 0; num--)
				{
					FadingItem fadingItem = _fadingItems[num];
					double totalMilliseconds = (utcNow - fadingItem.CreatedAt).TotalMilliseconds;
					double num2 = totalMilliseconds / fadingItem.DurationMs;
					if (num2 >= 1.0)
					{
						if (fadingItem.Stroke != null && _inkCanvas.Strokes.Contains(fadingItem.Stroke))
						{
							_inkCanvas.Strokes.Remove(fadingItem.Stroke);
						}
						if (fadingItem.Element != null && _shapesCanvas.Children.Contains(fadingItem.Element))
						{
							_shapesCanvas.Children.Remove(fadingItem.Element);
						}
						_fadingItems.RemoveAt(num);
					}
					else
					{
						double num3 = 1.0 - num2;
						if (fadingItem.Element != null)
						{
							fadingItem.Element.Opacity = num3;
						}
						if (fadingItem.Stroke != null)
						{
							byte a = (byte)(255.0 * num3);
							DrawingAttributes drawingAttributes = fadingItem.Stroke.DrawingAttributes.Clone();
							System.Windows.Media.Color color = drawingAttributes.Color;
							drawingAttributes.Color = System.Windows.Media.Color.FromArgb(a, color.R, color.G, color.B);
							fadingItem.Stroke.DrawingAttributes = drawingAttributes;
						}
					}
				}
			}
		};
		_fadingTimer.Start();
	}

	public void ApplySettings()
	{
		if (_hwnd == IntPtr.Zero)
		{
			_hwnd = new WindowInteropHelper(this).EnsureHandle();
		}
		_inkCanvas.Visibility = ((!_settings.IsInkVisible) ? Visibility.Hidden : Visibility.Visible);
		_shapesCanvas.Visibility = ((!_settings.IsInkVisible) ? Visibility.Hidden : Visibility.Visible);
		switch (_settings.CurrentBoard)
		{
		case BoardMode.Transparent:
			_boardRect.Visibility = Visibility.Collapsed;
			break;
		case BoardMode.Whiteboard:
			_boardRect.Visibility = Visibility.Visible;
			_boardRect.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(252, 252, 253));
			break;
		case BoardMode.Blackboard:
			_boardRect.Visibility = Visibility.Visible;
			_boardRect.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(28, 30, 34));
			break;
		}
		bool flag = _settings.CurrentTool == ToolMode.LaserPointer;
		_laserPointerGrid.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		if (flag)
		{
			_laserHalo.Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, _settings.CurrentColor.R, _settings.CurrentColor.G, _settings.CurrentColor.B));
			_laserCore.Fill = new SolidColorBrush(_settings.CurrentColor);
		}
		if (_isSnipping)
		{
			_snipCanvas.Visibility = Visibility.Visible;
			NativeMethods.SetClickThrough(_hwnd, clickThrough: false);
			return;
		}
		_snipCanvas.Visibility = Visibility.Collapsed;
		SolidColorBrush background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(1, 0, 0, 0));
		if (_settings.CurrentTool == ToolMode.Cursor && _settings.CurrentBoard == BoardMode.Transparent)
		{
			_inkCanvas.EditingMode = InkCanvasEditingMode.None;
			_inkCanvas.IsHitTestVisible = false;
			_shapesCanvas.IsHitTestVisible = false;
			base.Background = System.Windows.Media.Brushes.Transparent;
			_rootGrid.Background = System.Windows.Media.Brushes.Transparent;
			_inkCanvas.Background = System.Windows.Media.Brushes.Transparent;
			_shapesCanvas.Background = System.Windows.Media.Brushes.Transparent;
			NativeMethods.SetClickThrough(_hwnd, clickThrough: true);
			base.Cursor = System.Windows.Input.Cursors.Arrow;
			return;
		}
		NativeMethods.SetClickThrough(_hwnd, clickThrough: false);
		base.Background = background;
		_rootGrid.Background = background;
		DrawingAttributes drawingAttributes = new DrawingAttributes();
		drawingAttributes.Color = _settings.CurrentColor;
		drawingAttributes.Width = _settings.StrokeThickness;
		drawingAttributes.Height = _settings.StrokeThickness;
		drawingAttributes.FitToCurve = true;
		drawingAttributes.StylusTip = StylusTip.Ellipse;
		switch (_settings.CurrentTool)
		{
		case ToolMode.Pen:
			_shapesCanvas.IsHitTestVisible = false;
			_inkCanvas.IsHitTestVisible = true;
			_inkCanvas.Background = background;
			_shapesCanvas.Background = System.Windows.Media.Brushes.Transparent;
			drawingAttributes.IsHighlighter = false;
			_inkCanvas.DefaultDrawingAttributes = drawingAttributes;
			_inkCanvas.EditingMode = InkCanvasEditingMode.Ink;
			base.Cursor = System.Windows.Input.Cursors.Pen;
			break;
		case ToolMode.Highlighter:
		{
			_shapesCanvas.IsHitTestVisible = false;
			_inkCanvas.IsHitTestVisible = true;
			_inkCanvas.Background = background;
			_shapesCanvas.Background = System.Windows.Media.Brushes.Transparent;
			drawingAttributes.IsHighlighter = true;
			drawingAttributes.Width = Math.Max(12.0, _settings.StrokeThickness * 2.5);
			drawingAttributes.Height = Math.Max(12.0, _settings.StrokeThickness * 2.5);
			System.Windows.Media.Color color = System.Windows.Media.Color.FromArgb(120, _settings.CurrentColor.R, _settings.CurrentColor.G, _settings.CurrentColor.B);
			drawingAttributes.Color = color;
			_inkCanvas.DefaultDrawingAttributes = drawingAttributes;
			_inkCanvas.EditingMode = InkCanvasEditingMode.Ink;
			base.Cursor = System.Windows.Input.Cursors.Pen;
			break;
		}
		case ToolMode.FadingInk:
			_shapesCanvas.IsHitTestVisible = false;
			_inkCanvas.IsHitTestVisible = true;
			_inkCanvas.Background = background;
			_shapesCanvas.Background = System.Windows.Media.Brushes.Transparent;
			drawingAttributes.IsHighlighter = false;
			_inkCanvas.DefaultDrawingAttributes = drawingAttributes;
			_inkCanvas.EditingMode = InkCanvasEditingMode.Ink;
			base.Cursor = System.Windows.Input.Cursors.Pen;
			break;
		case ToolMode.Eraser:
			_shapesCanvas.IsHitTestVisible = false;
			_inkCanvas.IsHitTestVisible = true;
			_inkCanvas.Background = background;
			_shapesCanvas.Background = System.Windows.Media.Brushes.Transparent;
			_inkCanvas.EditingMode = InkCanvasEditingMode.EraseByStroke;
			_inkCanvas.EraserShape = new RectangleStylusShape(Math.Max(22.0, _settings.StrokeThickness * 2.0), Math.Max(22.0, _settings.StrokeThickness * 2.0));
			base.Cursor = System.Windows.Input.Cursors.Cross;
			break;
		case ToolMode.Line:
		case ToolMode.Arrow:
		case ToolMode.Rectangle:
		case ToolMode.Ellipse:
		case ToolMode.NumberedStep:
			_shapesCanvas.IsHitTestVisible = true;
			_inkCanvas.IsHitTestVisible = false;
			_shapesCanvas.Background = background;
			_inkCanvas.Background = System.Windows.Media.Brushes.Transparent;
			_inkCanvas.EditingMode = InkCanvasEditingMode.None;
			base.Cursor = System.Windows.Input.Cursors.Cross;
			break;
		case ToolMode.Text:
			_shapesCanvas.IsHitTestVisible = true;
			_inkCanvas.IsHitTestVisible = false;
			_shapesCanvas.Background = background;
			_inkCanvas.Background = System.Windows.Media.Brushes.Transparent;
			_inkCanvas.EditingMode = InkCanvasEditingMode.None;
			base.Cursor = System.Windows.Input.Cursors.IBeam;
			break;
		case ToolMode.LaserPointer:
			_shapesCanvas.IsHitTestVisible = true;
			_inkCanvas.IsHitTestVisible = false;
			_shapesCanvas.Background = background;
			_inkCanvas.Background = System.Windows.Media.Brushes.Transparent;
			_inkCanvas.EditingMode = InkCanvasEditingMode.None;
			base.Cursor = System.Windows.Input.Cursors.Cross;
			break;
		default:
			_shapesCanvas.IsHitTestVisible = false;
			_inkCanvas.IsHitTestVisible = false;
			_inkCanvas.EditingMode = InkCanvasEditingMode.None;
			base.Cursor = System.Windows.Input.Cursors.Arrow;
			break;
		}
	}

	private static StylusPointCollection SmoothStylusPoints(StylusPointCollection points)
	{
		if (points == null || points.Count < 3)
		{
			return points;
		}
		List<StylusPoint> list = new List<StylusPoint>();
		list.Add(points[0]);
		for (int i = 1; i < points.Count - 1; i++)
		{
			StylusPoint stylusPoint = list[list.Count - 1];
			StylusPoint item = points[i];
			double num = item.X - stylusPoint.X;
			double num2 = item.Y - stylusPoint.Y;
			if (num * num + num2 * num2 >= 10.0)
			{
				list.Add(item);
			}
		}
		list.Add(points[points.Count - 1]);
		if (list.Count < 3)
		{
			return points;
		}
		List<StylusPoint> list2 = list;
		for (int j = 0; j < 2; j++)
		{
			List<StylusPoint> list3 = new List<StylusPoint>(list2.Count);
			list3.Add(list2[0]);
			for (int k = 1; k < list2.Count - 1; k++)
			{
				StylusPoint stylusPoint2 = list2[k - 1];
				StylusPoint stylusPoint3 = list2[k];
				StylusPoint stylusPoint4 = list2[k + 1];
				double x = 0.25 * stylusPoint2.X + 0.5 * stylusPoint3.X + 0.25 * stylusPoint4.X;
				double y = 0.25 * stylusPoint2.Y + 0.5 * stylusPoint3.Y + 0.25 * stylusPoint4.Y;
				float pressureFactor = (float)(0.25 * (double)stylusPoint2.PressureFactor + 0.5 * (double)stylusPoint3.PressureFactor + 0.25 * (double)stylusPoint4.PressureFactor);
				list3.Add(new StylusPoint(x, y, pressureFactor));
			}
			list3.Add(list2[list2.Count - 1]);
			list2 = list3;
		}
		return new StylusPointCollection(list2);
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
				DurationMs = 1500.0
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
			System.Windows.Point position = e.GetPosition(_shapesCanvas);
			EraseShapeAt(position);
		}
	}

	private void OnInkCanvasPreviewMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (_settings.CurrentTool == ToolMode.Eraser && e.LeftButton == MouseButtonState.Pressed)
		{
			System.Windows.Point position = e.GetPosition(_shapesCanvas);
			EraseShapeAt(position);
		}
	}

	private void OnShapesCanvasMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			return;
		}
		System.Windows.Point position = e.GetPosition(_shapesCanvas);
		switch (_settings.CurrentTool)
		{
		case ToolMode.Line:
		case ToolMode.Arrow:
		case ToolMode.Rectangle:
		case ToolMode.Ellipse:
			_isDrawingShape = true;
			_shapeStartPoint = position;
			CreatePreviewShape(position);
			_shapesCanvas.CaptureMouse();
			break;
		case ToolMode.NumberedStep:
			PlaceNumberedBadge(position);
			break;
		case ToolMode.Text:
			if (e.OriginalSource == _shapesCanvas)
			{
				if (Keyboard.FocusedElement is System.Windows.Controls.TextBox)
				{
					Keyboard.ClearFocus();
				}
				PlaceTextBox(position);
			}
			break;
		case ToolMode.Eraser:
			EraseShapeAt(position);
			break;
		}
	}

	private void OnShapesCanvasMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		System.Windows.Point position = e.GetPosition(_shapesCanvas);
		if (_settings.CurrentTool == ToolMode.LaserPointer)
		{
			Canvas.SetLeft(_laserPointerGrid, position.X - 16.0);
			Canvas.SetTop(_laserPointerGrid, position.Y - 16.0);
		}
		if (_isDrawingShape && _previewShape != null)
		{
			bool snap = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift;
			UpdatePreviewShape(_shapeStartPoint, position, snap);
		}
	}

	private void OnShapesCanvasMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (_isDrawingShape)
		{
			_isDrawingShape = false;
			_shapesCanvas.ReleaseMouseCapture();
			if (_previewShape != null)
			{
				Shape previewShape = _previewShape;
				_previewShape = null;
				_undoStack.Push(new ElementAddedAction(previewShape));
				_redoStack.Clear();
			}
		}
	}

	private void CreatePreviewShape(System.Windows.Point start)
	{
		System.Windows.Media.Brush brush = new SolidColorBrush(_settings.CurrentColor);
		double strokeThickness = _settings.StrokeThickness;
		switch (_settings.CurrentTool)
		{
		case ToolMode.Line:
		{
			Line line = new Line();
			line.Stroke = brush;
			line.StrokeThickness = strokeThickness;
			line.StrokeStartLineCap = PenLineCap.Round;
			line.StrokeEndLineCap = PenLineCap.Round;
			line.X1 = start.X;
			line.Y1 = start.Y;
			line.X2 = start.X;
			line.Y2 = start.Y;
			_previewShape = line;
			break;
		}
		case ToolMode.Arrow:
		{
			Path path = new Path();
			path.Stroke = brush;
			path.Fill = brush;
			path.StrokeThickness = strokeThickness;
			path.StrokeStartLineCap = PenLineCap.Round;
			path.StrokeEndLineCap = PenLineCap.Round;
			_previewShape = path;
			break;
		}
		case ToolMode.Rectangle:
		{
			System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle();
			rectangle.Stroke = brush;
			rectangle.StrokeThickness = strokeThickness;
			rectangle.RadiusX = 4.0;
			rectangle.RadiusY = 4.0;
			Canvas.SetLeft(rectangle, start.X);
			Canvas.SetTop(rectangle, start.Y);
			_previewShape = rectangle;
			break;
		}
		case ToolMode.Ellipse:
		{
			Ellipse ellipse = new Ellipse();
			ellipse.Stroke = brush;
			ellipse.StrokeThickness = strokeThickness;
			Canvas.SetLeft(ellipse, start.X);
			Canvas.SetTop(ellipse, start.Y);
			_previewShape = ellipse;
			break;
		}
		}
		if (_previewShape != null)
		{
			_shapesCanvas.Children.Add(_previewShape);
		}
	}

	private void UpdatePreviewShape(System.Windows.Point start, System.Windows.Point current, bool snap)
	{
		if (_previewShape == null)
		{
			return;
		}
		if (snap)
		{
			double num = current.X - start.X;
			double num2 = current.Y - start.Y;
			if (_previewShape is Line || _previewShape is Path)
			{
				double num3 = Math.Atan2(num2, num) * 180.0 / Math.PI;
				double num4 = Math.Round(num3 / 45.0) * 45.0;
				double num5 = num4 * Math.PI / 180.0;
				double num6 = Math.Sqrt(num * num + num2 * num2);
				current = new System.Windows.Point(start.X + num6 * Math.Cos(num5), start.Y + num6 * Math.Sin(num5));
			}
			else
			{
				double num7 = Math.Max(Math.Abs(num), Math.Abs(num2));
				current = new System.Windows.Point(start.X + ((num >= 0.0) ? num7 : (0.0 - num7)), start.Y + ((num2 >= 0.0) ? num7 : (0.0 - num7)));
			}
		}
		if (_previewShape is Line)
		{
			Line line = (Line)_previewShape;
			line.X2 = current.X;
			line.Y2 = current.Y;
		}
		else if (_previewShape is Path)
		{
			Path path = (Path)_previewShape;
			path.Data = BuildArrowGeometry(start, current, _settings.StrokeThickness);
		}
		else if (_previewShape is System.Windows.Shapes.Rectangle)
		{
			System.Windows.Shapes.Rectangle rectangle = (System.Windows.Shapes.Rectangle)_previewShape;
			double length = Math.Min(start.X, current.X);
			double length2 = Math.Min(start.Y, current.Y);
			double val = Math.Abs(current.X - start.X);
			double val2 = Math.Abs(current.Y - start.Y);
			Canvas.SetLeft(rectangle, length);
			Canvas.SetTop(rectangle, length2);
			rectangle.Width = Math.Max(1.0, val);
			rectangle.Height = Math.Max(1.0, val2);
		}
		else if (_previewShape is Ellipse)
		{
			Ellipse ellipse = (Ellipse)_previewShape;
			double length3 = Math.Min(start.X, current.X);
			double length4 = Math.Min(start.Y, current.Y);
			double val3 = Math.Abs(current.X - start.X);
			double val4 = Math.Abs(current.Y - start.Y);
			Canvas.SetLeft(ellipse, length3);
			Canvas.SetTop(ellipse, length4);
			ellipse.Width = Math.Max(1.0, val3);
			ellipse.Height = Math.Max(1.0, val4);
		}
	}

	private Geometry BuildArrowGeometry(System.Windows.Point start, System.Windows.Point end, double thickness)
	{
		PathGeometry pathGeometry = new PathGeometry();
		PathFigure pathFigure = new PathFigure();
		pathFigure.StartPoint = start;
		pathFigure.Segments.Add(new LineSegment(end, isStroked: true));
		pathGeometry.Figures.Add(pathFigure);
		double num = Math.Max(14.0, thickness * 4.5);
		double num2 = Math.PI * 13.0 / 90.0;
		double num3 = Math.Atan2(end.Y - start.Y, end.X - start.X);
		System.Windows.Point point = new System.Windows.Point(end.X - num * Math.Cos(num3 - num2), end.Y - num * Math.Sin(num3 - num2));
		System.Windows.Point point2 = new System.Windows.Point(end.X - num * Math.Cos(num3 + num2), end.Y - num * Math.Sin(num3 + num2));
		PathFigure pathFigure2 = new PathFigure();
		pathFigure2.StartPoint = end;
		pathFigure2.Segments.Add(new LineSegment(point, isStroked: true));
		pathFigure2.Segments.Add(new LineSegment(point2, isStroked: true));
		pathFigure2.IsClosed = true;
		pathFigure2.IsFilled = true;
		pathGeometry.Figures.Add(pathFigure2);
		return pathGeometry;
	}

	private void PlaceNumberedBadge(System.Windows.Point pt)
	{
		int num = _settings.NextStepNumber++;
		double num2 = 32.0;
		Grid grid = new Grid();
		grid.Width = num2;
		grid.Height = num2;
		Ellipse ellipse = new Ellipse();
		ellipse.Fill = new SolidColorBrush(_settings.CurrentColor);
		ellipse.Effect = new DropShadowEffect
		{
			BlurRadius = 8.0,
			ShadowDepth = 2.0,
			Opacity = 0.4,
			Color = Colors.Black
		};
		grid.Children.Add(ellipse);
		TextBlock textBlock = new TextBlock();
		textBlock.Text = num.ToString();
		textBlock.FontWeight = FontWeights.Bold;
		textBlock.FontSize = ((num >= 10) ? 13.0 : 16.0);
		textBlock.Foreground = System.Windows.Media.Brushes.White;
		textBlock.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(textBlock);
		grid.Tag = num;
		Canvas.SetLeft(grid, pt.X - num2 / 2.0);
		Canvas.SetTop(grid, pt.Y - num2 / 2.0);
		_shapesCanvas.Children.Add(grid);
		_undoStack.Push(new ElementAddedAction(grid));
		_redoStack.Clear();
	}

	private void PlaceTextBox(System.Windows.Point pt)
	{
		System.Windows.Controls.TextBox tb = new System.Windows.Controls.TextBox();
		ControlTemplate controlTemplate = new ControlTemplate(typeof(System.Windows.Controls.TextBox));
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(ScrollViewer));
		frameworkElementFactory.Name = "PART_ContentHost";
		frameworkElementFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0));
		frameworkElementFactory.SetValue(System.Windows.Controls.Control.PaddingProperty, new Thickness(0.0));
		controlTemplate.VisualTree = frameworkElementFactory;
		tb.Template = controlTemplate;
		tb.Background = System.Windows.Media.Brushes.Transparent;
		tb.BorderThickness = new Thickness(0.0);
		tb.Padding = new Thickness(0.0);
		tb.FocusVisualStyle = null;
		tb.AcceptsReturn = true;
		tb.TextWrapping = TextWrapping.NoWrap;
		tb.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
		tb.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
		System.Windows.Media.Color currentColor = _settings.CurrentColor;
		tb.Foreground = new SolidColorBrush(currentColor);
		tb.CaretBrush = new SolidColorBrush(currentColor);
		tb.SelectionBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(85, currentColor.R, currentColor.G, currentColor.B));
		tb.FontFamily = new System.Windows.Media.FontFamily("Segoe UI");
		tb.FontSize = Math.Max(18.0, _settings.StrokeThickness * 3.8);
		tb.FontWeight = FontWeights.SemiBold;
		tb.MinWidth = 28.0;
		tb.Text = "";
		tb.Cursor = System.Windows.Input.Cursors.IBeam;
		double num = (0.299 * (double)(int)currentColor.R + 0.587 * (double)(int)currentColor.G + 0.114 * (double)(int)currentColor.B) / 255.0;
		tb.Effect = new DropShadowEffect
		{
			BlurRadius = 5.0,
			ShadowDepth = 1.5,
			Opacity = 0.72,
			Color = ((num < 0.25) ? Colors.White : Colors.Black)
		};
		Canvas.SetLeft(tb, pt.X);
		Canvas.SetTop(tb, Math.Max(0.0, pt.Y - tb.FontSize * 0.65));
		bool addedToUndo = false;
		bool isDraggingText = false;
		System.Windows.Point dragStartCanvas = default(System.Windows.Point);
		double dragStartLeft = 0.0;
		double dragStartTop = 0.0;
		tb.PreviewMouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			if (_settings.CurrentTool == ToolMode.Text && !tb.IsKeyboardFocused)
			{
				isDraggingText = true;
				dragStartCanvas = e.GetPosition(_shapesCanvas);
				dragStartLeft = Canvas.GetLeft(tb);
				dragStartTop = Canvas.GetTop(tb);
			}
		};
		tb.PreviewMouseMove += delegate(object s, System.Windows.Input.MouseEventArgs e)
		{
			if (isDraggingText && e.LeftButton == MouseButtonState.Pressed)
			{
				System.Windows.Point position = e.GetPosition(_shapesCanvas);
				double num2 = position.X - dragStartCanvas.X;
				double num3 = position.Y - dragStartCanvas.Y;
				if (Math.Abs(num2) > 3.0 || Math.Abs(num3) > 3.0)
				{
					Canvas.SetLeft(tb, dragStartLeft + num2);
					Canvas.SetTop(tb, dragStartTop + num3);
				}
			}
		};
		tb.PreviewMouseLeftButtonUp += delegate
		{
			isDraggingText = false;
		};
		// PreviewKeyDown: with AcceptsReturn the TextBox swallows Enter before KeyDown is raised.
		tb.PreviewKeyDown += delegate(object s, System.Windows.Input.KeyEventArgs e)
		{
			if ((e.Key == Key.Return && (Keyboard.Modifiers & ModifierKeys.Shift) == 0) || e.Key == Key.Escape)
			{
				Keyboard.ClearFocus();
				e.Handled = true;
			}
		};
		tb.LostKeyboardFocus += delegate
		{
			if (string.IsNullOrWhiteSpace(tb.Text))
			{
				_shapesCanvas.Children.Remove(tb);
			}
			else if (!addedToUndo)
			{
				addedToUndo = true;
				_undoStack.Push(new ElementAddedAction(tb));
				_redoStack.Clear();
			}
		};
		_shapesCanvas.Children.Add(tb);
		// Focus at once so a fast first keystroke isn't lost, and again after the mouse-down
		// finishes (Normal runs before queued input) in case the click moved focus.
		tb.UpdateLayout();
		tb.Focus();
		base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, (Action)delegate
		{
			tb.Focus();
		});
	}

	private void EraseShapeAt(System.Windows.Point pt)
	{
		for (int num = _shapesCanvas.Children.Count - 1; num >= 0; num--)
		{
			if (_shapesCanvas.Children[num] is FrameworkElement frameworkElement && frameworkElement != _laserPointerGrid)
			{
				bool flag = false;
				if (frameworkElement is Line)
				{
					Line line = (Line)frameworkElement;
					flag = DistancePointToSegment(pt, new System.Windows.Point(line.X1, line.Y1), new System.Windows.Point(line.X2, line.Y2)) <= line.StrokeThickness / 2.0 + 18.0;
				}
				else if (frameworkElement is Path)
				{
					Path path = (Path)frameworkElement;
					if (path.Data != null)
					{
						Rect bounds = path.Data.Bounds;
						bounds.Inflate(18.0, 18.0);
						flag = bounds.Contains(pt);
					}
				}
				else
				{
					double num2 = Canvas.GetLeft(frameworkElement);
					double num3 = Canvas.GetTop(frameworkElement);
					if (double.IsNaN(num2))
					{
						num2 = 0.0;
					}
					if (double.IsNaN(num3))
					{
						num3 = 0.0;
					}
					double num4 = ((frameworkElement.ActualWidth > 0.0) ? frameworkElement.ActualWidth : frameworkElement.Width);
					double num5 = ((frameworkElement.ActualHeight > 0.0) ? frameworkElement.ActualHeight : frameworkElement.Height);
					if (double.IsNaN(num4) || num4 <= 0.0)
					{
						num4 = 32.0;
					}
					if (double.IsNaN(num5) || num5 <= 0.0)
					{
						num5 = 32.0;
					}
					flag = new Rect(num2 - 18.0, num3 - 18.0, num4 + 36.0, num5 + 36.0).Contains(pt);
				}
				if (flag)
				{
					_shapesCanvas.Children.RemoveAt(num);
					_undoStack.Push(new ElementErasedAction(frameworkElement));
					_redoStack.Clear();
					break;
				}
			}
		}
	}

	private static double DistancePointToSegment(System.Windows.Point p, System.Windows.Point a, System.Windows.Point b)
	{
		double num = (b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y);
		if (num == 0.0)
		{
			return (p - a).Length;
		}
		double num2 = Math.Max(0.0, Math.Min(1.0, ((p.X - a.X) * (b.X - a.X) + (p.Y - a.Y) * (b.Y - a.Y)) / num));
		System.Windows.Point point = new System.Windows.Point(a.X + num2 * (b.X - a.X), a.Y + num2 * (b.Y - a.Y));
		return (p - point).Length;
	}

	public bool IsSnipping => _isSnipping;

	public void StartSnipping()
	{
		_isSnipping = true;
		ApplySettings();
		_snipCanvas.Cursor = System.Windows.Input.Cursors.Cross;
		Activate();
		Keyboard.Focus(_snipCanvas);
	}

	public void CancelSnipping()
	{
		if (!_isSnipping)
		{
			return;
		}
		if (_snipCanvas.IsMouseCaptured)
		{
			_snipCanvas.ReleaseMouseCapture();
		}
		_snipRect.Visibility = Visibility.Collapsed;
		_snipBadge.Visibility = Visibility.Collapsed;
		_isSnipping = false;
		ApplySettings();
		this.NotificationRequested?.Invoke("Snip cancelled");
	}

	/// <summary>Saves the whole virtual desktop (with annotations) as a PNG in Pictures\FPen.</summary>
	public string SaveFullScreenshot()
	{
		System.Drawing.Rectangle bounds = NativeMethods.GetVirtualScreenBounds();
		string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "FPen");
		System.IO.Directory.CreateDirectory(dir);
		string file = System.IO.Path.Combine(dir, "FPen_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png");
		using (Bitmap bmp = NativeMethods.CaptureScreenRegion(bounds))
		{
			bmp.Save(file, System.Drawing.Imaging.ImageFormat.Png);
		}
		return file;
	}

	private void OnSnipMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			_snipStart = e.GetPosition(_snipCanvas);
			_snipRect.Visibility = Visibility.Visible;
			_snipBadge.Visibility = Visibility.Visible;
			Canvas.SetLeft(_snipRect, _snipStart.X);
			Canvas.SetTop(_snipRect, _snipStart.Y);
			_snipRect.Width = 0.0;
			_snipRect.Height = 0.0;
			_snipCanvas.CaptureMouse();
		}
	}

	private void OnSnipMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (_isSnipping && _snipCanvas.IsMouseCaptured)
		{
			System.Windows.Point position = e.GetPosition(_snipCanvas);
			double length = Math.Min(_snipStart.X, position.X);
			double num = Math.Min(_snipStart.Y, position.Y);
			double num2 = Math.Abs(position.X - _snipStart.X);
			double num3 = Math.Abs(position.Y - _snipStart.Y);
			Canvas.SetLeft(_snipRect, length);
			Canvas.SetTop(_snipRect, num);
			_snipRect.Width = num2;
			_snipRect.Height = num3;
			Canvas.SetLeft(_snipBadge, length);
			Canvas.SetTop(_snipBadge, Math.Max(0.0, num - 24.0));
			_snipText.Text = $"{(int)num2} x {(int)num3}";
		}
	}

	private void OnSnipMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (_isSnipping && _snipCanvas.IsMouseCaptured)
		{
			_snipCanvas.ReleaseMouseCapture();
			System.Windows.Point position = e.GetPosition(_snipCanvas);
			double num = Math.Min(_snipStart.X, position.X);
			double num2 = Math.Min(_snipStart.Y, position.Y);
			double num3 = Math.Abs(position.X - _snipStart.X);
			double num4 = Math.Abs(position.Y - _snipStart.Y);
			_snipRect.Visibility = Visibility.Collapsed;
			_snipBadge.Visibility = Visibility.Collapsed;
			_isSnipping = false;
			if (num3 > 10.0 && num4 > 10.0)
			{
				PresentationSource presentationSource = PresentationSource.FromVisual(this);
				double num5 = ((presentationSource != null && presentationSource.CompositionTarget != null) ? presentationSource.CompositionTarget.TransformToDevice.M11 : 1.0);
				double num6 = ((presentationSource != null && presentationSource.CompositionTarget != null) ? presentationSource.CompositionTarget.TransformToDevice.M22 : 1.0);
				int screenX = (int)Math.Round((base.Left + num) * num5);
				int screenY = (int)Math.Round((base.Top + num2) * num6);
				int width = (int)Math.Round(num3 * num5);
				int height = (int)Math.Round(num4 * num6);
				// Hide the dimming overlay first and capture only after it has been composed away,
				// otherwise the copied image comes out darkened by the snip backdrop.
				ApplySettings();
				DispatcherTimer captureDelay = new DispatcherTimer(DispatcherPriority.Normal);
				captureDelay.Interval = TimeSpan.FromMilliseconds(120.0);
				captureDelay.Tick += delegate
				{
					captureDelay.Stop();
					CaptureAndCopy(screenX, screenY, width, height);
				};
				captureDelay.Start();
				return;
			}
			ApplySettings();
		}
	}

	private void CaptureAndCopy(int screenX, int screenY, int width, int height)
	{
		try
		{
			System.Drawing.Rectangle region = new System.Drawing.Rectangle(screenX, screenY, width, height);
			using (Bitmap image = NativeMethods.CaptureScreenRegion(region))
			{
				System.Windows.Forms.Clipboard.SetImage(image);
			}
			if (this.NotificationRequested != null)
			{
				this.NotificationRequested("Screenshot copied to clipboard!");
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Failed to capture screenshot: " + ex.Message, "FPen Snip Error");
		}
	}

	public void Undo()
	{
		if (_undoStack.Count > 0)
		{
			IHistoryAction historyAction = _undoStack.Pop();
			historyAction.Undo(this);
			_redoStack.Push(historyAction);
		}
	}

	public void Redo()
	{
		if (_redoStack.Count > 0)
		{
			IHistoryAction historyAction = _redoStack.Pop();
			historyAction.Redo(this);
			_undoStack.Push(historyAction);
		}
	}

	public void ClearAll()
	{
		if (_inkCanvas.Strokes.Count <= 0 && _shapesCanvas.Children.Count <= 1)
		{
			return;
		}
		List<UIElement> list = new List<UIElement>();
		for (int num = _shapesCanvas.Children.Count - 1; num >= 0; num--)
		{
			UIElement uIElement = _shapesCanvas.Children[num];
			if (uIElement != _laserPointerGrid)
			{
				list.Add(uIElement);
				_shapesCanvas.Children.RemoveAt(num);
			}
		}
		_undoStack.Push(new ClearAllAction(_inkCanvas.Strokes, list, _settings.NextStepNumber));
		_redoStack.Clear();
		_inkCanvas.Strokes.Clear();
		_settings.NextStepNumber = 1;
	}

	public void ToggleInkVisibility()
	{
		_settings.IsInkVisible = !_settings.IsInkVisible;
		ApplySettings();
	}
}
