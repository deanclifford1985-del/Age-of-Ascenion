"""Pack a clean, verifiable Windows playtest for one Unity build. Python 3.9+."""
import argparse
import hashlib
from pathlib import Path
import re
import zipfile


PAYLOAD = (
    "Age of Ascension.exe", "Age of Ascension_Data", "D3D12", "MonoBleedingEdge",
    "UnityPlayer.dll", "UnityCrashHandler64.exe", "dstorage.dll", "dstoragecore.dll",
)
MODES = {
    "Crownmere Crossing": "-battle",
    "Crownmere Crossing Grove": "-battle -grove",
    "Armory Practice": "-industry",
    "First Play West": "-firstPlay",
    "First Play East": "-firstPlay -east",
    "Unit Showcase": "-showcase",
    "Unit Showcase Direct3D 11": "-force-d3d11 -showcase",
    "Wagon Opening": "-wagon",
    "Career Training": "-training",
    "Direct3D 11": "-force-d3d11",
}
PREFIX = "Age of Ascension/"


def sha(stream):
    parts = hashlib.sha256()
    for block in iter(lambda: stream.read(2**20), b""):
        parts.update(block)
    return parts.hexdigest()


def pack(root, target, revision):
    build = (root / "BuildSummary.txt").read_text(encoding="utf-8-sig")
    if "StandaloneWindows64    Succeeded" not in build or "Errors    0" not in build:
        raise ValueError("Use a successful stand-alone Windows build")
    if not re.fullmatch("[0-9a-f]{7,40}", revision):
        raise ValueError("Supply the tested source commit")
    files = {}
    for name in PAYLOAD:
        entry = root / name
        if not entry.exists():
            raise FileNotFoundError(entry)
        for path in sorted(entry.rglob("*")) if entry.is_dir() else [entry]:
            if path.is_file():
                path.resolve().relative_to(root.resolve())
                files[PREFIX + path.relative_to(root).as_posix()] = path
    guide = Path(__file__).with_name("PLAY.txt").read_text(encoding="utf-8")
    extras = {PREFIX + "PLAY.txt": guide.format(revision=revision).replace("\n", "\r\n")}
    sample = "Crownmere-trials.example.json"
    extras[PREFIX + sample] = Path(__file__).with_name(sample).read_text(encoding="utf-8")
    practice = "Armory-Practice.json"
    extras[PREFIX + practice] = Path(__file__).with_name(practice).read_text(encoding="utf-8-sig")
    for name, flag in MODES.items():
        extras[PREFIX + name + ".cmd"] = (
            '@echo off\r\nstart "" /D "%~dp0" "%~dp0Age of Ascension.exe" ' + flag + '\r\n')
    target.parent.mkdir(exist_ok=True, parents=True)
    with zipfile.ZipFile(target, "x", zipfile.ZIP_DEFLATED, compresslevel=6) as archive:
        for name, path in files.items():
            archive.write(path, name)
        for name, content in extras.items():
            archive.writestr(name, content)
    with zipfile.ZipFile(target) as archive:
        if set(archive.namelist()) != set(files).union(extras):
            raise ValueError("Unexpected file in archive")
        for name, path in files.items():
            with archive.open(name) as inside, path.open("rb") as original:
                if sha(inside) != sha(original):
                    raise ValueError("Payload mismatch at " + name)
        for name, content in extras.items():
            if archive.read(name).decode("utf-8") != content:
                raise ValueError("Launch guide mismatch at " + name)
    with target.open("rb") as result:
        checksum = sha(result)
    with target.with_suffix(".zip.sha256").open("x", encoding="ascii") as f:
        f.write(checksum + "  " + target.name + "\n")
    print(f"Verified {len(files)} runtime files, {len(MODES)} launchers, PLAY.txt, Armory practice and trial template")
    print(checksum, target, target.stat().st_size)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("build", type=Path)
    parser.add_argument("zip", type=Path)
    parser.add_argument("revision")
    args = parser.parse_args()
    pack(args.build, args.zip, args.revision)
