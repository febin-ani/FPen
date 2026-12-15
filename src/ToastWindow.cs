using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace FPen;

/// <summary>Small click-through, non-activating notification pill shown at the bottom of the screen.</summary>
public class ToastWindow : Window
{
	private readonly TextBlock _text;

	private readonly DispatcherTimer _hideTimer;

	public ToastWindow()
	{
		base.WindowStyle = WindowStyle.None;
		base.AllowsTransparency = true;
		base.Background = Brushes.Transparent;
		base.Topmost = true;
		base.ShowInTaskbar = false;
		base.ShowActivated = false;
		base.Focusable = false;
		base.IsHitTestVisible = false;
		base.SizeToContent = SizeToContent.WidthAndHeight;
		base.Title = "FPen Notification";
		base.Opacity = 0.0;
		Border pill = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(238, 24, 24, 32)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(110, 90, 90, 110)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(18.0),
			Padding = new Thickness(16.0, 8.0, 18.0, 8.0),
			Margin = new Thickness(16.0),
			Effect = new DropShadowEffect { BlurRadius = 16.0, ShadowDepth = 3.0, Opacity = 0.5, Color = Colors.Black }
		};
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal };
		Image logo = FPenShared.Ui.LogoImage(18.0);
		logo.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
		row.Children.Add(logo);
		_text = new TextBlock
		{
			Foreground = Brushes.White,
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		};
		row.Children.Add(_text);
		pill.Child = row;
		base.Content = pill;
		_hideTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1600.0) };
		_hideTimer.Tick += delegate
		{
			_hideTimer.Stop();
			DoubleAnimation fade = new DoubleAnimation(0.0, TimeSpan.FromMilliseconds(260.0));
			fade.Completed += delegate
			{
				if (base.Opacity < 0.01)
				{
					Hide();
				}
			};
			BeginAnimation(UIElement.OpacityProperty, fade);
		};
		base.SourceInitialized += delegate
		{
			IntPtr hwnd = new WindowInteropHelper(this).Handle;
			long ex = NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.GWL_EXSTYLE).ToInt64();
			ex |= NativeMethods.WS_EX_TRANSPARENT | NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_LAYERED;
			NativeMethods.SetWindowLongPtr(hwnd, NativeMethods.GWL_EXSTYLE, new IntPtr(ex));
		};
	}

	public void ShowMessage(string message)
	{
		_text.Text = message;
		if (!base.IsVisible)
		{
			Show();
		}
		UpdateLayout();
		Rect area = SystemParameters.WorkArea;
		base.Left = area.Left + (area.Width - base.ActualWidth) / 2.0;
		base.Top = area.Bottom - base.ActualHeight - 40.0;
		BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(140.0)));
		_hideTimer.Stop();
		_hideTimer.Start();
	}
}
