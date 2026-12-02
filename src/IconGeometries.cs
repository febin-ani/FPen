using System.Windows.Media;

namespace FPen
{
    public static class IconGeometries
    {
        // Cursor / Mouse Arrow pointer
        public static readonly Geometry Cursor = Geometry.Parse("M3,2 L3,20 L7.5,15.5 L12,22 L14.5,20.5 L10,14 L16,14 Z");

        // Pen / Pencil
        public static readonly Geometry Pen = Geometry.Parse("M14.06,2.94 C14.45,2.55 15.08,2.55 15.47,2.94 L17.06,4.53 C17.45,4.92 17.45,5.55 17.06,5.94 L7.88,15.12 L4,16 L4.88,12.12 L14.06,2.94 Z M13.5,6.5 L15.5,8.5");

        // Highlighter / Marker
        public static readonly Geometry Highlighter = Geometry.Parse("M18.5,4.5 L15.5,1.5 L7,10 L10,13 L18.5,4.5 Z M5,12 L8,15 L4,19 L2,18 Z");

        // Eraser
        public static readonly Geometry Eraser = Geometry.Parse("M15.14,3.00 C14.36,2.22 13.09,2.22 12.31,3.00 L2.70,12.61 C1.92,13.39 1.92,14.66 2.70,15.44 L6.26,19.00 L18.00,19.00 L18.00,17.00 L10.50,17.00 L17.55,9.95 C18.33,9.17 18.33,7.90 17.55,7.12 L15.14,3.00 Z");

        // Shapes composite icon (square + circle + triangle)
        public static readonly Geometry Shapes = Geometry.Parse("M2,2 L10,2 L10,10 L2,10 Z M15,10 C17.76,10 20,7.76 20,5 C20,2.24 17.76,0 15,0 C12.24,0 10,2.24 10,5 C10,7.76 12.24,10 15,10 Z M8,13 L2,21 L14,21 Z");

        // Straight Line
        public static readonly Geometry Line = Geometry.Parse("M3,17 L17,3 L19,5 L5,19 Z");

        // Arrow
        public static readonly Geometry Arrow = Geometry.Parse("M4,16 L12,8 L12,4 L20,12 L12,20 L12,16 L4,16 Z");

        // Rectangle / Box
        public static readonly Geometry Rectangle = Geometry.Parse("M3,4 L19,4 C20.1,4 21,4.9 21,6 L21,16 C21,17.1 20.1,18 19,18 L3,18 C1.9,18 1,17.1 1,16 L1,6 C1,4.9 1.9,4 3,4 Z M3,6 L3,16 L19,16 L19,6 Z");

        // Ellipse / Circle
        public static readonly Geometry Ellipse = Geometry.Parse("M11,2 C15.97,2 20,6.03 20,11 C20,15.97 15.97,20 11,20 C6.03,20 2,15.97 2,11 C2,6.03 6.03,2 11,2 Z M11,4 C7.13,4 4,7.13 4,11 C4,14.87 7.13,18 11,18 C14.87,18 18,14.87 18,11 C18,7.13 14.87,4 11,4 Z");

        // Text Note
        public static readonly Geometry Text = Geometry.Parse("M4,4 L18,4 L18,7 L12.5,7 L12.5,18 L9.5,18 L9.5,7 L4,7 Z");

        // Numbered Step Badge Stamp (circle with '1')
        public static readonly Geometry NumberedStep = Geometry.Parse("M11,2 C15.97,2 20,6.03 20,11 C20,15.97 15.97,20 11,20 C6.03,20 2,15.97 2,11 C2,6.03 6.03,2 11,2 Z M10,7 L10,8.5 L11,8.5 L11,15 L12.5,15 L12.5,7 Z");

        // Sparkle / Fading Ink
        public static readonly Geometry Sparkle = Geometry.Parse("M10,2 L12,7 L17,9 L12,11 L10,16 L8,11 L3,9 L8,7 Z M16,14 L17,17 L20,18 L17,19 L16,22 L15,19 L12,18 L15,17 Z");

        // Laser Pointer
        public static readonly Geometry Laser = Geometry.Parse("M11,2 C15.97,2 20,6.03 20,11 C20,15.97 15.97,20 11,20 C6.03,20 2,15.97 2,11 C2,6.03 6.03,2 11,2 Z M11,8 C12.65,8 14,9.35 14,11 C14,12.65 12.65,14 11,14 C9.35,14 8,12.65 8,11 C8,9.35 9.35,8 11,8 Z");

        // Board (Screen / White / Black board)
        public static readonly Geometry Board = Geometry.Parse("M3,3 L19,3 C20.1,3 21,3.9 21,5 L21,15 C21,16.1 20.1,17 19,17 L3,17 C1.9,17 1,16.1 1,15 L1,5 C1,3.9 1.9,3 3,3 Z M3,5 L3,15 L19,15 L19,5 Z M7,19 L15,19 L15,21 L7,21 Z");

        // Camera / Snipping Tool
        public static readonly Geometry Camera = Geometry.Parse("M4,6 L6.5,3 L13.5,3 L16,6 L18,6 C19.1,6 20,6.9 20,8 L20,17 C20,18.1 19.1,19 18,19 L4,19 C2.9,19 2,18.1 2,17 L2,8 C2,6.9 2.9,6 4,6 Z M11,8 C8.79,8 7,9.79 7,12 C7,14.21 8.79,16 11,16 C13.21,16 15,14.21 15,12 C15,9.79 13.21,8 11,8 Z");

        // Undo
        public static readonly Geometry Undo = Geometry.Parse("M12,5 L12,1 L5,7 L12,13 L12,9 C16,9 19,11 20,16 C19,10 16,5 12,5 Z");

        // Redo
        public static readonly Geometry Redo = Geometry.Parse("M10,5 L10,1 L17,7 L10,13 L10,9 C6,9 3,11 2,16 C3,10 6,5 10,5 Z");

        // Eye (Hide / Show ink)
        public static readonly Geometry Eye = Geometry.Parse("M11,4 C5.5,4 1.5,8.5 0,11 C1.5,13.5 5.5,18 11,18 C16.5,18 20.5,13.5 22,11 C20.5,8.5 16.5,4 11,4 Z M11,15 C8.8,15 7,13.2 7,11 C7,8.8 8.8,7 11,7 C13.2,7 15,8.8 15,11 C15,13.2 13.2,15 11,15 Z M11,9 C9.9,9 9,9.9 9,11 C9,12.1 9.9,13 11,13 C12.1,13 13,12.1 13,11 C13,9.9 12.1,9 11,9 Z");

        // Trash Can (Clear Canvas)
        public static readonly Geometry Trash = Geometry.Parse("M6,6 L7,18 C7,19.1 7.9,20 9,20 L13,20 C14.1,20 15,19.1 15,18 L16,6 Z M4,4 L18,4 L15,1 L7,1 Z");

        // Settings / Gear
        public static readonly Geometry Settings = Geometry.Parse("M18,10.5 L19.8,9.2 C20,9 20,8.7 19.8,8.5 L18.1,5.5 C17.9,5.3 17.6,5.2 17.4,5.3 L15.2,6.1 C14.6,5.6 13.9,5.2 13.1,4.9 L12.8,2.6 C12.7,2.3 12.5,2.1 12.2,2.1 L8.8,2.1 C8.5,2.1 8.3,2.3 8.2,2.6 L7.9,4.9 C7.1,5.2 6.4,5.6 5.8,6.1 L3.6,5.3 C3.4,5.2 3.1,5.3 2.9,5.5 L1.2,8.5 C1,8.7 1,9 1.2,9.2 L3,10.5 C2.9,10.8 2.9,11.2 2.9,11.5 C2.9,11.8 2.9,12.2 3,12.5 L1.2,13.8 C1,14 1,14.3 1.2,14.5 L2.9,17.5 C3.1,17.7 3.4,17.8 3.6,17.7 L5.8,16.9 C6.4,17.4 7.1,17.8 7.9,18.1 L8.2,20.4 C8.3,20.7 8.5,20.9 8.8,20.9 L12.2,20.9 C12.5,20.9 12.7,20.7 12.8,20.4 L13.1,18.1 C13.9,17.8 14.6,17.4 15.2,16.9 L17.4,17.7 C17.6,17.8 17.9,17.7 18.1,17.5 L19.8,14.5 C20,14.3 20,14 19.8,13.8 L18,12.5 C18.1,12.2 18.1,11.8 18.1,11.5 C18.1,11.2 18.1,10.8 18,10.5 Z M10.5,14.5 C8.8,14.5 7.5,13.2 7.5,11.5 C7.5,9.8 8.8,8.5 10.5,8.5 C12.2,8.5 13.5,9.8 13.5,11.5 C13.5,13.2 12.2,14.5 10.5,14.5 Z");

        // Chevron Up (Collapse)
        public static readonly Geometry ChevronUp = Geometry.Parse("M4,13 L10,7 L16,13 L14.5,14.5 L10,10 L5.5,14.5 Z");

        // Chevron Down (Expand)
        public static readonly Geometry ChevronDown = Geometry.Parse("M4,7 L10,13 L16,7 L14.5,5.5 L10,10 L5.5,5.5 Z");
    }
}
