import hashlib
import os
import subprocess
import sys

project_dir = os.path.dirname(os.path.abspath(__file__))
bin_dir = os.path.join(project_dir, "bin")
os.makedirs(bin_dir, exist_ok=True)

csc = r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
wpf = r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"

src_files = []
src_dir = os.path.join(project_dir, "src")
if os.path.exists(src_dir):
    for root, dirs, files in os.walk(src_dir):
        for f in sorted(files):
            if f.endswith(".cs"):
                src_files.append(os.path.join(root, f))

out_exe = os.path.join(bin_dir, "FPen.exe")
icon_path = os.path.join(project_dir, "assets", "FPen.ico")
manifest_path = os.path.join(src_dir, "app.manifest")
sign_script = os.path.join(project_dir, "scripts", "sign.ps1")

refs = [
    os.path.join(wpf, "PresentationCore.dll"),
    os.path.join(wpf, "PresentationFramework.dll"),
    os.path.join(wpf, "WindowsBase.dll"),
    "System.Xaml.dll",
    "System.dll",
    "System.Core.dll",
    "System.Drawing.dll",
    "System.Windows.Forms.dll",
]

cmd = [
    csc,
    "/target:winexe",
    "/optimize+",
    "/platform:x64",
    f"/out:{out_exe}",
]
if os.path.exists(icon_path):
    cmd.append(f"/win32icon:{icon_path}")
if os.path.exists(manifest_path):
    cmd.append(f"/win32manifest:{manifest_path}")
for r in refs:
    cmd.append(f"/r:{r}")

cmd.extend(src_files)

print("Compiling FPen with command:")
print(" ".join(cmd))
res = subprocess.run(cmd, capture_output=True, text=True)
print("Exit code:", res.returncode)
if res.stdout:
    print(res.stdout)
if res.stderr:
    print(res.stderr)

if res.returncode != 0:
    print("Compilation failed.")
    sys.exit(res.returncode)

print(f"SUCCESS: {out_exe} compiled successfully ({os.path.getsize(out_exe)} bytes).")

if os.path.exists(sign_script) and "--no-sign" not in sys.argv:
    sign_cmd = [
        "powershell",
        "-NoProfile",
        "-ExecutionPolicy",
        "Bypass",
        "-File",
        sign_script,
        "-TargetPath",
        out_exe,
        "-CreateDevCertIfMissing",
    ]
    sign_res = subprocess.run(sign_cmd, capture_output=True, text=True)
    if sign_res.stdout:
        print(sign_res.stdout.strip())
    if sign_res.stderr:
        print(sign_res.stderr.strip())

sha256 = hashlib.sha256()
with open(out_exe, "rb") as f:
    for chunk in iter(lambda: f.read(65536), b""):
        sha256.update(chunk)
digest = sha256.hexdigest()
checksum_path = out_exe + ".sha256"
with open(checksum_path, "w", encoding="utf-8") as f:
    f.write(f"{digest}  FPen.exe\n")
print(f"SHA-256: {digest}")
