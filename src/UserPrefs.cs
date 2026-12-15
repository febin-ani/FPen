using System;
using System.Windows.Media;
using Microsoft.Win32;

namespace FPen;

/// <summary>Remembers colour, stroke size and toolbar placement between launches (HKCU\Software\FPen).</summary>
public static class UserPrefs
{
	private const string KeyPath = "Software\\FPen";

	public static void Load(DrawingSettings settings, out double? toolbarLeft, out double? toolbarTop, out bool collapsed)
	{
		toolbarLeft = null;
		toolbarTop = null;
		collapsed = false;
		try
		{
			using RegistryKey key = Registry.CurrentUser.OpenSubKey(KeyPath, writable: false);
			if (key == null)
			{
				return;
			}
			if (key.GetValue("Color") is int argb)
			{
				settings.CurrentColor = Color.FromArgb(255, (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb);
			}
			if (double.TryParse(key.GetValue("Thickness") as string, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double t) && t >= 1.0 && t <= 40.0)
			{
				settings.StrokeThickness = t;
			}
			if (double.TryParse(key.GetValue("ToolbarLeft") as string, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double l))
			{
				toolbarLeft = l;
			}
			if (double.TryParse(key.GetValue("ToolbarTop") as string, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double tp))
			{
				toolbarTop = tp;
			}
			collapsed = key.GetValue("Collapsed") is int c && c != 0;
		}
		catch (Exception)
		{
		}
	}

	public static void Save(DrawingSettings settings, double toolbarLeft, double toolbarTop, bool collapsed)
	{
		try
		{
			using RegistryKey key = Registry.CurrentUser.CreateSubKey(KeyPath);
			Color c = settings.CurrentColor;
			key.SetValue("Color", (c.R << 16) | (c.G << 8) | c.B, RegistryValueKind.DWord);
			key.SetValue("Thickness", settings.StrokeThickness.ToString(System.Globalization.CultureInfo.InvariantCulture));
			if (!double.IsNaN(toolbarLeft) && !double.IsNaN(toolbarTop))
			{
				key.SetValue("ToolbarLeft", toolbarLeft.ToString(System.Globalization.CultureInfo.InvariantCulture));
				key.SetValue("ToolbarTop", toolbarTop.ToString(System.Globalization.CultureInfo.InvariantCulture));
			}
			key.SetValue("Collapsed", collapsed ? 1 : 0, RegistryValueKind.DWord);
		}
		catch (Exception)
		{
		}
	}
}
