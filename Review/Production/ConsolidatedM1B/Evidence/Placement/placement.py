"""Reproduce the additional first-shed comparisons with the Unity 6 SDK on Windows."""
import argparse
import csv
from datetime import datetime, timezone
from pathlib import Path
import os
import shutil
import subprocess

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[4]
SETTLEMENT = Path("Assets/LivingSettlement")
CLI = Path("Tools/SettlementChecks")


def table(path):
    with path.open(encoding="utf-8-sig", newline="") as stream:
        return list(csv.DictReader(stream))


def mirror_test(folder):
    # Counterfactual only. Apply edits exclusively to this run's scratch copy.
    # Retain normal cost, fog, terrain, obstruction and route validation.
    def edit(name, changes):
        p = folder / SETTLEMENT / "Core" / name
        original = p.read_text(encoding="utf-8-sig")
        for old, new, count in changes:
            if original.count(old) != count:
                raise ValueError((name, old))
            original = original.replace(old, new)
        p.write_text(original, encoding="utf-8")
    edit("WorkQueue.cs", [
        ("door = camp - map.n*2", "door = camp + (QualityChecks.MirrorCamp ? 2 : -2) * map.n", 1)])
    edit("SaveGame.cs", [
        ("HomeDoor == Home - 2 * map.n", "HomeDoor == Home + (QualityChecks.MirrorCamp ? 2 : -2) * map.n", 1)])
    # Only the original east shed changes sides. The 3 × 3 base stays fixed.
    # For the fourth row of the footprint, inspect the real entry cell.
    edit("Construction.cs", [
        ("int Door(int center) => center - 2 * map.n;",
         "int Door(int center) => center + (QualityChecks.MirrorShed && center == map.ID(146,79) ? 2 : -2) * map.n;", 1),
        ("int cell=center+dz*map.n+dx;", "int cell=dz==-2?Door(center):center+dz*map.n+dx;", 1),
        ("int cell=center+dx+dz*map.n;", "int cell=dz==-2?Door(center):center+dx+dz*map.n;", 1),
        ("Needs an open south entrance", "Needs an open entrance", 1)])


def verify_facing(out):
    reference = table(HERE / "Placement.csv")
    rows = table(out / "Entrances.csv")
    original = [r for r in reference if r["west_x"] == "14" and r["west_z"] == "81" and r["bank"] == "East"]
    tested = [{k: r[k] for k in original[0]} for r in rows if r["camp"] == r["shed"] == "S"]
    if len(original) != 3 or tested != original:
        raise ValueError("Experimental controls changed")
    print(len(rows), "entrance trials. All three original east rows match in every column.")
    print((out / "Blocked.txt").read_text(encoding="utf-8-sig"))


def run(data, entrances):
    dotnet = data / "DotNetSdk/dotnet.exe"
    if not dotnet.is_file():
        raise FileNotFoundError(dotnet)
    when = datetime.now(timezone.utc).strftime("%Y%m%d-%H%M%S-%f")
    out = ROOT / "Builds/SettlementChecks" / ("Placement-" + when)
    out.mkdir(exist_ok=False, parents=True)
    print(out, flush=True)
    # Use a disposable copy of the existing CLI project. Leave both the Unity
    # source and the official QA opening harness in the checkout untouched.
    paths = [CLI / name for name in ("NuGet.Config", "SettlementChecks.csproj",
                                      "LegacyTrials.cs", "PracticeTrials.cs")]
    paths.append(Path("Assets/AscensionWorld/Basin.cs"))
    for folder, pattern in [("Core", "*.cs"), ("Progression", "*.cs"), ("Editor", "QA*.cs")]:
        paths.extend(path.relative_to(ROOT) for path in (ROOT / SETTLEMENT / folder).glob(pattern))
    for rel in paths:
        (out / rel).parent.mkdir(exist_ok=True, parents=True)
        shutil.copyfile(ROOT / rel, out / rel)
    shutil.copyfile(HERE / "Probe.cs", out / CLI / "Program.cs")
    if entrances:
        mirror_test(out)
    harness = out / SETTLEMENT / "Editor/QAOpenings.cs"
    src = harness.read_text(encoding="utf-8-sig")
    old = "RequestShed(s,east?146:14,east?79:81)"
    new = "RequestShed(s,east?160-westX:westX,east?160-westZ:westZ)"
    if src.count(old) != 1:
        raise ValueError("Review the current opening harness before rerunning")
    harness.write_text(src.replace(old, new), encoding="utf-8")
    env = dict(os.environ, DOTNET_CLI_HOME=str(out), DOTNET_NOLOGO="1", DOTNET_CLI_TELEMETRY_OPTOUT="1")
    subprocess.run([dotnet, "build", out / CLI / "SettlementChecks.csproj", "-p:UnityData="+str(data),
                    "--artifacts-path", out, "-c", "Release", "--nologo", "--disable-build-servers",
                    "-v", "quiet"], check=True, env=env, cwd=ROOT)
    cmd = [dotnet, out / "bin/SettlementChecks/release/SettlementChecks.dll", out]
    subprocess.run(cmd + (["--entrances"] if entrances else []), check=True, env=env, cwd=ROOT)
    if entrances:
        return verify_facing(out)
    rows = table(out / "Placement.csv")
    results = {(r["west_x"], r["west_z"], r["bank"], r["policy"]): r for r in rows}
    if len(results) != len(rows) or len(rows) % 6:
        raise ValueError("Unpaired or repeated rows")
    for name, fields in [("Openings", "food wood held missed population first_paid_arrival_s first_soldier_s wood_delivered soldiers"),
                         ("BeyondTenMinutes", "keep_started_s keep_finished_s")]:
        base = table(HERE.parent / "Openings" / (name + ".csv"))
        if len(base) != 6:
            raise ValueError("Incomplete opening baseline")
        for expected in base:
            actual = results["14", "81", expected["bank"], expected["policy"]]
            for field in fields.split():
                if actual[field] != expected[field]:
                    raise ValueError((field, actual, expected))
    print(len(rows), "rows. All six original placements reproduce the published outcomes.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--unity-data", type=Path,
                        default=Path(r"C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Data"))
    parser.add_argument("--entrances", action="store_true", help="Separate hypothetical entrance test")
    options = parser.parse_args()
    run(options.unity_data.resolve(), options.entrances)
