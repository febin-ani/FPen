Set WshShell = CreateObject("WScript.Shell")
scriptDir = Left(WScript.ScriptFullName, InStrRev(WScript.ScriptFullName, "\"))
cmd = "powershell.exe -STA -ExecutionPolicy Bypass -File """ & scriptDir & "run.ps1"""
WshShell.Run cmd, 0, False
