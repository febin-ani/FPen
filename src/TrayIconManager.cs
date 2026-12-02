using System;
using System.Drawing;
using System.Windows.Forms;

namespace FPen
{
    public class TrayIconManager : IDisposable
    {
        private readonly NotifyIcon _notifyIcon;
        private readonly ToolbarWindow _toolbar;
        private readonly DrawingSurfaceWindow _surface;
        private readonly DrawingSettings _settings;

        public event Action ExitRequested;

        public TrayIconManager(ToolbarWindow toolbar, DrawingSurfaceWindow surface, DrawingSettings settings)
        {
            _toolbar = toolbar;
            _surface = surface;
            _settings = settings;

            _notifyIcon = new NotifyIcon();
            _notifyIcon.Text = "FPen - Screen Annotator";
            _notifyIcon.Icon = GenerateDefaultIcon();
            _notifyIcon.Visible = true;

            _notifyIcon.DoubleClick += (s, e) =>
            {
                _toolbar.ToggleCollapse();
            };

            BuildContextMenu();
        }

        private Icon GenerateDefaultIcon()
        {
            // Generate dynamic high-contrast 32x32 icon (Pencil/Pen symbol)
            Bitmap bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(System.Drawing.Color.Transparent);

                // Blue background circle
                using (var brush = new SolidBrush(System.Drawing.Color.FromArgb(0, 122, 255)))
                {
                    g.FillEllipse(brush, 2, 2, 28, 28);
                }

                // White pen shape
                using (var pen = new System.Drawing.Pen(System.Drawing.Color.White, 3))
                {
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    g.DrawLine(pen, 9, 21, 21, 9);
                }
                using (var brush = new SolidBrush(System.Drawing.Color.White))
                {
                    System.Drawing.Point[] tip = new System.Drawing.Point[]
                    {
                        new System.Drawing.Point(8, 24),
                        new System.Drawing.Point(8, 20),
                        new System.Drawing.Point(12, 24)
                    };
                    g.FillPolygon(brush, tip);
                }
            }
            return Icon.FromHandle(bmp.GetHicon());
        }

        private void BuildContextMenu()
        {
            var menu = new ContextMenuStrip();

            var itemShow = new ToolStripMenuItem("Show Toolbar", null, (s, e) =>
            {
                _toolbar.ExpandToolbar();
            });
            menu.Items.Add(itemShow);

            menu.Items.Add(new ToolStripSeparator());

            var itemCursor = new ToolStripMenuItem("Cursor Mode (Click-Through)", null, (s, e) =>
            {
                _toolbar.SelectTool(ToolMode.Cursor);
            });
            menu.Items.Add(itemCursor);

            var itemPen = new ToolStripMenuItem("Pen Tool", null, (s, e) =>
            {
                _toolbar.SelectTool(ToolMode.Pen);
            });
            menu.Items.Add(itemPen);

            var itemWhiteboard = new ToolStripMenuItem("Whiteboard", null, (s, e) =>
            {
                _settings.CurrentBoard = BoardMode.Whiteboard;
                _surface.ApplySettings();
                _toolbar.UpdateActiveToolUI();
            });
            menu.Items.Add(itemWhiteboard);

            var itemClear = new ToolStripMenuItem("Clear All Ink", null, (s, e) =>
            {
                _surface.ClearAll();
            });
            menu.Items.Add(itemClear);

            menu.Items.Add(new ToolStripSeparator());

            var itemSettings = new ToolStripMenuItem("Settings & Hotkeys...", null, (s, e) =>
            {
                var win = new SettingsWindow();
                win.ShowDialog();
            });
            menu.Items.Add(itemSettings);

            menu.Items.Add(new ToolStripSeparator());

            var itemExit = new ToolStripMenuItem("Exit FPen", null, (s, e) =>
            {
                if (ExitRequested != null)
                {
                    ExitRequested();
                }
            });
            menu.Items.Add(itemExit);

            _notifyIcon.ContextMenuStrip = menu;
        }

        public void Dispose()
        {
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
            }
        }
    }
}
