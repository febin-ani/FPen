$ErrorActionPreference = "Stop"
Add-Type -AssemblyName PresentationCore, PresentationFramework, WindowsBase, System.Xaml, System.Drawing, System.Windows.Forms

$files = Get-ChildItem "$PSScriptRoot\..\src\*.cs" | Select-Object -ExpandProperty FullName
Add-Type -Path $files -ReferencedAssemblies PresentationCore, PresentationFramework, WindowsBase, System.Xaml, System.Drawing, System.Windows.Forms

$settings = New-Object FPen.DrawingSettings
$settings.CurrentTool = [FPen.ToolMode]::Pen
$surface = New-Object FPen.DrawingSurfaceWindow($settings)
$surface.Show()

$toolbar = New-Object FPen.ToolbarWindow($settings, $surface)
$toolbar.Owner = $surface
$toolbar.Show()

Write-Host "Surface Background:" $surface.Background
Write-Host "Surface EditingMode:" $surface.InkCanvas.EditingMode
Write-Host "Toolbar Owner is Surface:" ($toolbar.Owner -eq $surface)

# Simulate programmatically adding a stroke to verify InkCanvas rendering
$pts = New-Object System.Windows.Input.StylusPointCollection
$pts.Add((New-Object System.Windows.Input.StylusPoint(100, 100)))
$pts.Add((New-Object System.Windows.Input.StylusPoint(200, 200)))
$stroke = New-Object System.Windows.Ink.Stroke -ArgumentList (, $pts)
[void]$surface.InkCanvas.Strokes.Add([System.Windows.Ink.Stroke]$stroke)

if ($surface.InkCanvas.Strokes.Count -ne 1) { throw "Expected 1 stroke, got $($surface.InkCanvas.Strokes.Count)" }
Write-Host "InkCanvas Strokes Count:" $surface.InkCanvas.Strokes.Count

$toolbar.Close()
$surface.Close()
Write-Host "Test completed successfully!"
