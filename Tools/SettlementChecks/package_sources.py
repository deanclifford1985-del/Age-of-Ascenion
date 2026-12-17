"""Prepare portable project or Blender sources from a local production checkout."""
import argparse
import csv
from pathlib import Path
import subprocess
import zipfile

from package_player import sha

ROOT = Path(__file__).resolve().parents[2]
CACHE = ROOT / "Builds/Production"
RUNTIME = ROOT / "Assets/LivingSettlement/Resources/Workshop"


def git(*args):
    return subprocess.check_output(["git", "--no-optional-locks", *args], cwd=ROOT).decode("utf-8")


def check(path, expected=None):
    path.resolve(strict=True).relative_to(ROOT)
    if not path.is_file() or path.is_symlink():
        raise ValueError("Expected a regular file at " + str(path))
    with path.open("rb") as content:
        if content.read(64).startswith(b"version https://git-lfs.github.com/spec/v1"):
            raise ValueError("Pull LFS objects first. Pointer at " + str(path))
        content.seek(0)
        actual = sha(content)
    if expected and actual != expected:
        raise ValueError("File differs from its recorded checksum at " + str(path))
    return actual


def project():
    if git("status", "--porcelain", "--untracked-files=no").strip():
        raise ValueError("Package a clean, tested commit with Unity closed")
    paths = git("ls-tree", "-r", "--name-only", "-z", "HEAD").strip("\0").split("\0")
    if len(set(k.casefold() for k in paths)) != len(paths):
        raise ValueError("File names collide on Windows")
    lfs = {}
    for line in git("-c", "core.quotePath=false", "lfs", "ls-files", "--long").splitlines():
        digest, marker, relative = line.split(" ", 2)
        if marker != "*" or relative not in paths:
            raise ValueError("Incomplete checkout at " + relative)
        lfs[relative] = digest
    for required in ("Packages/manifest.json", "ProjectSettings/ProjectVersion.txt",
                     "Assets/Scenes/Unit Showcase.unity", "Assets/Scenes/M1B Living Settlement.unity"):
        if required not in paths:
            raise ValueError("Missing " + required)
    files = {k: (ROOT / k, check(ROOT / k, lfs.get(k))) for k in paths}
    # Seed a clean extraction with the default search roots for 6000.6.9f1.
    # Do not read, package or change a developer's live UserSettings directory.
    files.setdefault("UserSettings/Search.index", files["Tools/SettlementChecks/DefaultSearch.index"])
    revision = git("rev-parse", "HEAD").strip()
    info = ("Unity source checkout     " + revision + "\n" +
            "Extract into a new folder. Open it in Unity 6000.6.9f1 and choose\n"
            "Ascension > Open living settlement, then press Play.\n"
            "Read Task Progress.md and Docs/M1B/SYSTEMS.md for controls and review notes.\n"
            "UserSettings/Search.index is the included generic DefaultSearch.index template.\n"
            "Tracked files include all " + str(len(lfs)) + " expanded Git LFS objects.\n")
    return "Age of Ascension", files, info


def blender():
    report = CACHE / "BlenderAudit.csv"
    files = {report.name: (report, check(report))}
    with report.open("r", encoding="utf-8", newline="") as stream:
        for row in csv.DictReader(stream):
            stem = row["Asset"]
            path = CACHE / "Blender" / (stem + ".blend")
            check(RUNTIME / (stem + ".aoa"), row["Unity AOR1 SHA256"])
            files[path.name] = path, check(path, row["Blender SHA256"])
    expected = {p.stem + ".blend" for p in RUNTIME.glob("*.aoa")}
    if set(files) != expected | {report.name}:
        raise ValueError("Run verify_blends.py on the complete roster first")
    info = ("Age of Ascension     /     Blender 5.3     /     Legacy Defined Games\n\n"
            "Open any .blend independently. Materials are packed. BlenderAudit.csv lists\n"
            "armatures, texture counts and matching Unity rig hashes. The camp and shed\n"
            "are static. The wagon and the two siege families include mechanical rigs.\n"
            "These are editable bodies and structures. Unity adds modular rank equipment,\n"
            "crew identity, foliage accents and live motion in Assets/LivingSettlement/Workshop.\n"
            "See Tools/ArtProduction/README.md in the Unity project for the source pipeline.\n")
    return "Crownmere Blender", files, info


def pack(kind, destination):
    name, files, description = blender() if kind == "blender" else project()
    checks = "".join(digest + "  " + key + "\n" for key, (_, digest) in sorted(files.items()))
    extra = {"Source notes.txt": description, "Source checksums.sha256": checks}
    destination.parent.mkdir(parents=True, exist_ok=True)
    prefix = name + "/"
    with zipfile.ZipFile(destination, "x", zipfile.ZIP_DEFLATED, compresslevel=4) as out:
        for key, (path, digest) in files.items():
            out.write(path, prefix + key)
        for key, value in extra.items():
            out.writestr(prefix + key, value.encode("utf-8"))
    with zipfile.ZipFile(destination) as source:
        if len(source.namelist()) != len(files) + len(extra):
            raise ValueError("Unexpected archive entry")
        for key, (_, digest) in files.items():
            with source.open(prefix + key) as entry:
                if sha(entry) != digest:
                    raise ValueError("Changed during packing at " + key)
        for key, value in extra.items():
            if source.read(prefix + key).decode("utf-8") != value:
                raise ValueError("Incorrect manifest at " + key)
    with destination.open("rb") as content:
        checksum = sha(content)
    with destination.with_suffix(".zip.sha256").open("x", encoding="ascii") as report:
        report.write(checksum + "  " + destination.name + "\n")
    print("Verified", len(files), "files and both manifests")
    print(checksum, destination, destination.stat().st_size)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("kind", choices=("blender", "project"))
    parser.add_argument("destination", type=Path)
    opts = parser.parse_args()
    pack(opts.kind, opts.destination)
