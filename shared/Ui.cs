using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FPenShared;

/// <summary>Shared version info and UI helpers compiled into both FPen.exe and FPen-Setup.exe.</summary>
public static class AppInfo
{
	public const string Version = "1.3.2";

	public const string Publisher = "Febin Ani";
}

public static class Ui
{
	public static readonly Color Accent = Color.FromRgb(0, 122, 255);

	/// <summary>
	/// Replaces the default Aero button chrome (light-blue hover/press boxes that clash with
	/// FPen's dark theme) with a flat rounded template that keeps the button's own colours
	/// and adds subtle hover / pressed feedback.
	/// </summary>
	public static T Flat<T>(T button, double cornerRadius = 6.0, Brush hoverBackground = null) where T : ButtonBase
	{
		Brush hoverBrush = hoverBackground ?? new SolidColorBrush(Color.FromArgb(34, 255, 255, 255));
		ControlTemplate template = new ControlTemplate(button.GetType());
		FrameworkElementFactory root = new FrameworkElementFactory(typeof(Grid));
		root.SetValue(UIElement.SnapsToDevicePixelsProperty, true);
		FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border), "Bd");
		border.SetValue(Border.CornerRadiusProperty, new CornerRadius(cornerRadius));
		border.SetBinding(Border.BackgroundProperty, TemplateBinding("Background"));
		border.SetBinding(Border.BorderBrushProperty, TemplateBinding("BorderBrush"));
		border.SetBinding(Border.BorderThicknessProperty, TemplateBinding("BorderThickness"));
		FrameworkElementFactory hoverHost = new FrameworkElementFactory(typeof(Border), "HoverHost");
		hoverHost.SetValue(Border.CornerRadiusProperty, new CornerRadius(cornerRadius));
		hoverHost.SetValue(Border.BackgroundProperty, hoverBrush);
		hoverHost.SetValue(UIElement.OpacityProperty, 0.0);
		hoverHost.SetValue(UIElement.IsHitTestVisibleProperty, false);
		FrameworkElementFactory presenter = new FrameworkElementFactory(typeof(ContentPresenter));
		presenter.SetBinding(FrameworkElement.MarginProperty, TemplateBinding("Padding"));
		presenter.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		presenter.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		root.AppendChild(border);
		root.AppendChild(hoverHost);
		root.AppendChild(presenter);
		template.VisualTree = root;

		Trigger over = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
		over.Setters.Add(new Setter(UIElement.OpacityProperty, 1.0, "HoverHost"));
		template.Triggers.Add(over);
		Trigger pressed = new Trigger { Property = ButtonBase.IsPressedProperty, Value = true };
		pressed.Setters.Add(new Setter(UIElement.OpacityProperty, 0.8, "Bd"));
		template.Triggers.Add(pressed);
		Trigger disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
		disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.45));
		template.Triggers.Add(disabled);

		button.Template = template;
		button.FocusVisualStyle = null;
		button.Cursor = System.Windows.Input.Cursors.Hand;
		return button;
	}

	private static System.Windows.Data.Binding TemplateBinding(string path)
	{
		return new System.Windows.Data.Binding(path) { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent };
	}

	/// <summary>Flat dark-themed check box (rounded box + accent check) without Aero chrome.</summary>
	public static CheckBox DarkCheckBox(string text, bool isChecked, Brush foreground)
	{
		CheckBox cb = new CheckBox { Content = text, IsChecked = isChecked, Foreground = foreground, Cursor = System.Windows.Input.Cursors.Hand, FocusVisualStyle = null };
		ControlTemplate template = new ControlTemplate(typeof(CheckBox));
		FrameworkElementFactory panel = new FrameworkElementFactory(typeof(StackPanel));
		panel.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
		panel.SetValue(Panel.BackgroundProperty, Brushes.Transparent);
		FrameworkElementFactory box = new FrameworkElementFactory(typeof(Border), "Box");
		box.SetValue(FrameworkElement.WidthProperty, 16.0);
		box.SetValue(FrameworkElement.HeightProperty, 16.0);
		box.SetValue(Border.CornerRadiusProperty, new CornerRadius(4));
		box.SetValue(Border.BorderThicknessProperty, new Thickness(1.5));
		box.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromRgb(96, 98, 120)));
		box.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(32, 32, 42)));
		box.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		FrameworkElementFactory check = new FrameworkElementFactory(typeof(System.Windows.Shapes.Path), "Check");
		check.SetValue(System.Windows.Shapes.Path.DataProperty, Geometry.Parse("M2.5,7.5 L6,11 L12.5,3.5"));
		check.SetValue(System.Windows.Shapes.Shape.StrokeProperty, Brushes.White);
		check.SetValue(System.Windows.Shapes.Shape.StrokeThicknessProperty, 2.0);
		check.SetValue(System.Windows.Shapes.Shape.StrokeStartLineCapProperty, PenLineCap.Round);
		check.SetValue(System.Windows.Shapes.Shape.StrokeEndLineCapProperty, PenLineCap.Round);
		check.SetValue(UIElement.VisibilityProperty, Visibility.Collapsed);
		check.SetValue(FrameworkElement.MarginProperty, new Thickness(0.5, 0, 0, 0));
		box.AppendChild(check);
		FrameworkElementFactory content = new FrameworkElementFactory(typeof(ContentPresenter));
		content.SetValue(FrameworkElement.MarginProperty, new Thickness(10, 0, 0, 0));
		content.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		panel.AppendChild(box);
		panel.AppendChild(content);
		template.VisualTree = panel;
		Trigger on = new Trigger { Property = System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty, Value = true };
		on.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Visible, "Check"));
		on.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Accent), "Box"));
		on.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Accent), "Box"));
		template.Triggers.Add(on);
		Trigger hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
		hover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromRgb(120, 170, 255)), "Box"));
		template.Triggers.Add(hover);
		cb.Template = template;
		return cb;
	}

	/// <summary>Dark rounded tooltip that matches the toolbar, replacing the stock light Windows tooltip.</summary>
	public static Style DarkToolTipStyle()
	{
		Style style = new Style(typeof(ToolTip));
		ControlTemplate template = new ControlTemplate(typeof(ToolTip));
		FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
		border.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(245, 30, 30, 38)));
		border.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(140, 90, 90, 110)));
		border.SetValue(Border.BorderThicknessProperty, new Thickness(1));
		border.SetValue(Border.CornerRadiusProperty, new CornerRadius(6));
		border.SetValue(Border.PaddingProperty, new Thickness(9, 5, 9, 6));
		FrameworkElementFactory content = new FrameworkElementFactory(typeof(ContentPresenter));
		border.AppendChild(content);
		template.VisualTree = border;
		style.Setters.Add(new Setter(Control.TemplateProperty, template));
		style.Setters.Add(new Setter(Control.ForegroundProperty, new SolidColorBrush(Color.FromRgb(236, 236, 242))));
		style.Setters.Add(new Setter(Control.FontSizeProperty, 12.0));
		style.Setters.Add(new Setter(ToolTip.HasDropShadowProperty, false));
		return style;
	}

	/// <summary>Slim rounded dark scrollbar (thumb only, no arrow buttons) for the dark windows.</summary>
	public static Style DarkScrollBarStyle()
	{
		const string xaml = @"
<Style TargetType='ScrollBar' xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
  <Setter Property='Width' Value='10'/>
  <Setter Property='MinWidth' Value='10'/>
  <Setter Property='Template'>
    <Setter.Value>
      <ControlTemplate TargetType='ScrollBar'>
        <Border Background='Transparent' Padding='2'>
          <Track Name='PART_Track' IsDirectionReversed='True'>
            <Track.DecreaseRepeatButton>
              <RepeatButton Command='ScrollBar.PageUpCommand' Focusable='False' Opacity='0'/>
            </Track.DecreaseRepeatButton>
            <Track.Thumb>
              <Thumb>
                <Thumb.Template>
                  <ControlTemplate TargetType='Thumb'>
                    <Border Name='Bd' CornerRadius='3' Background='#6EFFFFFF'/>
                    <ControlTemplate.Triggers>
                      <Trigger Property='IsMouseOver' Value='True'>
                        <Setter TargetName='Bd' Property='Background' Value='#AAFFFFFF'/>
                      </Trigger>
                    </ControlTemplate.Triggers>
                  </ControlTemplate>
                </Thumb.Template>
              </Thumb>
            </Track.Thumb>
            <Track.IncreaseRepeatButton>
              <RepeatButton Command='ScrollBar.PageDownCommand' Focusable='False' Opacity='0'/>
            </Track.IncreaseRepeatButton>
          </Track>
        </Border>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";
		return (Style)System.Windows.Markup.XamlReader.Parse(xaml);
	}

	private static ImageSource _logoCache;

	/// <summary>Largest frame of the embedded FPen.ico, for headers and window icons.</summary>
	public static ImageSource Logo
	{
		get
		{
			if (_logoCache != null)
			{
				return _logoCache;
			}
			try
			{
				using Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("FPen.ico");
				if (s == null)
				{
					return null;
				}
				IconBitmapDecoder decoder = new IconBitmapDecoder(s, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
				BitmapFrame frame = decoder.Frames.OrderByDescending(f => f.PixelWidth).First();
				frame.Freeze();
				_logoCache = frame;
			}
			catch (Exception)
			{
				_logoCache = null;
			}
			return _logoCache;
		}
	}

	public static Image LogoImage(double size)
	{
		Image img = new Image { Width = size, Height = size, Source = Logo, Stretch = Stretch.Uniform };
		RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
		return img;
	}
}
