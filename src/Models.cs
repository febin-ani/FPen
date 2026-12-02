using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace FPen
{
    public enum ToolMode
    {
        Cursor,         // Click-through to desktop
        Pen,            // Freehand opaque ink
        Highlighter,    // Semi-transparent ink
        Eraser,         // Erase strokes and shapes
        Line,           // Straight line
        Arrow,          // Arrow with pointer head
        Rectangle,      // Rectangle / Box
        Ellipse,        // Circle / Ellipse
        Text,           // Inline text note
        NumberedStep,   // Numbered circular badge (1, 2, 3...)
        FadingInk,      // Ink that fades away after 1.5s
        LaserPointer    // Pulsing glowing dot tracking cursor
    }

    public enum EraserType
    {
        Stroke,         // Erase entire stroke on touch
        Point           // Erase part of stroke
    }

    public enum BoardMode
    {
        Transparent,    // Normal desktop
        Whiteboard,     // Clean white backdrop
        Blackboard      // Dark matte chalkboard
    }

    public class ColorItem
    {
        public string Name { get; set; }
        public Color Color { get; set; }
        public string Hex { get; set; }

        public ColorItem(string name, Color color, string hex)
        {
            Name = name;
            Color = color;
            Hex = hex;
        }
    }

    public static class AppPalette
    {
        public static readonly List<ColorItem> Colors = new List<ColorItem>
        {
            new ColorItem("Crimson Red", Color.FromRgb(255, 45, 85), "#FF2D55"),
            new ColorItem("Sunset Orange", Color.FromRgb(255, 149, 0), "#FF9500"),
            new ColorItem("Amber Gold", Color.FromRgb(255, 204, 0), "#FFCC00"),
            new ColorItem("Emerald Green", Color.FromRgb(52, 199, 89), "#34C759"),
            new ColorItem("Sky Cyan", Color.FromRgb(50, 173, 230), "#32ADE6"),
            new ColorItem("Royal Blue", Color.FromRgb(0, 122, 255), "#007AFF"),
            new ColorItem("Deep Purple", Color.FromRgb(175, 82, 222), "#AF52DE"),
            new ColorItem("Hot Pink", Color.FromRgb(255, 45, 136), "#FF2D88"),
            new ColorItem("Pure White", Color.FromRgb(255, 255, 255), "#FFFFFF"),
            new ColorItem("Neutral Gray", Color.FromRgb(142, 142, 147), "#8E8E93"),
            new ColorItem("Matte Black", Color.FromRgb(28, 28, 30), "#1C1C1E"),
            new ColorItem("Lime", Color.FromRgb(48, 209, 88), "#30D158"),
            new ColorItem("Coral", Color.FromRgb(255, 107, 74), "#FF6B4A"),
            new ColorItem("Electric Indigo", Color.FromRgb(88, 86, 214), "#5856D6")
        };
    }

    public class DrawingSettings
    {
        public ToolMode CurrentTool { get; set; }
        public BoardMode CurrentBoard { get; set; }
        public Color CurrentColor { get; set; }
        public double StrokeThickness { get; set; }
        public bool IsInkVisible { get; set; }
        public int NextStepNumber { get; set; }

        public DrawingSettings()
        {
            CurrentTool = ToolMode.Pen;
            CurrentBoard = BoardMode.Transparent;
            CurrentColor = Color.FromRgb(255, 45, 85); // Vivid Crimson default
            StrokeThickness = 4.0;
            IsInkVisible = true;
            NextStepNumber = 1;
        }
    }
}
