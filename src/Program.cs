using System;
using System.Threading;
using System.Windows;
using System.Windows.Interop;

namespace FPen
{
    public class App : Application
    {
        private static Mutex _appMutex;
        private DrawingSettings _settings;
        private DrawingSurfaceWindow _surface;
        private ToolbarWindow _toolbar;
        private HotKeyManager _hotkeyManager;
        private TrayIconManager _trayManager;

        [STAThread]
        public static void Main(string[] args)
        {
            bool createdNew;
            _appMutex = new Mutex(true, "FPen_SingleInstance_Mutex_9921", out createdNew);
            if (!createdNew)
            {
                // Another instance is already running; exit gracefully without a blocking modal dialog
                return;
            }

            var app = new App();
            app.InitializeComponent();
            app.Run();
        }

        public void InitializeComponent()
        {
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _settings = new DrawingSettings();

            // 1. Surface Window
            _surface = new DrawingSurfaceWindow(_settings);
            _surface.Show();

            // 2. Toolbar Window (Owned by Surface so it never falls behind)
            _toolbar = new ToolbarWindow(_settings, _surface);
            _toolbar.Owner = _surface;
            _toolbar.Show();

            _toolbar.SettingsRequested += () =>
            {
                var settingsWin = new SettingsWindow();
                settingsWin.ShowDialog();
            };

            // 3. Hotkeys
            IntPtr surfaceHwnd = new WindowInteropHelper(_surface).Handle;
            _hotkeyManager = new HotKeyManager(surfaceHwnd);
            _hotkeyManager.RegisterDefaults();
            _hotkeyManager.HotkeyPressed += OnHotkeyPressed;

            // 4. System Tray
            _trayManager = new TrayIconManager(_toolbar, _surface, _settings);
            _trayManager.ExitRequested += ExitApplication;
        }

        private void OnHotkeyPressed(HotkeyAction action)
        {
            switch (action)
            {
                case HotkeyAction.ToolCursor:
                    _toolbar.SelectTool(ToolMode.Cursor);
                    break;
                case HotkeyAction.ToolPen:
                    _toolbar.SelectTool(ToolMode.Pen);
                    break;
                case HotkeyAction.ToolHighlighter:
                    _toolbar.SelectTool(ToolMode.Highlighter);
                    break;
                case HotkeyAction.ToolEraser:
                    _toolbar.SelectTool(ToolMode.Eraser);
                    break;
                case HotkeyAction.ToolLine:
                    _toolbar.SelectTool(ToolMode.Line);
                    break;
                case HotkeyAction.ToolArrow:
                    _toolbar.SelectTool(ToolMode.Arrow);
                    break;
                case HotkeyAction.ToolRectangle:
                    _toolbar.SelectTool(ToolMode.Rectangle);
                    break;
                case HotkeyAction.ToolText:
                    _toolbar.SelectTool(ToolMode.Text);
                    break;
                case HotkeyAction.ToolFadingInk:
                    _toolbar.SelectTool(ToolMode.FadingInk);
                    break;
                case HotkeyAction.ToggleWhiteboard:
                    _settings.CurrentBoard = (_settings.CurrentBoard == BoardMode.Whiteboard) ? BoardMode.Transparent : BoardMode.Whiteboard;
                    _surface.ApplySettings();
                    _toolbar.UpdateActiveToolUI();
                    _toolbar.ShowToast(_settings.CurrentBoard == BoardMode.Whiteboard ? "Whiteboard Mode" : "Desktop Mode");
                    break;
                case HotkeyAction.ToggleBlackboard:
                    _settings.CurrentBoard = (_settings.CurrentBoard == BoardMode.Blackboard) ? BoardMode.Transparent : BoardMode.Blackboard;
                    _surface.ApplySettings();
                    _toolbar.UpdateActiveToolUI();
                    _toolbar.ShowToast(_settings.CurrentBoard == BoardMode.Blackboard ? "Blackboard Mode" : "Desktop Mode");
                    break;
                case HotkeyAction.ScreenSnip:
                    _surface.StartSnipping();
                    break;
                case HotkeyAction.Undo:
                    _surface.Undo();
                    break;
                case HotkeyAction.Redo:
                    _surface.Redo();
                    break;
                case HotkeyAction.ClearAll:
                    _surface.ClearAll();
                    break;
                case HotkeyAction.ToggleInkVisibility:
                    _surface.ToggleInkVisibility();
                    _toolbar.ShowToast(_settings.IsInkVisible ? "Ink Visible" : "Ink Hidden");
                    break;
                case HotkeyAction.ToggleToolbar:
                    _toolbar.ToggleCollapse();
                    break;
            }
        }

        public void ExitApplication()
        {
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

            if (_appMutex != null)
            {
                _appMutex.ReleaseMutex();
                _appMutex.Dispose();
                _appMutex = null;
            }

            Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            ExitApplication();
            base.OnExit(e);
        }
    }
}
