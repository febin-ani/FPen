using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Win32;

namespace FPen;

public class TrayIconManager : IDisposable
{
	private const string RunRegistryPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	private const string AppRegistryName = "FPen";

	private readonly NotifyIcon _notifyIcon;

	private readonly ToolbarWindow _toolbar;

	private readonly DrawingSurfaceWindow _surface;

	private readonly DrawingSettings _settings;

	public event Action ExitRequested;

	public event Action SettingsRequested;

	public event Action SaveScreenshotRequested;

	private readonly Icon _icon;

	public TrayIconManager(ToolbarWindow toolbar, DrawingSurfaceWindow surface, DrawingSettings settings)
	{
		_toolbar = toolbar;
		_surface = surface;
		_settings = settings;
		_notifyIcon = new NotifyIcon();
		_notifyIcon.Text = "FPen " + FPenShared.AppInfo.Version + " - Screen Annotator";
		_icon = LoadTrayIcon();
		_notifyIcon.Icon = _icon;
		_notifyIcon.Visible = true;
		NotifyIcon notifyIcon = _notifyIcon;
		EventHandler value = delegate
		{
			_toolbar.ToggleCollapse();
		};
		notifyIcon.DoubleClick += value;

		BuildContextMenu();
	}

	/// <summary>The FPen logo from the exe's embedded icon, at the tray's small-icon size.</summary>
	private static Icon LoadTrayIcon()
	{
		try
		{
			using System.IO.Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("FPen.ico");
			if (stream != null)
			{
				return new Icon(stream, SystemInformation.SmallIconSize);
			}
		}
		catch (Exception)
		{
		}
		return SystemIcons.Application;
	}

	private void BuildContextMenu()
	{
		ContextMenuStrip menu = new ContextMenuStrip();
		menu.Items.Add(new ToolStripMenuItem("Show Toolbar", null, delegate
		{
			_toolbar.ExpandToolbar();
			_toolbar.Show();
		}));
		menu.Items.Add(new ToolStripSeparator());
		menu.Items.Add(new ToolStripMenuItem("Cursor Mode (Click-Through)", null, delegate
		{
			_toolbar.SelectTool(ToolMode.Cursor);
		}));
		menu.Items.Add(new ToolStripMenuItem("Pen Tool", null, delegate
		{
			_toolbar.SelectTool(ToolMode.Pen);
		}));
		ToolStripMenuItem whiteboard = new ToolStripMenuItem("Whiteboard", null, delegate
		{
			ToggleBoard(BoardMode.Whiteboard);
		});
		ToolStripMenuItem blackboard = new ToolStripMenuItem("Blackboard", null, delegate
		{
			ToggleBoard(BoardMode.Blackboard);
		});
		menu.Items.Add(whiteboard);
		menu.Items.Add(blackboard);
		menu.Items.Add(new ToolStripSeparator());
		menu.Items.Add(new ToolStripMenuItem("Save Screenshot to Pictures", null, delegate
		{
			this.SaveScreenshotRequested?.Invoke();
		}));
		menu.Items.Add(new ToolStripMenuItem("Reset Step Counter", null, delegate
		{
			_settings.NextStepNumber = 1;
			_toolbar.ShowToast("Step counter reset to 1");
		}));
		menu.Items.Add(new ToolStripMenuItem("Clear All Ink", null, delegate
		{
			_surface.ClearAll();
		}));
		menu.Items.Add(new ToolStripSeparator());
		menu.Items.Add(new ToolStripMenuItem("Settings && Shortcuts...", null, delegate
		{
			this.SettingsRequested?.Invoke();
		}));
		ToolStripMenuItem itemStartup = new ToolStripMenuItem("Start with Windows");
		itemStartup.CheckOnClick = true;
		itemStartup.CheckedChanged += delegate
		{
			SetStartupEnabled(itemStartup.Checked);
		};
		menu.Items.Add(itemStartup);
		menu.Items.Add(new ToolStripSeparator());
		menu.Items.Add(new ToolStripMenuItem("Exit FPen", null, delegate
		{
			this.ExitRequested?.Invoke();
		}));
		menu.Opening += delegate
		{
			whiteboard.Checked = _settings.CurrentBoard == BoardMode.Whiteboard;
			blackboard.Checked = _settings.CurrentBoard == BoardMode.Blackboard;
			itemStartup.Checked = IsStartupEnabled();
		};
		_notifyIcon.ContextMenuStrip = menu;
	}

	private void ToggleBoard(BoardMode mode)
	{
		_settings.CurrentBoard = (_settings.CurrentBoard == mode) ? BoardMode.Transparent : mode;
		_surface.ApplySettings();
		_toolbar.UpdateActiveToolUI();
	}

	public static bool IsStartupEnabledPublic()
	{
		return IsStartupEnabled();
	}

	public static void SetStartupEnabledPublic(bool enable)
	{
		SetStartupEnabled(enable);
	}

	private static bool IsStartupEnabled()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", writable: false);
			return registryKey != null && registryKey.GetValue("FPen") != null;
		}
		catch
		{
			return false;
		}
	}

	private static void SetStartupEnabled(bool enable)
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);
			if (registryKey != null)
			{
				if (enable)
				{
					string fileName = Process.GetCurrentProcess().MainModule.FileName;
					registryKey.SetValue("FPen", "\"" + fileName + "\"");
				}
				else
				{
					registryKey.DeleteValue("FPen", throwOnMissingValue: false);
				}
			}
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		if (_notifyIcon != null)
		{
			_notifyIcon.Visible = false;
			_notifyIcon.Dispose();
		}
		_icon?.Dispose();
	}
}
