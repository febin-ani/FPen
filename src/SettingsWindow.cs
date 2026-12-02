using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace FPen
{
    public class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Width = 500;
            Height = 540;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Topmost = true;
            ShowInTaskbar = true;
            Title = "FPen Settings & Shortcuts";

            InitializeUI();
        }

        private void InitializeUI()
        {
            var card = new Border();
            card.Background = new SolidColorBrush(Color.FromRgb(22, 22, 28)); // Apple Dark surface
            card.BorderBrush = new SolidColorBrush(Color.FromArgb(140, 75, 75, 90));
            card.BorderThickness = new Thickness(1.5);
            card.CornerRadius = new CornerRadius(18);
            card.Padding = new Thickness(26);
            card.Effect = new DropShadowEffect
            {
                BlurRadius = 28,
                ShadowDepth = 6,
                Opacity = 0.65,
                Color = Colors.Black
            };

            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Content
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Footer

            // Header
            var header = new DockPanel();
            header.Margin = new Thickness(0, 0, 0, 18);

            var closeBtn = new Button();
            closeBtn.Content = "✕";
            closeBtn.Foreground = new SolidColorBrush(Color.FromRgb(180, 180, 195));
            closeBtn.FontSize = 14;
            closeBtn.Width = 30;
            closeBtn.Height = 30;
            closeBtn.Background = Brushes.Transparent;
            closeBtn.BorderThickness = new Thickness(0);
            closeBtn.Cursor = Cursors.Hand;
            closeBtn.Click += (s, e) => Close();
            DockPanel.SetDock(closeBtn, Dock.Right);
            header.Children.Add(closeBtn);

            var titleStack = new StackPanel();
            var title = new TextBlock();
            title.Text = "FPen - Screen Annotator";
            title.FontSize = 20;
            title.FontWeight = FontWeights.Bold;
            title.Foreground = Brushes.White;
            titleStack.Children.Add(title);

            var subtitle = new TextBlock();
            subtitle.Text = "Rebuilt with full feature parity & modern enhancements";
            subtitle.FontSize = 12;
            subtitle.Foreground = new SolidColorBrush(Color.FromRgb(150, 150, 170));
            subtitle.Margin = new Thickness(0, 3, 0, 0);
            titleStack.Children.Add(subtitle);

            header.Children.Add(titleStack);
            Grid.SetRow(header, 0);
            mainGrid.Children.Add(header);

            // Shortcuts & Features list
            var scroll = new ScrollViewer();
            scroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            var listStack = new StackPanel();

            AddSectionHeader(listStack, "GLOBAL KEYBOARD SHORTCUTS");
            AddShortcutItem(listStack, "Ctrl + Alt + C", "Cursor / Click-through Mode (Interact with apps)");
            AddShortcutItem(listStack, "Ctrl + Alt + P", "Pen Tool (Freehand ink)");
            AddShortcutItem(listStack, "Ctrl + Alt + H", "Highlighter (Translucent overlay)");
            AddShortcutItem(listStack, "Ctrl + Alt + E", "Eraser Tool");
            AddShortcutItem(listStack, "Ctrl + Alt + L", "Straight Line (Shift for 45°/90° snap)");
            AddShortcutItem(listStack, "Ctrl + Alt + A", "Directed Arrow Pointer");
            AddShortcutItem(listStack, "Ctrl + Alt + R", "Rectangle / Box (Shift for square)");
            AddShortcutItem(listStack, "Ctrl + Alt + T", "Inline Text Note");
            AddShortcutItem(listStack, "Ctrl + Alt + F", "Fading Ink (Disappears in 1.5s)");
            AddShortcutItem(listStack, "Ctrl + Alt + W", "Toggle Whiteboard Mode");
            AddShortcutItem(listStack, "Ctrl + Alt + B", "Toggle Blackboard Mode");
            AddShortcutItem(listStack, "Ctrl + Alt + S", "Screen Snip to Clipboard");
            AddShortcutItem(listStack, "Ctrl + Alt + Z", "Undo last stroke / shape");
            AddShortcutItem(listStack, "Ctrl + Alt + Y", "Redo");
            AddShortcutItem(listStack, "Ctrl + Alt + K", "Clear All Ink on Screen");
            AddShortcutItem(listStack, "Ctrl + Alt + V", "Toggle Hide/Show Ink (Eye)");
            AddShortcutItem(listStack, "Ctrl + Alt + D", "Collapse / Expand Floating Toolbar");

            AddSectionHeader(listStack, "SPECIAL FEATURES BEYOND EPIC PEN");
            AddFeatureItem(listStack, "Numbered Step Badges", "Click anywhere to stamp ①, ②, ③ badges for guides & tutorials.");
            AddFeatureItem(listStack, "Interactive Laser Pointer", "Smooth glowing neon spotlight tracking cursor for live presentations.");
            AddFeatureItem(listStack, "Multi-Monitor Coverage", "Covers all connected displays seamlessly in a unified virtual coordinate space.");
            AddFeatureItem(listStack, "Instant Screen Snipping", "Drag region with dimensions counter, copied directly to Windows Clipboard.");
            AddFeatureItem(listStack, "Natural Stroke Smoothing", "2-pass Gaussian smoothing removes mouse jitter while preserving natural curves.");
            AddFeatureItem(listStack, "Signed Native Executable", "Digitally signed standalone Windows WPF executable with PerMonitorV2 DPI support.");

            scroll.Content = listStack;
            Grid.SetRow(scroll, 1);
            mainGrid.Children.Add(scroll);

            // Footer
            var footer = new Border();
            footer.Margin = new Thickness(0, 18, 0, 0);
            var okBtn = new Button();
            okBtn.Content = "Close";
            okBtn.Width = 110;
            okBtn.Height = 34;
            okBtn.HorizontalAlignment = HorizontalAlignment.Right;
            okBtn.Background = new SolidColorBrush(Color.FromRgb(0, 122, 255));
            okBtn.Foreground = Brushes.White;
            okBtn.FontWeight = FontWeights.SemiBold;
            okBtn.BorderThickness = new Thickness(0);
            okBtn.Cursor = Cursors.Hand;
            okBtn.Click += (s, e) => Close();
            footer.Child = okBtn;

            Grid.SetRow(footer, 2);
            mainGrid.Children.Add(footer);

            card.Child = mainGrid;
            Content = card;

            // Allow dragging dialog
            MouseDown += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                {
                    DragMove();
                }
            };
        }

        private void AddSectionHeader(StackPanel parent, string title)
        {
            var tb = new TextBlock();
            tb.Text = title;
            tb.FontSize = 11;
            tb.FontWeight = FontWeights.Bold;
            tb.Foreground = new SolidColorBrush(Color.FromRgb(0, 122, 255));
            tb.Margin = new Thickness(0, 14, 0, 8);
            parent.Children.Add(tb);
        }

        private void AddShortcutItem(StackPanel parent, string keyCombo, string description)
        {
            var sp = new DockPanel();
            sp.Margin = new Thickness(0, 3, 0, 3);

            var keyBadge = new Border();
            keyBadge.Background = new SolidColorBrush(Color.FromArgb(45, 255, 255, 255));
            keyBadge.BorderBrush = new SolidColorBrush(Color.FromArgb(80, 255, 255, 255));
            keyBadge.BorderThickness = new Thickness(1);
            keyBadge.CornerRadius = new CornerRadius(5);
            keyBadge.Padding = new Thickness(7, 3, 7, 3);
            keyBadge.MinWidth = 110;
            DockPanel.SetDock(keyBadge, Dock.Left);

            var keyText = new TextBlock();
            keyText.Text = keyCombo;
            keyText.Foreground = new SolidColorBrush(Color.FromRgb(245, 245, 255));
            keyText.FontWeight = FontWeights.SemiBold;
            keyText.FontSize = 11;
            keyText.HorizontalAlignment = HorizontalAlignment.Center;
            keyBadge.Child = keyText;
            sp.Children.Add(keyBadge);

            var descText = new TextBlock();
            descText.Text = description;
            descText.Foreground = new SolidColorBrush(Color.FromRgb(200, 200, 215));
            descText.FontSize = 12;
            descText.Margin = new Thickness(12, 0, 0, 0);
            descText.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(descText);

            parent.Children.Add(sp);
        }

        private void AddFeatureItem(StackPanel parent, string name, string description)
        {
            var sp = new StackPanel();
            sp.Margin = new Thickness(0, 5, 0, 5);

            var title = new TextBlock();
            title.Text = "★ " + name;
            title.FontWeight = FontWeights.SemiBold;
            title.Foreground = new SolidColorBrush(Color.FromRgb(52, 199, 89));
            title.FontSize = 12;
            sp.Children.Add(title);

            var desc = new TextBlock();
            desc.Text = description;
            desc.Foreground = new SolidColorBrush(Color.FromRgb(165, 165, 180));
            desc.FontSize = 11;
            desc.Margin = new Thickness(14, 2, 0, 0);
            sp.Children.Add(desc);

            parent.Children.Add(sp);
        }
    }
}
