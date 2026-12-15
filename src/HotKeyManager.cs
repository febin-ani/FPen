using System;
using System.Collections.Generic;
using System.Windows.Interop;

namespace FPen;

public class HotKeyManager : IDisposable
{
	private HwndSource _source;

	private readonly IntPtr _windowHandle;

	private readonly Dictionary<int, HotkeyAction> _registeredHotkeys = new Dictionary<int, HotkeyAction>();

	public event Action<HotkeyAction> HotkeyPressed;

	public HotKeyManager(IntPtr windowHandle)
	{
		_windowHandle = windowHandle;
		_source = HwndSource.FromHwnd(_windowHandle);
		if (_source != null)
		{
			_source.AddHook(HwndHook);
		}
	}

	/// <summary>Human-readable names of shortcuts that could not be registered (already owned by another app).</summary>
	public List<string> FailedHotkeys { get; } = new List<string>();

	public void RegisterDefaults()
	{
		const uint ctrlAlt = NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT;
		const uint ctrlAltShift = ctrlAlt | NativeMethods.MOD_SHIFT;
		Register(HotkeyAction.ToolCursor, ctrlAlt, 'C');
		Register(HotkeyAction.ToolPen, ctrlAlt, 'P');
		Register(HotkeyAction.ToolHighlighter, ctrlAlt, 'H');
		Register(HotkeyAction.ToolEraser, ctrlAlt, 'E');
		Register(HotkeyAction.ToolLine, ctrlAlt, 'L');
		Register(HotkeyAction.ToolArrow, ctrlAlt, 'A');
		Register(HotkeyAction.ToolRectangle, ctrlAlt, 'R');
		Register(HotkeyAction.ToolText, ctrlAlt, 'T');
		Register(HotkeyAction.ToolFadingInk, ctrlAlt, 'F');
		Register(HotkeyAction.ToggleWhiteboard, ctrlAlt, 'W');
		Register(HotkeyAction.ToggleBlackboard, ctrlAlt, 'B');
		Register(HotkeyAction.ScreenSnip, ctrlAlt, 'S');
		Register(HotkeyAction.Undo, ctrlAlt, 'Z');
		Register(HotkeyAction.Redo, ctrlAlt, 'Y');
		Register(HotkeyAction.ClearAll, ctrlAlt, 'K');
		Register(HotkeyAction.ToggleInkVisibility, ctrlAlt, 'V');
		Register(HotkeyAction.ToggleToolbar, ctrlAlt, 'D');
		Register(HotkeyAction.ToolEllipse, ctrlAlt, 'O');
		Register(HotkeyAction.ToolNumberedStep, ctrlAlt, 'N');
		Register(HotkeyAction.ToolLaserPointer, ctrlAlt, 'X');
		Register(HotkeyAction.SaveScreenshot, ctrlAltShift, 'S');
		for (int i = 0; i < 8; i++)
		{
			Register(HotkeyAction.Color1 + i, ctrlAlt, (uint)('1' + i));
		}
	}

	private bool Register(HotkeyAction action, uint modifiers, uint vk)
	{
		int id = (int)action;
		bool flag = NativeMethods.RegisterHotKey(_windowHandle, id, modifiers, vk);
		if (flag)
		{
			_registeredHotkeys[id] = action;
		}
		else
		{
			FailedHotkeys.Add((((modifiers & NativeMethods.MOD_SHIFT) != 0) ? "Ctrl+Alt+Shift+" : "Ctrl+Alt+") + (char)vk);
		}
		return flag;
	}

	private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		if (msg == 786)
		{
			int key = wParam.ToInt32();
			if (_registeredHotkeys.TryGetValue(key, out var value))
			{
				if (this.HotkeyPressed != null)
				{
					this.HotkeyPressed(value);
				}
				handled = true;
			}
		}
		return IntPtr.Zero;
	}

	public void Dispose()
	{
		foreach (KeyValuePair<int, HotkeyAction> registeredHotkey in _registeredHotkeys)
		{
			NativeMethods.UnregisterHotKey(_windowHandle, registeredHotkey.Key);
		}
		_registeredHotkeys.Clear();
		if (_source != null)
		{
			_source.RemoveHook(HwndHook);
			_source = null;
		}
	}
}
