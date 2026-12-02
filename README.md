# FPen — Screen Annotation & Presentation Tool

[![Release](https://img.shields.io/github/v/release/febin-ani/FPen?color=007AFF&label=Latest%20Release)](https://github.com/febin-ani/FPen/releases/latest)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011%20(x64)-blue)](https://github.com/febin-ani/FPen/releases/latest)
[![Runtime](https://img.shields.io/badge/.NET%20Framework-4.x%20WPF-512BD4)](https://github.com/febin-ani/FPen)

**FPen** is a lightweight, fast Windows desktop screen annotation and presentation utility built by **Febin Ani**. Draw smooth freehand ink, highlight key regions, place borderless floating text, stamp numbered tutorial steps, use a laser spotlight, switch between transparent desktop and Whiteboard/Blackboard modes, and capture DPI-accurate screenshots directly over any open application, browser, IDE, or slide deck.

---

## Download & Install (v1.3.0)

Get the latest binaries from **[GitHub Releases](https://github.com/febin-ani/FPen/releases/latest)**:

- **Windows Installer (Recommended)**: [`FPen-Setup.exe`](FPen-Setup.exe) (~132 KB)
  - Installs cleanly per-user to `%LOCALAPPDATA%\Programs\FPen` (no admin UAC prompt required)
  - Includes an option to **launch FPen automatically at Windows startup**
  - Creates Desktop & Start Menu shortcuts and registers in **Windows Settings → Installed Apps** for one-click uninstall
- **Portable Standalone**: [`FPen.exe`](FPen.exe) (~90 KB) — run directly with zero installation

**System Requirements**: Windows 10 or Windows 11 (x64) with built-in .NET Framework 4.x & WPF.

---

## Key Features

- **Borderless Floating Text Tool**: Clean, transparent typography (`Segoe UI`) with subtle contrast drop shadow — zero box borders, background fills, or placeholder clutter. Click anywhere to type immediately, drag to reposition, or press `Enter`/`Esc` to commit.
- **Windows Startup Integration**: Enable auto-start during setup or toggle **Start with Windows** anytime from the system tray icon menu.
- **Compact Obsidian Floating Toolbar (`66 × 297 px`)**: Sleek dual-column dockable toolbar that stays anchored in place and collapses cleanly into a compact top pill handle (`43 px` height).
- **Natural 2-Pass Gaussian Ink Smoothing**: Filters high-frequency mouse jitter and gently rounds jerky corners into smooth, natural curves while anchoring start/end points.
- **Click-Through Cursor Mode**: Instantly switch between annotating the screen and interacting normally with applications underneath (`WS_EX_TRANSPARENT`).
- **Complete Ink & Shape Eraser**: Erase both freehand strokes and vector shapes/text annotations on touch, with full multi-level Undo & Redo.
- **Multi-Monitor Virtual Overlay**: Covers all connected monitors seamlessly with Per-Monitor v2 DPI awareness.
- **Crisp Box Selection UI**: High-contrast `#007AFF` solid box active states with custom vector icons, a 14-color palette, and 4 stroke thickness presets.

---

## Tools & Keyboard Shortcuts

| Tool / Action | Global Shortcut | Description |
| :--- | :---: | :--- |
| **Cursor Mode (Click-Through)** | `Ctrl + Alt + C` | Pass mouse clicks directly through to windows underneath |
| **Freehand Pen** | `Ctrl + Alt + P` | Smooth hardware-accelerated ink with natural curve smoothing |
| **Highlighter** | `Ctrl + Alt + H` | Wide translucent overlay ink |
| **Eraser** | `Ctrl + Alt + E` | Touch-erase ink strokes, shapes, text, and step badges |
| **Straight Line** | `Ctrl + Alt + L` | Draw lines (hold `Shift` for 45°/90° angle snap) |
| **Arrow Pointer** | `Ctrl + Alt + A` | Draw dynamic vector arrows |
| **Rectangle & Ellipse** | `Ctrl + Alt + R` | Draw boxes and ellipses (hold `Shift` for square/circle) |
| **Borderless Text Note** | `Ctrl + Alt + T` | Click anywhere to type clean floating text (`Shift+Enter` for new line) |
| **Numbered Step Stamp** | Toolbar | Auto-incrementing `1, 2, 3...` badges for tutorials & walkthroughs |
| **Fading Ink (Laser Ink)** | `Ctrl + Alt + F` | Strokes automatically fade out after 1.5 seconds |
| **Laser Pointer Spotlight** | Toolbar | Glowing cursor-tracking spotlight for live presentations |
| **Whiteboard Mode** | `Ctrl + Alt + W` | Instant full-screen clean white backdrop |
| **Blackboard Mode** | `Ctrl + Alt + B` | Instant full-screen matte dark chalkboard backdrop |
| **Screen Snip to Clipboard** | `Ctrl + Alt + S` | Drag any region to copy a DPI-accurate screenshot to clipboard |
| **Undo / Redo** | `Ctrl + Alt + Z` / `Y` | Step backward or forward across strokes, shapes, text, and erasures |
| **Hide / Show Ink** | `Ctrl + Alt + V` | Temporarily toggle visibility of all annotations |
| **Clear All** | `Ctrl + Alt + K` | Clear the entire canvas (recoverable via Undo) |
| **Collapse / Expand Toolbar** | `Ctrl + Alt + D` | Minimize or restore the floating toolbar in place |

---

## Silent Install / Uninstall (`FPen-Setup.exe`)

```powershell
# Silent install with Windows startup enabled
FPen-Setup.exe --silent --startup

# Silent uninstall (removes startup key, shortcuts, and installed files)
FPen-Setup.exe --uninstall --silent
```

---

## Changelog

- **v1.3.0** — Redesigned text tool with clean borderless transparent typography and contrast shadow; updated installer and portable builds.
- **v1.2.0** — Added `FPen-Setup.exe` Windows installer with **Launch at Windows startup** option, Desktop/Start Menu shortcuts, Windows Installed Apps uninstaller, and tray **Start with Windows** toggle.
- **v1.1.0** — Initial signed standalone release with compact floating toolbar, 2-pass Gaussian smoothing, shape & ink eraser with Undo, multi-monitor overlay, and high-DPI snipping.

---

## Publisher & Binary Checksums (v1.3.0)

- **Author / Publisher**: Febin Ani (`CN=Febin Ani, O=Febin Ani`)
- **Signature**: SHA-256 Authenticode signed & RFC 3161 DigiCert timestamped
- **`FPen-Setup.exe` SHA-256**: `4ea458b54d5d4f23dcdcc2c1c8064335d5622fe241e663b37198a110b2b9acc2`
- **`FPen.exe` SHA-256**: `aac5614fe6643d4036b5aa4a5372ece8a692b09b7759a33908d46f8373e3cc83`
