# FPen — Screen Annotation & Presentation Tool

**FPen** is a lightweight, standalone Windows desktop screen annotation tool built in native C# WPF by **Febin Ani**. Run `FPen.exe` directly to draw and annotate over any application, browser, or presentation.

---

## Highlights & Design

- **Single Portable Executable (`FPen.exe`)**: Zero installation or runtime scripts required — just run `bin\FPen.exe`.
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

## Usage & Building from Source

### Run Directly
Launch **`bin\FPen.exe`** directly — no external dependencies required beyond Windows 10/11 (.NET Framework 4.x built in).

### Build & Sign Locally
Requires Windows and Python 3:
```powershell
python build.py
```
`build.py` automatically:
1. Compiles all C# sources in `src/` with `src/AssemblyInfo.cs`, `src/app.manifest`, and `assets/FPen.ico` into `bin/FPen.exe`.
2. Signs `bin/FPen.exe` using `scripts/sign.ps1` (SHA-256 + RFC 3161 DigiCert timestamp).
3. Generates `bin/FPen.exe.sha256`.

---

## Code Signing & GitHub Releases

- **Automated Releases**: `.github/workflows/release.yml` builds, signs, and attaches `FPen.exe` and `FPen.exe.sha256` directly to GitHub Releases whenever a `v*` tag is pushed.
- **CI Signing Secrets**: Configure `CODESIGN_PFX_B64` (base64-encoded `.pfx`) and `CODESIGN_PFX_PASSWORD` in GitHub Repository Secrets (or enroll with [SignPath.io](https://signpath.io/) / [Microsoft Azure Trusted Signing](https://azure.microsoft.com/en-us/products/trusted-signing)) for publicly trusted releases on external machines.

---

## Project Structure

```text
FPen/
├── .github/workflows/release.yml   # CI/CD Windows build, sign & release workflow
├── assets/FPen.ico                 # Multi-resolution app icon (16/32/48/256 px)
├── bin/FPen.exe                    # Signed standalone Windows executable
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
├── tests/test_ink.ps1              # Automated ink & surface verification test
├── build.py                        # Build, sign & checksum script
└── LICENSE                         # MIT License
```

---

## License

Released under the [MIT License](LICENSE) — Copyright © 2026 Febin Ani.
