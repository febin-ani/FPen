using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows;
using Microsoft.Win32;

namespace FPenSetup;

public class SetupApp : Application
{
	private const string AppName = "FPen";

	private const string AppVersion = FPenShared.AppInfo.Version;

	private const string Publisher = "Febin Ani";

	private const string RunRegPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	private const string UninstallRegPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\FPen";

	[STAThread]
	public static int Main(string[] args)
	{
		bool flag = false;
		bool flag2 = false;
		bool enableStartup = true;
		bool createDesktop = true;
		bool createStartMenu = true;
		bool launchAfter = true;
		string text = null;
		foreach (string text2 in args)
		{
			string text3 = text2.Trim();
			string text4 = text3.ToLowerInvariant();
			switch (text4)
			{
			case "--uninstall":
			case "/uninstall":
			case "-u":
				flag = true;
				continue;
			case "--silent":
			case "/s":
			case "-s":
				flag2 = true;
				continue;
			case "--startup":
				enableStartup = true;
				continue;
			case "--no-startup":
				enableStartup = false;
				continue;
			case "--no-desktop":
				createDesktop = false;
				continue;
			case "--no-startmenu":
				createStartMenu = false;
				continue;
			case "--no-launch":
				launchAfter = false;
				continue;
			}
			if (text4.StartsWith("--dir="))
			{
				text = text3.Substring(6).Trim('"');
			}
		}
		if (flag2)
		{
			try
			{
				if (flag)
				{
					PerformUninstall(text ?? GetInstalledDirOrDefault());
				}
				else
				{
					string installDir = (string.IsNullOrEmpty(text) ? GetDefaultInstallDir() : text);
					PerformInstall(installDir, enableStartup, createDesktop, createStartMenu, launchAfter);
				}
				return 0;
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine(ex.Message);
				return 1;
			}
		}
		SetupApp setupApp = new SetupApp();
		setupApp.ShutdownMode = ShutdownMode.OnMainWindowClose;
		SetupWindow setupWindow = (SetupWindow)(setupApp.MainWindow = new SetupWindow(flag, text));
		setupWindow.Show();
		return setupApp.Run();
	}

	public static string GetDefaultInstallDir()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "FPen");
	}

	public static string GetInstalledDirOrDefault()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\FPen", writable: false);
			if (registryKey != null)
			{
				object value = registryKey.GetValue("InstallLocation");
				if (value != null && !string.IsNullOrEmpty(value.ToString()))
				{
					return value.ToString();
				}
			}
		}
		catch
		{
		}
		string directoryName = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);
		if (!string.IsNullOrEmpty(directoryName) && File.Exists(Path.Combine(directoryName, "FPen.exe")))
		{
			return directoryName;
		}
		return GetDefaultInstallDir();
	}

	public static void StopRunningFPen()
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName("FPen");
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				try
				{
					if (!process.HasExited)
					{
						process.Kill();
						process.WaitForExit(3000);
					}
				}
				catch
				{
				}
				finally
				{
					process.Dispose();
				}
			}
		}
		catch
		{
		}
		Thread.Sleep(250);
	}

	public static void PerformInstall(string installDir, bool enableStartup, bool createDesktop, bool createStartMenu, bool launchAfter)
	{
		StopRunningFPen();
		Directory.CreateDirectory(installDir);
		string text = Path.Combine(installDir, "FPen.exe");
		string text2 = Path.Combine(installDir, "Uninstall.exe");
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		using (Stream stream = executingAssembly.GetManifestResourceStream("FPen.exe"))
		{
			if (stream == null)
			{
				throw new InvalidOperationException("Embedded FPen.exe payload is missing.");
			}
			using FileStream destination = new FileStream(text, FileMode.Create, FileAccess.Write);
			stream.CopyTo(destination);
		}
		string fileName = Process.GetCurrentProcess().MainModule.FileName;
		if (!string.Equals(Path.GetFullPath(fileName), Path.GetFullPath(text2), StringComparison.OrdinalIgnoreCase))
		{
			File.Copy(fileName, text2, overwrite: true);
		}
		if (createDesktop)
		{
			string shortcutPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "FPen.lnk");
			CreateShortcut(shortcutPath, text, installDir, "FPen - Screen Annotation & Presentation Tool");
		}
		if (createStartMenu)
		{
			string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "FPen");
			Directory.CreateDirectory(text3);
			CreateShortcut(Path.Combine(text3, "FPen.lnk"), text, installDir, "FPen - Screen Annotation & Presentation Tool");
			CreateShortcut(Path.Combine(text3, "Uninstall FPen.lnk"), text2, installDir, "Uninstall FPen", "--uninstall");
		}
		SetStartup(text, enableStartup);
		long length = new FileInfo(text).Length;
		int num = (int)Math.Max(100L, length / 1024);
		using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\FPen"))
		{
			registryKey.SetValue("DisplayName", "FPen");
			registryKey.SetValue("DisplayVersion", AppVersion);
			registryKey.SetValue("Publisher", "Febin Ani");
			registryKey.SetValue("DisplayIcon", text + ",0");
			registryKey.SetValue("InstallLocation", installDir);
			registryKey.SetValue("UninstallString", "\"" + text2 + "\" --uninstall");
			registryKey.SetValue("QuietUninstallString", "\"" + text2 + "\" --uninstall --silent");
			registryKey.SetValue("EstimatedSize", num, RegistryValueKind.DWord);
			registryKey.SetValue("NoModify", 1, RegistryValueKind.DWord);
			registryKey.SetValue("NoRepair", 1, RegistryValueKind.DWord);
		}
		if (launchAfter)
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo(text);
			processStartInfo.WorkingDirectory = installDir;
			processStartInfo.UseShellExecute = true;
			Process.Start(processStartInfo);
		}
	}

	public static void PerformUninstall(string installDir)
	{
		StopRunningFPen();
		SetStartup(null, enable: false);
		try
		{
			Registry.CurrentUser.DeleteSubKeyTree("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\FPen", throwOnMissingSubKey: false);
		}
		catch
		{
		}
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "FPen.lnk");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
		try
		{
			string path2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "FPen");
			if (Directory.Exists(path2))
			{
				Directory.Delete(path2, recursive: true);
			}
		}
		catch
		{
		}
		try
		{
			Registry.CurrentUser.DeleteSubKeyTree("Software\\FPen", throwOnMissingSubKey: false);
		}
		catch
		{
		}
		// Only remove files FPen itself installed. Never delete the folder recursively: the
		// install location can be user-chosen (or fall back to the folder the setup runs from),
		// and wiping it could destroy unrelated user files.
		string fullDir;
		try
		{
			fullDir = Path.GetFullPath(installDir);
		}
		catch
		{
			return;
		}
		TryDeleteFile(Path.Combine(fullDir, "FPen.exe"));
		string self = Path.GetFullPath(Process.GetCurrentProcess().MainModule.FileName);
		string uninstaller = Path.Combine(fullDir, "Uninstall.exe");
		bool selfInDir = string.Equals(self, uninstaller, StringComparison.OrdinalIgnoreCase);
		if (!selfInDir)
		{
			TryDeleteFile(uninstaller);
			TryDeleteEmptyDir(fullDir);
			return;
		}
		try
		{
			// A running exe cannot delete itself: let cmd remove it after we exit, then drop the
			// folder only if it is now empty (rmdir without /s refuses non-empty folders).
			ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c ping 127.0.0.1 -n 3 >nul & del /f /q \"" + uninstaller + "\" & rmdir \"" + fullDir + "\"");
			psi.CreateNoWindow = true;
			psi.UseShellExecute = false;
			psi.WindowStyle = ProcessWindowStyle.Hidden;
			Process.Start(psi);
		}
		catch
		{
		}
	}

	private static void TryDeleteFile(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}

	private static void TryDeleteEmptyDir(string dir)
	{
		try
		{
			if (Directory.Exists(dir) && Directory.GetFileSystemEntries(dir).Length == 0)
			{
				Directory.Delete(dir, recursive: false);
			}
		}
		catch
		{
		}
	}

	private static void SetStartup(string exePath, bool enable)
	{
		using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
		if (enable && !string.IsNullOrEmpty(exePath))
		{
			registryKey.SetValue("FPen", "\"" + exePath + "\"");
		}
		else
		{
			registryKey.DeleteValue("FPen", throwOnMissingValue: false);
		}
	}

	private static void CreateShortcut(string shortcutPath, string targetPath, string workingDir, string description, string arguments = "")
	{
		Type typeFromProgID = Type.GetTypeFromProgID("WScript.Shell");
		object target = Activator.CreateInstance(typeFromProgID);
		object obj = typeFromProgID.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, target, new object[1] { shortcutPath });
		Type type = obj.GetType();
		type.InvokeMember("TargetPath", BindingFlags.SetProperty, null, obj, new object[1] { targetPath });
		type.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, obj, new object[1] { workingDir });
		type.InvokeMember("Description", BindingFlags.SetProperty, null, obj, new object[1] { description });
		type.InvokeMember("IconLocation", BindingFlags.SetProperty, null, obj, new object[1] { targetPath + ",0" });
		if (!string.IsNullOrEmpty(arguments))
		{
			type.InvokeMember("Arguments", BindingFlags.SetProperty, null, obj, new object[1] { arguments });
		}
		type.InvokeMember("Save", BindingFlags.InvokeMethod, null, obj, null);
	}
}
