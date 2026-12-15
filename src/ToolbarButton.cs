using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FPen;

public class ToolbarButton : Button
{
	private readonly Path _iconPath;

	private readonly Border _border;

	private bool _isActive;

	private Color _activeColor = Color.FromRgb(0, 122, byte.MaxValue);

	private Color _hoverColor = Color.FromArgb(32, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private Color _inactiveIconColor = Color.FromRgb(190, 192, 205);

	private Color _hoverIconColor = Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public bool IsActive
	{
		get
		{
			return _isActive;
		}
		set
		{
			_isActive = value;
			UpdateVisualState();
		}
	}

	public ToolbarButton(Geometry iconGeometry, string tooltipText, Action onClick, Color? customActiveColor = null, Color? customHoverIcon = null, double width = 28.0, double height = 25.0, double iconSize = 13.0)
	{
		ToolbarButton toolbarButton = this;
		if (customActiveColor.HasValue)
		{
			_activeColor = customActiveColor.Value;
		}
		if (customHoverIcon.HasValue)
		{
			_hoverIconColor = customHoverIcon.Value;
		}
		base.Width = width;
		base.Height = height;
		base.Margin = new Thickness(1.0, 1.0, 1.0, 1.0);
		base.Background = Brushes.Transparent;
		base.BorderThickness = new Thickness(0.0);
		base.Cursor = Cursors.Hand;
		base.ToolTip = tooltipText;
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button));
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
		frameworkElementFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
		controlTemplate.VisualTree = frameworkElementFactory;
		base.Template = controlTemplate;
		base.FocusVisualStyle = null;
		_border = new Border();
		_border.CornerRadius = new CornerRadius(5.0);
		_border.Background = Brushes.Transparent;
		_border.BorderThickness = new Thickness(0.0);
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
		base.Content = _border;
		base.MouseEnter += delegate
		{
			if (!_isActive)
			{
				_border.Background = new SolidColorBrush(_hoverColor);
				_iconPath.Fill = new SolidColorBrush(_hoverIconColor);
			}
		};
		base.MouseLeave += delegate
		{
			if (!_isActive)
			{
				_border.Background = Brushes.Transparent;
				_iconPath.Fill = new SolidColorBrush(_inactiveIconColor);
			}
		};
		base.Click += delegate
		{
			if (onClick != null)
			{
				onClick();
			}
		};
	}

	public void SetIconGeometry(Geometry geom, string tooltip)
	{
		_iconPath.Data = geom;
		base.ToolTip = tooltip;
	}

	public void SetIconBrush(Brush brush)
	{
		_iconPath.Fill = brush;
	}

	private void UpdateVisualState()
	{
		if (_isActive)
		{
			_border.Background = new SolidColorBrush(_activeColor);
			_border.BorderThickness = new Thickness(0.0);
			_border.BorderBrush = Brushes.Transparent;
			_border.CornerRadius = new CornerRadius(5.0);
			_iconPath.Fill = Brushes.White;
			_border.Effect = null;
		}
		else
		{
			_border.Background = Brushes.Transparent;
			_border.BorderThickness = new Thickness(0.0);
			_border.BorderBrush = Brushes.Transparent;
			_border.CornerRadius = new CornerRadius(5.0);
			_iconPath.Fill = new SolidColorBrush(_inactiveIconColor);
			_border.Effect = null;
		}
	}
}
