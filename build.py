"""Build FPen.exe and FPen-Setup.exe.

Uses Roslyn from the .NET SDK against the .NET Framework 4.8 reference
assemblies (downloaded from nuget.org on first run), on Windows, Linux or macOS.
The output runs on the .NET Framework 4.x built into Windows 10/11.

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
    """Return (argv-prefix, reference-dir).

    Always uses Roslyn from the .NET SDK: the in-box .NET Framework csc.exe only
    supports C# 5, which is too old for this code base.
    """
    dotnet = shutil.which("dotnet")
    if not dotnet:
        sys.exit("ERROR: the .NET SDK (dotnet) is required: https://dotnet.microsoft.com/download")
    hits = sorted(glob.glob(os.path.join(os.path.dirname(os.path.realpath(dotnet)), "sdk", "*", "Roslyn", "bincore", "csc.dll")))
    if not hits:
        sys.exit("ERROR: Roslyn csc.dll not found in the .NET SDK")
    return [dotnet, hits[-1]], ensure_refs()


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


def compile_exe(compiler, ref_dir, out, src_dir, extra=()):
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
    # Windows PowerShell 5.1 must not inherit PowerShell 7's PSModulePath, or the Cert: drive
    # fails to load ("A parameter cannot be found that matches parameter name 'CodeSigningCert'").
    env = {k: v for k, v in os.environ.items() if k.upper() != "PSMODULEPATH"}
    res = subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", script,
                          "-TargetPath", path], env=env)
    if res.returncode != 0:
        sys.exit(f"Signing {os.path.basename(path)} failed (use --no-sign to build unsigned).")


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(65536), b""):
            h.update(chunk)
    return h.hexdigest()


def main():
    os.makedirs(BIN, exist_ok=True)
    compiler, ref_dir = find_compiler()

    app = os.path.join(BIN, "FPen.exe")
    compile_exe(compiler, ref_dir, app, os.path.join(ROOT, "src"))
    sign(app)  # sign before embedding so the installed copy is signed too

    setup = os.path.join(BIN, "FPen-Setup.exe")
    compile_exe(compiler, ref_dir, setup, os.path.join(ROOT, "setup"),
                extra=[f"/resource:{app},FPen.exe"])
    sign(setup)

    with open(os.path.join(BIN, "SHA256SUMS.txt"), "w", encoding="utf-8") as f:
        for p in (app, setup):
            line = f"{sha256(p)}  {os.path.basename(p)}"
            print(line)
            f.write(line + "\n")


if __name__ == "__main__":
    main()
