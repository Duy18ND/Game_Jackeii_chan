"""Compile the game's C# outside Unity with Unity's own Roslyn and the compiler settings Unity last used.

Usage (project root):  python -I Tools/ci/roslyn_check.py [--out NAME] [DEFINE ...]
  --out NAME   output folder Temp/roslyn_NAME (one per agent, so agents running at once do not clash)
  DEFINE       extra defines, e.g. UNITY_WEBGL
Compiles HacHo.Runtime, HacHo.Art.Editor, HacHo.Editor and HacHo.Tests.EditMode from the CURRENT files on disk
(new files are picked up). Exit 0 = no error. Warnings are listed: the project rule is 0 warnings.
Needs Library/Bee/artifacts/1900b0aE.dag/*.rsp (written by Unity on its last compile).
"""
import glob, os, re, subprocess, sys
PROJ = r"d:/BAITAP/Project_Team/Game_Jackeii_chan"
args = sys.argv[1:]
name = "default"
if "--out" in args:
    i = args.index("--out")
    name = args[i + 1]
    del args[i:i + 2]
OUT = PROJ + "/Temp/roslyn_" + name
U = "C:/Program Files/Unity/Hub/Editor/6000.6.3f1/Editor/Data"
CSC = [U + "/NetCoreRuntime/dotnet.exe", U + "/DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll"]
DAG = PROJ + "/Library/Bee/artifacts/1900b0aE.dag"
os.makedirs(OUT, exist_ok=True)
extra_defines = args

def make_rsp(src_rsp, out_dll, sources, ref_swap=None, extra_refs=()):
    lines = open(src_rsp, encoding="utf-8").read().splitlines()
    keep = []
    for l in lines:
        if l.strip().endswith('.cs"') or l.strip().endswith(".cs"):
            continue
        if l.startswith("-out:"):
            l = f'-out:"{out_dll}"'
        if l.startswith("-refout:") or l.startswith("/additionalfile:") or l.startswith("/errorlog"):
            continue
        if ref_swap:
            for a, b in ref_swap.items():
                l = l.replace(a, b)
        keep.append(l)
    keep += [f'-r:"{r}"' for r in extra_refs]
    keep += [f"-define:{d}" for d in extra_defines]
    keep += [f'"{s}"' for s in sources]
    rsp = out_dll + ".rsp"
    open(rsp, "w", encoding="utf-8").write("\n".join(keep))
    return rsp

def run(rsp, tag):
    p = subprocess.run(CSC + ["@" + rsp], cwd=PROJ, capture_output=True, text=True)
    msgs = [l for l in (p.stdout + p.stderr).splitlines() if ": error" in l or ": warning" in l]
    errs = [m for m in msgs if ": error" in m]
    warns = [m for m in msgs if ": warning" in m]
    print(f"== {tag}: exit {p.returncode}, {len(errs)} error, {len(warns)} warning")
    for m in msgs[:60]:
        print("  ", m.replace(PROJ.replace('/', '\\'), "").strip())
    return p.returncode

scripts = PROJ + "/Assets/_Project/Scripts"
runtime_src = sorted(os.path.relpath(f, PROJ).replace("\\", "/") for f in glob.glob(scripts + "/**/*.cs", recursive=True)
                     if "/Editor/" not in f.replace("\\", "/"))
rt_dll = OUT + "/HacHo.Runtime.dll"
rc = run(make_rsp(DAG + "/HacHo.Runtime.rsp", rt_dll, runtime_src), f"HacHo.Runtime ({len(runtime_src)} files)")
art_src = sorted(os.path.relpath(f, PROJ).replace("\\", "/") for f in glob.glob(scripts + "/Editor/Art/*.cs"))
ed_dll = OUT + "/HacHo.Art.Editor.dll"
swap = {"Library/Bee/artifacts/1900b0aE.dag/HacHo.Runtime.ref.dll": rt_dll}
rc2 = run(make_rsp(DAG + "/HacHo.Editor.rsp", ed_dll, art_src, swap,
                   [PROJ + "/Library/ScriptAssemblies/Unity.2D.Sprite.Editor.dll"]), f"HacHo.Art.Editor ({len(art_src)} files)")
m0_src = sorted(os.path.relpath(f, PROJ).replace("\\", "/") for f in glob.glob(scripts + "/Editor/*.cs"))
rc3 = run(make_rsp(DAG + "/HacHo.Editor.rsp", OUT + "/HacHo.Editor.dll", m0_src, swap), f"HacHo.Editor ({len(m0_src)} files, Gemini scope, compile only)")
test_rsp = DAG + "/HacHo.Tests.EditMode.rsp"
rc4 = 0
if os.path.exists(test_rsp):
    test_src = sorted(os.path.relpath(f, PROJ).replace("\\", "/") for f in glob.glob(PROJ + "/Assets/_Project/Tests/*.cs"))
    rc4 = run(make_rsp(test_rsp, OUT + "/HacHo.Tests.EditMode.dll", test_src, swap), f"HacHo.Tests.EditMode ({len(test_src)} files)")
sys.exit(rc or rc2 or rc4)
