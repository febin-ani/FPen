using System;
using System.Windows;
using System.Windows.Ink;

namespace FPen;

public class FadingItem
{
	public Stroke Stroke { get; set; }

	public UIElement Element { get; set; }

	public DateTime CreatedAt { get; set; }

	public double DurationMs { get; set; }
}
