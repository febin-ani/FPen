# FPen — Screen Annotation & Presentation Tool

**FPen** is a lightweight, hardware-accelerated Windows screen annotation tool built in native C# WPF by **Febin Ani**. Designed for teachers, presenters, tutorial creators, and developers who need smooth, instant on-screen drawing over any desktop app, browser, or presentation.

---

## Highlights & Design

- **Compact Obsidian Floating Toolbar (`66 × 297 px`)**: Dual-column dockable card (`#14141A`) that stays anchored in place and collapses cleanly into a compact top pill handle (`43 px` height).
- **Crisp Box Selection Indicators**: High-contrast `#007AFF` solid box active states with custom vector iconography.
- **Natural 2-Pass Gaussian Stroke Smoothing**: Eliminates mouse polling staircasing and rounds jerky corners into smooth, natural curves while anchoring endpoints.
- **Full-Screen Multi-Monitor Overlay**: Seamless click-through switching (`WS_EX_TRANSPARENT`) with unified virtual screen bounds and `PerMonitorV2` DPI awareness.
- **Complete Shape & Ink Eraser**: Erase both freehand ink strokes and vector shapes/text notes on touch, backed by full Undo/Redo (`Ctrl+Alt+Z` / `Ctrl+Alt+Y`).

---

## Features

| Tool / Feature | Shortcut | Description |
| :--- | :---: | :--- |
| **Cursor Mode (Click-Through)** | `Ctrl + Alt + C` | Pass clicks through directly to desktop apps & browsers underneath |
| **Smooth Freehand Pen** | `Ctrl + Alt + P` | Hardware-accelerated WPF ink with 2-pass Gaussian smoothing |
| **Translucent Highlighter** | `Ctrl + Alt + H` | Semi-transparent wide highlighter strokes |
| **Ink & Shape Eraser** | `Ctrl + Alt + E` | Touch-erase both ink strokes and vector shapes/text with Undo |
| **Straight Line** | `Ctrl + Alt + L` | Draw crisp lines (hold `Shift` for 45°/90° angle snap) |
| **Arrow Pointer** | `Ctrl + Alt + A` | Dynamic arrowhead pointer lines |
| **Rectangle & Ellipse** | `Ctrl + Alt + R` | Box and circle/ellipse overlays (hold `Shift` for square/circle) |
| **Inline Text Annotation** | `Ctrl + Alt + T` | Click anywhere to type editable on-screen labels |
| **Numbered Step Stamps** | Toolbar | Auto-incrementing `1, 2, 3...` step badges for walkthroughs |
| **Fading Ink (Laser Ink)** | `Ctrl + Alt + F` | Ink fades out automatically after 1.5 seconds |
| **Laser Spotlight** | Toolbar | Glowing cursor-tracking spotlight for live demos |
| **Whiteboard / Blackboard** | `Ctrl + Alt + W` / `B` | Instant opaque white or matte dark chalkboard backdrop |
| **High-DPI Screen Snipping** | `Ctrl + Alt + S` | Drag any region to capture directly to clipboard (DPI-aware) |
| **Hide / Show Ink** | `Ctrl + Alt + V` | Temporarily toggle visibility of all annotations |
| **Clear Screen** | `Ctrl + Alt + K` | Wipe canvas (recoverable via Undo) |
| **Collapse / Expand Toolbar** | `Ctrl + Alt + D` | Minimize or restore toolbar in place |

---

## Quick Start

### Option 1: Zero-Block In-Memory Launch (Recommended on Smart App Control PCs)
Double-click **`Launch FPen.vbs`** (silent, no console window) or run:
```powershell
powershell -STA -ExecutionPolicy Bypass -File .\run.ps1
```

### Option 2: Compile & Sign `bin\FPen.exe` Locally
Requires Windows (.NET Framework 4.x `csc.exe`, built into Windows 10/11) and Python 3:
```powershell
python build.py
```
`build.py` automatically:
1. Compiles all sources in `src/` with `src/AssemblyInfo.cs`, `src/app.manifest`, and `assets/FPen.ico` into `bin/FPen.exe`.
2. Signs `bin/FPen.exe` using `scripts/sign.ps1` (SHA-256 + RFC 3161 DigiCert timestamp).
3. Generates `bin/FPen.exe.sha256`.

---

## Code Signing & GitHub Releases

- **Automated Releases**: `.github/workflows/release.yml` compiles, signs, packages (`FPen-win-x64.zip`), computes SHA-256 checksums, and publishes GitHub Releases automatically when pushing a tag (`v*`).
- **CI Signing Secrets**:
  - Set `CODESIGN_PFX_B64` (base64-encoded `.pfx`) and `CODESIGN_PFX_PASSWORD` in GitHub Repository Secrets to sign releases with a publicly trusted certificate.
  - Note on **Windows 11 Smart App Control**: Local self-signed certificates verify author/integrity metadata, whereas Windows Smart App Control requires a certificate from a publicly trusted CA (such as [SignPath.io](https://signpath.io/) for open-source projects or [Microsoft Azure Trusted Signing](https://azure.microsoft.com/en-us/products/trusted-signing)).

---

## Project Structure

```text
FPen/
├── .github/workflows/release.yml   # CI/CD Windows build, sign & release workflow
├── assets/FPen.ico                 # Multi-resolution app icon (16/32/48/256 px)
├── scripts/sign.ps1                # Authenticode SHA-256 signing & timestamp script
├── src/
│   ├── AssemblyInfo.cs             # Publisher metadata & version info
│   ├── app.manifest                # Windows 10/11 PerMonitorV2 DPI & execution manifest
│   ├── DrawingSurfaceWindow.cs     # Full-screen overlay, smoothing, shapes & snipping
│   ├── ToolbarWindow.cs            # Compact 66x297 floating toolbar UI
│   ├── HotKeyManager.cs            # Win32 global hotkey registration
│   ├── IconGeometries.cs           # Vector SVG path icons
│   ├── Models.cs                   # Settings, tools & palette definitions
│   ├── NativeMethods.cs            # Win32 P/Invoke interop
│   ├── Program.cs                  # Single-instance entry point
│   ├── SettingsWindow.cs           # Shortcuts & info modal
│   └── TrayIconManager.cs          # System tray menu integration
├── Launch FPen.vbs                 # Silent Windows launcher
├── Launch FPen.bat                 # Batch launcher
├── run.ps1                         # PowerShell in-memory launcher
├── build.py                        # Build, sign & checksum script
└── LICENSE                         # MIT License
```

---

## License

Released under the [MIT License](LICENSE) — Copyright © 2026 Febin Ani.
