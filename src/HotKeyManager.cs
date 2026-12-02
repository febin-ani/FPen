using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Interop;

namespace FPen
{
    public enum HotkeyAction
    {
        ToolCursor = 1,
        ToolPen,
        ToolHighlighter,
        ToolEraser,
        ToolLine,
        ToolArrow,
        ToolRectangle,
        ToolText,
        ToolFadingInk,
        ToggleWhiteboard,
        ToggleBlackboard,
        ScreenSnip,
        Undo,
        Redo,
        ClearAll,
        ToggleInkVisibility,
        ToggleToolbar
    }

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

        public void RegisterDefaults()
        {
            uint ctrlAlt = NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT;

            // Tools
            Register((int)HotkeyAction.ToolCursor, ctrlAlt, (uint)Keys.C);
            Register((int)HotkeyAction.ToolPen, ctrlAlt, (uint)Keys.P);
            Register((int)HotkeyAction.ToolHighlighter, ctrlAlt, (uint)Keys.H);
            Register((int)HotkeyAction.ToolEraser, ctrlAlt, (uint)Keys.E);
            Register((int)HotkeyAction.ToolLine, ctrlAlt, (uint)Keys.L);
            Register((int)HotkeyAction.ToolArrow, ctrlAlt, (uint)Keys.A);
            Register((int)HotkeyAction.ToolRectangle, ctrlAlt, (uint)Keys.R);
            Register((int)HotkeyAction.ToolText, ctrlAlt, (uint)Keys.T);
            Register((int)HotkeyAction.ToolFadingInk, ctrlAlt, (uint)Keys.F);

            // Boards & Snip
            Register((int)HotkeyAction.ToggleWhiteboard, ctrlAlt, (uint)Keys.W);
            Register((int)HotkeyAction.ToggleBlackboard, ctrlAlt, (uint)Keys.B);
            Register((int)HotkeyAction.ScreenSnip, ctrlAlt, (uint)Keys.S);

            // Actions
            Register((int)HotkeyAction.Undo, ctrlAlt, (uint)Keys.Z);
            Register((int)HotkeyAction.Redo, ctrlAlt, (uint)Keys.Y);
            Register((int)HotkeyAction.ClearAll, ctrlAlt, (uint)Keys.K);
            Register((int)HotkeyAction.ToggleInkVisibility, ctrlAlt, (uint)Keys.V);
            Register((int)HotkeyAction.ToggleToolbar, ctrlAlt, (uint)Keys.D);
        }

        private bool Register(int id, uint modifiers, uint vk)
        {
            bool success = NativeMethods.RegisterHotKey(_windowHandle, id, modifiers, vk);
            if (success)
            {
                _registeredHotkeys[id] = (HotkeyAction)id;
            }
            return success;
        }

        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == NativeMethods.WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                HotkeyAction action;
                if (_registeredHotkeys.TryGetValue(id, out action))
                {
                    if (HotkeyPressed != null)
                    {
                        HotkeyPressed(action);
                    }
                    handled = true;
                }
            }
            return IntPtr.Zero;
        }

        public void Dispose()
        {
            foreach (var kvp in _registeredHotkeys)
            {
                NativeMethods.UnregisterHotKey(_windowHandle, kvp.Key);
            }
            _registeredHotkeys.Clear();

            if (_source != null)
            {
                _source.RemoveHook(HwndHook);
                _source = null;
            }
        }
    }
}
