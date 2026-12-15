using System.Collections.Generic;
using System.Windows.Media;

namespace FPen;

public static class AppPalette
{
	public static readonly List<ColorItem> Colors = new List<ColorItem>
	{
		new ColorItem("Crimson Red", Color.FromRgb(byte.MaxValue, 45, 85), "#FF2D55"),
		new ColorItem("Sunset Orange", Color.FromRgb(byte.MaxValue, 149, 0), "#FF9500"),
		new ColorItem("Amber Gold", Color.FromRgb(byte.MaxValue, 204, 0), "#FFCC00"),
		new ColorItem("Emerald Green", Color.FromRgb(52, 199, 89), "#34C759"),
		new ColorItem("Sky Cyan", Color.FromRgb(50, 173, 230), "#32ADE6"),
		new ColorItem("Royal Blue", Color.FromRgb(0, 122, byte.MaxValue), "#007AFF"),
		new ColorItem("Deep Purple", Color.FromRgb(175, 82, 222), "#AF52DE"),
		new ColorItem("Hot Pink", Color.FromRgb(byte.MaxValue, 45, 136), "#FF2D88"),
		new ColorItem("Pure White", Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue), "#FFFFFF"),
		new ColorItem("Neutral Gray", Color.FromRgb(142, 142, 147), "#8E8E93"),
		new ColorItem("Matte Black", Color.FromRgb(28, 28, 30), "#1C1C1E"),
		new ColorItem("Lime", Color.FromRgb(48, 209, 88), "#30D158"),
		new ColorItem("Coral", Color.FromRgb(byte.MaxValue, 107, 74), "#FF6B4A"),
		new ColorItem("Electric Indigo", Color.FromRgb(88, 86, 214), "#5856D6")
	};
}
