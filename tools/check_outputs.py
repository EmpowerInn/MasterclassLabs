"""Run labs with fixed output and compare with the expected output printed in the book."""
import json, pathlib, subprocess, sys

root = pathlib.Path(__file__).resolve().parent.parent
config = json.loads((root / "tools" / "expected-output.json").read_text())

def norm(text):
    return "\n".join(line.rstrip() for line in text.strip().splitlines())

failed = []
checks = [(["dotnet", "run", "--project", str(root / p), "-c", "Release", "--no-build"], p, out)
          for p, out in config["dotnet"].items()]
checks += [(["node", str(root / p)], p, out) for p, out in config["node"].items()]
for cmd, name, want in checks:
    got = subprocess.run(cmd, capture_output=True, text=True, timeout=120).stdout
    ok = norm(got) == norm(want)
    print(("PASS" if ok else "FAIL") + "  " + name)
    if not ok:
        failed.append(name)
        print("  expected:", repr(norm(want)))
        print("  actual:  ", repr(norm(got)))
print(f"\n{len(checks) - len(failed)} of {len(checks)} output checks passed.")
sys.exit(1 if failed else 0)
