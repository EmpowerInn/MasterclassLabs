"""Build every lab project. Used by CI and runnable locally: python tools/build_all.py"""
import json, pathlib, platform, subprocess, sys

root = pathlib.Path(__file__).resolve().parent.parent
config = json.loads((root / "tools" / "expected-output.json").read_text())
skip = set() if platform.system() == "Windows" else set(config["skip_linux"])
failed = []
for proj in sorted(root.glob("src/**/*.csproj")):
    rel = proj.relative_to(root).as_posix()
    if rel in skip:
        print(f"SKIP  {rel} (Windows only)")
        continue
    result = subprocess.run(["dotnet", "build", str(proj), "-c", "Release", "-nologo", "-v", "q"],
                            capture_output=True, text=True)
    status = "OK  " if result.returncode == 0 else "FAIL"
    print(f"{status}  {rel}")
    if result.returncode != 0:
        failed.append(rel)
        print(result.stdout[-4000:], result.stderr[-2000:])
print(f"\n{len(failed)} project(s) failed to build.")
sys.exit(1 if failed else 0)
