# FPen — Screen Annotation & Presentation Tool

**FPen** is a lightweight, standalone Windows desktop screen annotation and presentation utility created by **Febin Ani**. Draw, highlight, stamp step numbers, type notes, and sketch freely directly over any desktop window, browser, IDE, or presentation — with a single portable executable (`FPen.exe`) and zero installation required.

---

## Download

Download the latest release directly from the **[GitHub Releases](https://github.com/febin-ani/FPen/releases/latest)** page or run [`FPen.exe`](FPen.exe) directly.

- **Platform**: Windows 10 / Windows 11 (x64)
- **Requirements**: None (uses built-in Windows .NET Framework 4.x & WPF)
- **Footprint**: Single portable `.exe` (~87 KB), Per-Monitor DPI v2 aware

---

## Key Features

- **Compact Obsidian Floating Toolbar (`66 × 297 px`)**: Sleek dual-column dockable toolbar that stays anchored in place and collapses cleanly into a compact top pill handle (`43 px` height).
- **Natural 2-Pass Gaussian Ink Smoothing**: Filters high-frequency mouse jitter and gently rounds jerky corners into smooth, natural curves while anchoring endpoints.
- **Click-Through Cursor Mode**: Instantly toggle between drawing on screen and interacting normally with applications underneath.
- **Complete Ink & Shape Eraser**: Erase both freehand strokes and vector shapes/text annotations on touch, with full multi-level Undo & Redo.
- **Multi-Monitor Virtual Overlay**: Spans seamlessly across all connected monitors with Per-Monitor v2 DPI scaling.
- **Crisp Box Selection UI**: High-contrast `#007AFF` solid box active states with vector iconography and a 14-color palette + 4 stroke thickness presets.

---

## Tools & Keyboard Shortcuts

| Tool / Action | Global Shortcut | Description |
| :--- | :---: | :--- |
| **Cursor Mode (Click-Through)** | `Ctrl + Alt + C` | Pass mouse clicks directly through to windows underneath |
| **Freehand Pen** | `Ctrl + Alt + P` | Smooth hardware-accelerated ink with natural curve smoothing |
| **Highlighter** | `Ctrl + Alt + H` | Wide translucent overlay ink |
| **Eraser** | `Ctrl + Alt + E` | Touch-erase ink strokes, shapes, text boxes, and step badges |
| **Straight Line** | `Ctrl + Alt + L` | Draw lines (hold `Shift` for 45°/90° angle snap) |
| **Arrow Pointer** | `Ctrl + Alt + A` | Draw dynamic vector arrows |
| **Rectangle & Ellipse** | `Ctrl + Alt + R` | Draw boxes and ellipses (hold `Shift` for square/circle) |
| **Inline Text Note** | `Ctrl + Alt + T` | Click anywhere on screen to type editable annotations |
| **Numbered Step Stamp** | Toolbar | Auto-incrementing `1, 2, 3...` badges for tutorials & walkthroughs |
| **Fading Ink (Laser Ink)** | `Ctrl + Alt + F` | Strokes automatically fade out after 1.5 seconds |
| **Laser Pointer Spotlight** | Toolbar | Glowing cursor-tracking spotlight for live presentations |
| **Whiteboard Mode** | `Ctrl + Alt + W` | Instant full-screen clean white backdrop |
| **Blackboard Mode** | `Ctrl + Alt + B` | Instant full-screen matte dark chalkboard backdrop |
| **Screen Snip to Clipboard** | `Ctrl + Alt + S` | Drag any region to copy a DPI-accurate screenshot to clipboard |
| **Undo / Redo** | `Ctrl + Alt + Z` / `Y` | Step backward or forward across strokes, shapes, and erasures |
| **Hide / Show Ink** | `Ctrl + Alt + V` | Temporarily toggle visibility of all annotations |
| **Clear All** | `Ctrl + Alt + K` | Clear the entire canvas (recoverable via Undo) |
| **Collapse / Expand Toolbar** | `Ctrl + Alt + D` | Minimize or restore the floating toolbar in place |

---

## Quick Start

1. Download **`FPen.exe`** from **[Releases](https://github.com/febin-ani/FPen/releases/latest)**.
2. Double-click **`FPen.exe`** to launch — the floating toolbar appears in the top-right corner and a tray icon appears in your Windows notification area.
3. Drag the top grip bar to reposition the toolbar anywhere, or right-click the **FPen** system tray icon to exit.

---

## Publisher & Binary Details

- **Author / Publisher**: Febin Ani (`CN=Febin Ani, O=Febin Ani, E=feb.in1434@gmail.com`)
- **Version**: `1.1.0.0`
- **Signature**: SHA-256 Authenticode signed & RFC 3161 DigiCert timestamped
- **SHA-256**: `411ed969f8b2c24c573932a4110e4345cd1f9267deab8e16a9f190e7fb789b0a`
