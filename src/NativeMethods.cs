using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FPen;

public static class NativeMethods
{
	public struct POINT
	{
		public int X;

		public int Y;
	}

	public const int WS_EX_TRANSPARENT = 32;

	public const int WS_EX_LAYERED = 524288;

	public const int WS_EX_TOOLWINDOW = 128;

	public const int WS_EX_NOACTIVATE = 134217728;

	public const int GWL_EXSTYLE = -20;

	public const int GWL_STYLE = -16;

	public const uint SWP_NOMOVE = 2u;

	public const uint SWP_NOSIZE = 1u;

	public const uint SWP_NOZORDER = 4u;

	public const uint SWP_FRAMECHANGED = 32u;

	public const uint SWP_NOACTIVATE = 16u;

	public const int WM_HOTKEY = 786;

	public const uint MOD_ALT = 1u;

	public const uint MOD_CONTROL = 2u;

	public const uint MOD_SHIFT = 4u;

	public const uint MOD_WIN = 8u;

	public const uint MOD_NOREPEAT = 16384u;

	public const int SM_XVIRTUALSCREEN = 76;

	public const int SM_YVIRTUALSCREEN = 77;

	public const int SM_CXVIRTUALSCREEN = 78;

	public const int SM_CYVIRTUALSCREEN = 79;

	public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

	public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int GetSystemMetrics(int nIndex);

	[DllImport("user32.dll", EntryPoint = "GetWindowLong")]
	private static extern IntPtr GetWindowLong32(IntPtr hWnd, int nIndex);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
	private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

	public static IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex)
	{
		if (IntPtr.Size == 8)
		{
			return GetWindowLongPtr64(hWnd, nIndex);
		}
		return GetWindowLong32(hWnd, nIndex);
	}

	[DllImport("user32.dll", EntryPoint = "SetWindowLong")]
	private static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
	private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	public static IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
	{
		if (IntPtr.Size == 8)
		{
			return SetWindowLongPtr64(hWnd, nIndex, dwNewLong);
		}
		return new IntPtr(SetWindowLong32(hWnd, nIndex, dwNewLong.ToInt32()));
	}

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetCursorPos(out POINT lpPoint);

	public static void SetClickThrough(IntPtr hwnd, bool clickThrough)
	{
		long num = GetWindowLongPtr(hwnd, -20).ToInt64();
		num = ((!clickThrough) ? (num & -33) : (num | 0x80020));
		SetWindowLongPtr(hwnd, -20, new IntPtr(num));
		SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, 55u);
	}

	public static Rectangle GetVirtualScreenBounds()
	{
		int systemMetrics = GetSystemMetrics(76);
		int systemMetrics2 = GetSystemMetrics(77);
		int systemMetrics3 = GetSystemMetrics(78);
		int systemMetrics4 = GetSystemMetrics(79);
		if (systemMetrics3 <= 0 || systemMetrics4 <= 0)
		{
			return Screen.PrimaryScreen.Bounds;
		}
		return new Rectangle(systemMetrics, systemMetrics2, systemMetrics3, systemMetrics4);
	}

	public static Bitmap CaptureScreenRegion(Rectangle region)
	{
		Bitmap bitmap = new Bitmap(region.Width, region.Height, PixelFormat.Format32bppArgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.CopyFromScreen(region.Left, region.Top, 0, 0, region.Size, CopyPixelOperation.SourceCopy);
		return bitmap;
	}
}
