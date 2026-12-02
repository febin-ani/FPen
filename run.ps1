# FPen In-Memory Launcher (Bypasses Smart App Control)
Add-Type -AssemblyName PresentationCore, PresentationFramework, WindowsBase, System.Xaml, System.Drawing, System.Windows.Forms

$files = Get-ChildItem "$PSScriptRoot\src\*.cs" | Select-Object -ExpandProperty FullName
Add-Type -Path $files -ReferencedAssemblies PresentationCore, PresentationFramework, WindowsBase, System.Xaml, System.Drawing, System.Windows.Forms

[FPen.App]::Main(@())
