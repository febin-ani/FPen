<p align="center"><img src="assets/FPen.png" width="128" alt="FPen logo"></p>

# FPen — Screen Annotation & Presentation Tool

[![Release](https://img.shields.io/github/v/release/febin-ani/FPen?color=007AFF&label=Latest%20Release)](https://github.com/febin-ani/FPen/releases/latest)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011%20(x64)-blue)](https://github.com/febin-ani/FPen/releases/latest)
[![Runtime](https://img.shields.io/badge/.NET%20Framework-4.x%20WPF-512BD4)](https://github.com/febin-ani/FPen)

**FPen** is a lightweight, fast Windows desktop screen annotation and presentation utility built by **Febin Ani**. Draw smooth freehand ink, highlight key regions, place borderless floating text, stamp numbered tutorial steps, use a laser spotlight, switch between transparent desktop and Whiteboard/Blackboard modes, and capture DPI-accurate screenshots directly over any open application, browser, IDE, or slide deck.

---

## Download & Install (v1.3.1)

Get the latest binaries from **[GitHub Releases](https://github.com/febin-ani/FPen/releases/latest)** or this repository:

- **Windows Installer (Recommended)**: [`FPen-Setup.exe`](FPen-Setup.exe) (~330 KB)
  - Installs per-user to `%LOCALAPPDATA%\Programs\FPen` (no admin / UAC prompt)
  - Option to **launch FPen automatically at Windows startup**
  - Creates Desktop & Start Menu shortcuts and registers in **Windows Settings → Installed Apps** for one-click uninstall
- **Portable Standalone**: [`FPen.exe`](FPen.exe) (~195 KB) — run directly with zero installation

**System Requirements**: Windows 10 or Windows 11 (x64) with the built-in .NET Framework 4.x & WPF.

---

## Key Features

- **New in 1.3.1 — Save annotated screenshots**: `Ctrl + Alt + Shift + S` (or the toolbar 💾 button) saves the whole screen, ink included, as a PNG in `Pictures\FPen`.
- **New in 1.3.1 — On-screen notifications**: a small click-through toast confirms mode switches, tool hotkeys, saved/copied screenshots, and warns if another app already owns one of FPen's shortcuts.
- **New in 1.3.1 — Remembers your setup**: colour, pen size, toolbar position and collapsed state are restored on next launch.
- **Borderless Floating Text Tool**: Clean, transparent typography (`Segoe UI`) with a subtle contrast shadow. Click anywhere to type, drag to reposition, `Enter`/`Esc` to commit.
- **Windows Startup Integration**: Enable auto-start during setup, from the tray menu, or in **Settings**.
- **Compact Floating Toolbar**: Dual-column dockable toolbar that collapses into a small pill; pickers open toward whichever side of the screen has room.
- **Natural 2-Pass Gaussian Ink Smoothing**: Filters mouse jitter while keeping the shape you drew.
- **Click-Through Cursor Mode**: Switch between annotating and using the apps underneath (`WS_EX_TRANSPARENT`).
- **Complete Ink & Shape Eraser** with full multi-level Undo & Redo (including Clear All).
- **Multi-Monitor Virtual Overlay** with Per-Monitor v2 DPI awareness.

---

## Tools & Keyboard Shortcuts

| Tool / Action | Global Shortcut | Description |
| :--- | :---: | :--- |
| **Cursor Mode (Click-Through)** | `Ctrl + Alt + C` | Pass mouse clicks through to windows underneath |
| **Freehand Pen** | `Ctrl + Alt + P` | Smooth ink with natural curve smoothing |
| **Highlighter** | `Ctrl + Alt + H` | Wide translucent overlay ink |
| **Eraser** | `Ctrl + Alt + E` | Erase ink strokes, shapes, text, and step badges |
| **Straight Line** | `Ctrl + Alt + L` | Hold `Shift` for 45°/90° snap |
| **Arrow** | `Ctrl + Alt + A` | Hold `Shift` for 45°/90° snap |
| **Rectangle** | `Ctrl + Alt + R` | Hold `Shift` for a square |
| **Ellipse** *(new)* | `Ctrl + Alt + O` | Hold `Shift` for a circle |
| **Text Note** | `Ctrl + Alt + T` | `Shift+Enter` for a new line |
| **Numbered Step Stamp** *(new hotkey)* | `Ctrl + Alt + N` | Auto-incrementing `1, 2, 3…` badges; undo gives the number back |
| **Fading Ink** | `Ctrl + Alt + F` | Strokes fade out after 1.5 seconds |
| **Laser Pointer** *(new hotkey)* | `Ctrl + Alt + X` | Glowing cursor-tracking spotlight |
| **Quick Colours** *(new)* | `Ctrl + Alt + 1 … 8` | First eight palette colours |
| **Whiteboard Mode** | `Ctrl + Alt + W` | Full-screen white backdrop |
| **Blackboard Mode** | `Ctrl + Alt + B` | Full-screen dark backdrop |
| **Screen Snip to Clipboard** | `Ctrl + Alt + S` | Drag a region; `Esc` or right-click cancels |
| **Save Screenshot to File** *(new)* | `Ctrl + Alt + Shift + S` | PNG of the whole screen in `Pictures\FPen` |
| **Undo / Redo** | `Ctrl + Alt + Z` / `Y` | Across strokes, shapes, text, erasures and Clear All |
| **Hide / Show Ink** | `Ctrl + Alt + V` | Temporarily hide all annotations |
| **Clear All** | `Ctrl + Alt + K` | Clear the canvas (undoable) |
| **Collapse / Expand Toolbar** | `Ctrl + Alt + D` | Minimise or restore the toolbar |

---

## Silent Install / Uninstall (`FPen-Setup.exe`)

```powershell
# Silent install with Windows startup enabled
FPen-Setup.exe --silent --startup

# Silent uninstall (removes startup key, shortcuts, and installed files)
FPen-Setup.exe --uninstall --silent
```

Other switches: `--no-startup`, `--no-desktop`, `--no-startmenu`, `--no-launch`, `--dir="C:\path\FPen"`.

---

## Building from Source

The C# sources live in `src/` (app), `setup/` (installer) and `shared/` (code used by both). The logo is generated by `scripts/make_logo.py`.

```bash
python build.py
```

- **Windows**: uses the in-box .NET Framework `csc.exe`; signs with `scripts/sign.ps1` when a certificate is configured (`--no-sign` to skip).
- **Linux / macOS**: uses Roslyn from the .NET SDK (`dotnet`) and downloads the .NET Framework 4.8 reference assemblies from nuget.org on first run.

Output goes to `bin/` (`FPen.exe`, `FPen-Setup.exe` with the app embedded, and `SHA256SUMS.txt`). The GitHub Actions workflow builds on Windows and signs with the `CODESIGN_PFX_B64` / `CODESIGN_PFX_PASSWORD` secrets; pushing a `v*` tag publishes a release.

---

## Changelog

- **v1.3.1**
  - **New logo**: redesigned fountain-pen app icon, now used consistently by the exe, installer, tray, toolbar, settings and notifications (the tray previously drew a different placeholder, and the installer showed a plain “F”).
  - **UI fixes**: colour/size buttons and picker items no longer flash the stock light-blue Windows hover box; the active colour and size are highlighted in the pickers; pickers open toward the side of the screen with room; the board button shows which board is active; the eye button stays in sync when ink is hidden with the hotkey; settings and installer buttons/checkboxes restyled to match the dark theme; the Settings window lists every shortcut, shows the version, and has a **Start with Windows** toggle.
  - **Bug fixes**: notifications were never shown (the toast was an empty stub); snipped screenshots came out darkened by the selection overlay; Redo after Clear All permanently removed the laser pointer; Clear All / Undo now restore the step counter; launching FPen a second time now brings the toolbar back instead of doing nothing; tray Whiteboard can be toggled off again; tray icon handle leak removed; uninstaller no longer deletes the whole install folder recursively, only FPen's own files.
  - **New**: Save-screenshot-to-file, hotkeys for Ellipse / Steps / Laser / quick colours, Esc or right-click to cancel a snip, remembered settings, tray *Reset Step Counter* and *Blackboard* items, warning when a shortcut is taken by another app.
  - Source code, build script and CI workflow are back in the repository.
- **v1.3.0** — Redesigned text tool with clean borderless transparent typography and contrast shadow; updated installer and portable builds.
- **v1.2.0** — Added `FPen-Setup.exe` Windows installer with **Launch at Windows startup** option, Desktop/Start Menu shortcuts, Windows Installed Apps uninstaller, and tray **Start with Windows** toggle.
- **v1.1.0** — Initial signed standalone release with compact floating toolbar, 2-pass Gaussian smoothing, shape & ink eraser with Undo, multi-monitor overlay, and high-DPI snipping.

---

## Publisher & Binary Checksums (v1.3.1)

- **Author / Publisher**: Febin Ani
- **Signature**: the v1.3.1 binaries committed here were built with `build.py` outside Windows and are **not Authenticode-signed**. Builds produced by the GitHub Actions workflow are signed when the code-signing secrets are configured.
- **`FPen-Setup.exe` SHA-256**: `22644f6cc092bb70b3ab5ab486abbac1aa6eeeb90ccabe6de80e00b40305d4dc`
- **`FPen.exe` SHA-256**: `dee53d943bd0a7a41f6d1e958f12639bdf7530a0f7d2ad96b146ffc59423f4c6`
