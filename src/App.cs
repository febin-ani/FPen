using System;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace FPen;

public class App : Application
{
	private const string MutexName = "FPen_SingleInstance_Mutex_9921";

	private const string ActivateEventName = "FPen_Activate_Event_9921";

	private static Mutex _appMutex;

	private static EventWaitHandle _activateEvent;

	private DrawingSettings _settings;

	private DrawingSurfaceWindow _surface;

	private ToolbarWindow _toolbar;

	private HotKeyManager _hotkeyManager;

	private TrayIconManager _trayManager;

	private SettingsWindow _settingsWindow;

	private bool _exiting;

	[STAThread]
	public static void Main(string[] args)
	{
		_appMutex = new Mutex(initiallyOwned: true, MutexName, out var createdNew);
		if (!createdNew)
		{
			// Already running: ask the first instance to bring its toolbar back instead of silently exiting.
			try
			{
				using EventWaitHandle handle = EventWaitHandle.OpenExisting(ActivateEventName);
				handle.Set();
			}
			catch (Exception)
			{
			}
			return;
		}
		_activateEvent = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, ActivateEventName);
		App app = new App();
		app.InitializeComponent();
		app.Run();
	}

	public void InitializeComponent()
	{
		base.ShutdownMode = ShutdownMode.OnExplicitShutdown;
		base.Resources[typeof(System.Windows.Controls.ToolTip)] = FPenShared.Ui.DarkToolTipStyle();
		base.Resources[typeof(System.Windows.Controls.Primitives.ScrollBar)] = FPenShared.Ui.DarkScrollBarStyle();
	}

	protected override void OnStartup(StartupEventArgs e)
	{
		base.OnStartup(e);
		_settings = new DrawingSettings();
		UserPrefs.Load(_settings, out double? left, out double? top, out bool collapsed);
		_surface = new DrawingSurfaceWindow(_settings);
		_surface.Show();
		_toolbar = new ToolbarWindow(_settings, _surface);
		_toolbar.Owner = _surface;
		_toolbar.RestorePosition(left, top);
		_toolbar.Show();
		if (collapsed)
		{
			_toolbar.CollapseToolbar();
		}
		_toolbar.SettingsRequested += OpenSettings;
		_toolbar.SaveScreenshotRequested += SaveScreenshot;
		_surface.NotificationRequested += _toolbar.ShowToast;
		IntPtr handle = new WindowInteropHelper(_surface).Handle;
		_hotkeyManager = new HotKeyManager(handle);
		_hotkeyManager.RegisterDefaults();
		_hotkeyManager.HotkeyPressed += OnHotkeyPressed;
		_trayManager = new TrayIconManager(_toolbar, _surface, _settings);
		_trayManager.ExitRequested += ExitApplication;
		_trayManager.SettingsRequested += OpenSettings;
		_trayManager.SaveScreenshotRequested += SaveScreenshot;
		if (_hotkeyManager.FailedHotkeys.Count > 0)
		{
			_toolbar.ShowToast("Shortcut in use by another app: " + string.Join(", ", _hotkeyManager.FailedHotkeys));
		}
		StartActivationListener();
	}

	private void StartActivationListener()
	{
		Thread listener = new Thread((ThreadStart)delegate
		{
			while (true)
			{
				try
				{
					_activateEvent.WaitOne();
				}
				catch (Exception)
				{
					return;
				}
				if (_exiting)
				{
					return;
				}
				base.Dispatcher.BeginInvoke((Action)delegate
				{
					_toolbar.ExpandToolbar();
					_toolbar.Show();
					_toolbar.Topmost = false;
					_toolbar.Topmost = true;
					_toolbar.ShowToast("FPen is already running");
				});
			}
		});
		listener.IsBackground = true;
		listener.Name = "FPen activation listener";
		listener.Start();
	}

	private void OpenSettings()
	{
		if (_settingsWindow != null)
		{
			_settingsWindow.Activate();
			return;
		}
		_settingsWindow = new SettingsWindow();
		_settingsWindow.Closed += delegate
		{
			_settingsWindow = null;
		};
		_settingsWindow.Show();
		_settingsWindow.Activate();
	}

	private void SaveScreenshot()
	{
		// Hide the toolbar for a frame so the saved image shows only the screen and the annotations.
		bool wasVisible = _toolbar.IsVisible;
		_toolbar.Hide();
		DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150.0) };
		timer.Tick += delegate
		{
			timer.Stop();
			string message;
			try
			{
				string path = _surface.SaveFullScreenshot();
				message = "Saved to Pictures\\FPen\\" + System.IO.Path.GetFileName(path);
			}
			catch (Exception ex)
			{
				message = "Screenshot failed: " + ex.Message;
			}
			if (wasVisible)
			{
				_toolbar.Show();
			}
			_toolbar.ShowToast(message);
		};
		timer.Start();
	}

	private void SelectTool(ToolMode mode, string name)
	{
		_toolbar.SelectTool(mode);
		_toolbar.ShowToast(name);
	}

	private void OnHotkeyPressed(HotkeyAction action)
	{
		if (_surface.IsSnipping && action != HotkeyAction.ScreenSnip)
		{
			_surface.CancelSnipping();
		}
		switch (action)
		{
		case HotkeyAction.ToolCursor:
			SelectTool(ToolMode.Cursor, "Cursor (click-through)");
			break;
		case HotkeyAction.ToolPen:
			SelectTool(ToolMode.Pen, "Pen");
			break;
		case HotkeyAction.ToolHighlighter:
			SelectTool(ToolMode.Highlighter, "Highlighter");
			break;
		case HotkeyAction.ToolEraser:
			SelectTool(ToolMode.Eraser, "Eraser");
			break;
		case HotkeyAction.ToolLine:
			SelectTool(ToolMode.Line, "Line");
			break;
		case HotkeyAction.ToolArrow:
			SelectTool(ToolMode.Arrow, "Arrow");
			break;
		case HotkeyAction.ToolRectangle:
			SelectTool(ToolMode.Rectangle, "Rectangle");
			break;
		case HotkeyAction.ToolEllipse:
			SelectTool(ToolMode.Ellipse, "Ellipse");
			break;
		case HotkeyAction.ToolText:
			SelectTool(ToolMode.Text, "Text");
			break;
		case HotkeyAction.ToolFadingInk:
			SelectTool(ToolMode.FadingInk, "Fading Ink");
			break;
		case HotkeyAction.ToolNumberedStep:
			SelectTool(ToolMode.NumberedStep, "Numbered Steps (next: " + _settings.NextStepNumber + ")");
			break;
		case HotkeyAction.ToolLaserPointer:
			SelectTool(ToolMode.LaserPointer, "Laser Pointer");
			break;
		case HotkeyAction.ToggleWhiteboard:
			_settings.CurrentBoard = ((_settings.CurrentBoard != BoardMode.Whiteboard) ? BoardMode.Whiteboard : BoardMode.Transparent);
			_surface.ApplySettings();
			_toolbar.UpdateActiveToolUI();
			_toolbar.ShowToast((_settings.CurrentBoard == BoardMode.Whiteboard) ? "Whiteboard Mode" : "Desktop Mode");
			break;
		case HotkeyAction.ToggleBlackboard:
			_settings.CurrentBoard = ((_settings.CurrentBoard != BoardMode.Blackboard) ? BoardMode.Blackboard : BoardMode.Transparent);
			_surface.ApplySettings();
			_toolbar.UpdateActiveToolUI();
			_toolbar.ShowToast((_settings.CurrentBoard == BoardMode.Blackboard) ? "Blackboard Mode" : "Desktop Mode");
			break;
		case HotkeyAction.ScreenSnip:
			if (_surface.IsSnipping)
			{
				_surface.CancelSnipping();
			}
			else
			{
				_surface.StartSnipping();
			}
			break;
		case HotkeyAction.SaveScreenshot:
			SaveScreenshot();
			break;
		case HotkeyAction.Undo:
			_surface.Undo();
			break;
		case HotkeyAction.Redo:
			_surface.Redo();
			break;
		case HotkeyAction.ClearAll:
			_surface.ClearAll();
			_toolbar.ShowToast("Cleared  ·  Ctrl+Alt+Z to undo");
			break;
		case HotkeyAction.ToggleInkVisibility:
			_surface.ToggleInkVisibility();
			_toolbar.SyncInkVisibility();
			_toolbar.ShowToast(_settings.IsInkVisible ? "Ink Visible" : "Ink Hidden");
			break;
		case HotkeyAction.ToggleToolbar:
			_toolbar.ToggleCollapse();
			break;
		default:
		{
			int index = action - HotkeyAction.Color1;
			if (index >= 0 && index < 8 && index < AppPalette.Colors.Count)
			{
				ColorItem item = AppPalette.Colors[index];
				_toolbar.SetColor(item.Color);
				_toolbar.ShowToast("Color: " + item.Name);
			}
			break;
		}
		}
	}

	public void ExitApplication()
	{
		if (_exiting)
		{
			return;
		}
		_exiting = true;
		if (_toolbar != null)
		{
			UserPrefs.Save(_settings, _toolbar.Left, _toolbar.Top, _toolbar.IsCollapsed);
		}
		if (_hotkeyManager != null)
		{
			_hotkeyManager.Dispose();
			_hotkeyManager = null;
		}
		if (_trayManager != null)
		{
			_trayManager.Dispose();
			_trayManager = null;
		}
		if (_activateEvent != null)
		{
			_activateEvent.Set();
			_activateEvent.Dispose();
			_activateEvent = null;
		}
		if (_appMutex != null)
		{
			try
			{
				_appMutex.ReleaseMutex();
			}
			catch (ApplicationException)
			{
			}
			_appMutex.Dispose();
			_appMutex = null;
		}
		Shutdown();
	}

	protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
	{
		// Windows sign-out / shutdown: persist preferences and remove the tray icon cleanly.
		ExitApplication();
		base.OnSessionEnding(e);
	}

	protected override void OnExit(ExitEventArgs e)
	{
		ExitApplication();
		base.OnExit(e);
	}
}
