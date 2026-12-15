"""Build FPen.exe and FPen-Setup.exe.

Works on Windows (uses the in-box .NET Framework csc.exe) and on Linux/macOS
(uses Roslyn from the .NET SDK against the .NET Framework 4.8 reference
assemblies, downloaded from nuget.org on first run).

    python build.py            # build both executables into bin/
    python build.py --no-sign  # skip Authenticode signing (Windows only)
"""
import glob
import hashlib
import io
import os
import shutil
import subprocess
import sys
import urllib.request
import zipfile

ROOT = os.path.dirname(os.path.abspath(__file__))
BIN = os.path.join(ROOT, "bin")
ICON = os.path.join(ROOT, "assets", "FPen.ico")
REF_PKG = "microsoft.netframework.referenceassemblies.net48"
REF_VER = "1.0.3"
REF_DIR = os.path.join(ROOT, ".refs", "net48")

REFS = [
    "mscorlib.dll",
    "System.dll",
    "System.Core.dll",
    "System.Xaml.dll",
    "System.Drawing.dll",
    "System.Windows.Forms.dll",
    "PresentationCore.dll",
    "PresentationFramework.dll",
    "WindowsBase.dll",
]


def find_compiler():
    """Return (argv-prefix, reference-dir, is_windows_framework_csc)."""
    if os.name == "nt":
        fw = r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
        csc = os.path.join(fw, "csc.exe")
        if os.path.exists(csc):
            return [csc], fw, True
    dotnet = shutil.which("dotnet")
    if not dotnet:
        sys.exit("ERROR: need the .NET SDK (dotnet) or Windows .NET Framework csc.exe")
    hits = sorted(glob.glob(os.path.join(os.path.dirname(os.path.realpath(dotnet)), "sdk", "*", "Roslyn", "bincore", "csc.dll")))
    if not hits:
        sys.exit("ERROR: Roslyn csc.dll not found in the .NET SDK")
    return [dotnet, hits[-1]], ensure_refs(), False


def ensure_refs():
    marker = os.path.join(REF_DIR, "PresentationFramework.dll")
    if os.path.exists(marker):
        return REF_DIR
    url = f"https://api.nuget.org/v3-flatcontainer/{REF_PKG}/{REF_VER}/{REF_PKG}.{REF_VER}.nupkg"
    print(f"Downloading .NET Framework 4.8 reference assemblies from {url}")
    data = urllib.request.urlopen(url).read()
    os.makedirs(REF_DIR, exist_ok=True)
    prefix = "build/.NETFramework/v4.8/"
    with zipfile.ZipFile(io.BytesIO(data)) as z:
        for name in z.namelist():
            if name.startswith(prefix) and name.endswith(".dll") and "/" not in name[len(prefix):]:
                with open(os.path.join(REF_DIR, name[len(prefix):]), "wb") as f:
                    f.write(z.read(name))
    return REF_DIR


def compile_exe(compiler, ref_dir, framework_csc, out, src_dir, extra=()):
    sources = sorted(glob.glob(os.path.join(src_dir, "*.cs")))
    sources += sorted(glob.glob(os.path.join(ROOT, "shared", "*.cs")))
    cmd = list(compiler) + [
        "/nologo",
        "/target:winexe",
        "/optimize+",
        "/platform:x64",
        "/deterministic",
        f"/out:{out}",
        f"/win32icon:{ICON}",
        f"/win32manifest:{os.path.join(src_dir, 'app.manifest')}",
        f"/resource:{ICON},FPen.ico",
    ]
    if framework_csc:
        wpf = os.path.join(ref_dir, "WPF")
        for r in REFS:
            base = wpf if r in ("PresentationCore.dll", "PresentationFramework.dll", "WindowsBase.dll") else ref_dir
            if r != "mscorlib.dll":
                cmd.append(f"/r:{os.path.join(base, r)}")
    else:
        cmd += ["/nostdlib+", "/langversion:latest"]
        cmd += [f"/r:{os.path.join(ref_dir, r)}" for r in REFS]
    cmd += list(extra) + sources
    res = subprocess.run(cmd, capture_output=True, text=True)
    output = (res.stdout + res.stderr).strip()
    if output:
        print(output)
    if res.returncode != 0:
        sys.exit(f"Compilation of {os.path.basename(out)} failed.")
    print(f"Built {out} ({os.path.getsize(out)} bytes)")


def sign(path):
    script = os.path.join(ROOT, "scripts", "sign.ps1")
    if os.name != "nt" or "--no-sign" in sys.argv or not os.path.exists(script):
        return
    subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", script,
                    "-TargetPath", path], check=False)


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(65536), b""):
            h.update(chunk)
    return h.hexdigest()


def main():
    os.makedirs(BIN, exist_ok=True)
    compiler, ref_dir, framework_csc = find_compiler()

    app = os.path.join(BIN, "FPen.exe")
    compile_exe(compiler, ref_dir, framework_csc, app, os.path.join(ROOT, "src"))
    sign(app)  # sign before embedding so the installed copy is signed too

    setup = os.path.join(BIN, "FPen-Setup.exe")
    compile_exe(compiler, ref_dir, framework_csc, setup, os.path.join(ROOT, "setup"),
                extra=[f"/resource:{app},FPen.exe"])
    sign(setup)

    with open(os.path.join(BIN, "SHA256SUMS.txt"), "w", encoding="utf-8") as f:
        for p in (app, setup):
            line = f"{sha256(p)}  {os.path.basename(p)}"
            print(line)
            f.write(line + "\n")


if __name__ == "__main__":
    main()
