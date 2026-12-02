# FPen — Screen Annotation & Presentation Tool

**FPen** is a lightweight Windows desktop screen annotation and presentation application created by **Febin Ani**. Draw, highlight, stamp step numbers, type notes, and sketch directly over any window, browser, IDE, or presentation.

---

## Download & Install

Download the latest release from **[GitHub Releases](https://github.com/febin-ani/FPen/releases/latest)**:

- **Installer (Recommended)**: [`FPen-Setup.exe`](FPen-Setup.exe) (~130 KB)
  - Installs cleanly to `%LOCALAPPDATA%\Programs\FPen` (no admin prompt required)
  - Includes option to **launch FPen automatically at Windows startup**
  - Creates Desktop & Start Menu shortcuts and registers in **Windows Settings → Installed Apps** for one-click uninstall
- **Portable Standalone**: [`FPen.exe`](FPen.exe) (~88 KB) — run directly without installing

**Requirements**: Windows 10 / Windows 11 (x64) with built-in .NET Framework 4.x & WPF.

---

## Key Features

- **Windows Startup Integration**: Enable auto-start during setup or toggle **Start with Windows** anytime from the system tray icon menu.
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

## Silent Install / Uninstall Flags (`FPen-Setup.exe`)

```powershell
# Silent install with Windows startup enabled
FPen-Setup.exe --silent --startup

# Silent uninstall (removes startup key, shortcuts, and installed files)
FPen-Setup.exe --uninstall --silent
```

---

## Publisher & Binary Checksums (v1.2.0)

- **Author / Publisher**: Febin Ani (`CN=Febin Ani, O=Febin Ani, E=feb.in1434@gmail.com`)
- **Signature**: SHA-256 Authenticode signed & RFC 3161 DigiCert timestamped
- **`FPen-Setup.exe` SHA-256**: `c4270201a62906916601908143929470163b04882cc366e6f2bcccfcff83cc67`
- **`FPen.exe` SHA-256**: `8b53c8b38b347288553ff0e9f42f6759654b2eca2cbb4eeab25072a2e7169afa`
