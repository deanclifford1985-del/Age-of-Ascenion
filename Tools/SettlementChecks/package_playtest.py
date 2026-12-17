"""Build a single offline Crownmere playtest worksheet from recorded Unity views."""
import argparse
import base64
import csv
import json
import re
from pathlib import Path
import struct

ROOT = Path(__file__).resolve().parents[2]
CAPTURES = ROOT / "Review/Production/PlayReview/Recognition"
VIEWS = ROOT / "docs/images"
ZOOMS = ("Maximum", "Normal", "Near")


def image(path):
    data = path.read_bytes()
    if data[:8] != b"\x89PNG\r\n\x1a\n" or struct.unpack(">II", data[16:24]) != (1920, 1080):
        raise ValueError(f"Expected a 1920 x 1080 Unity PNG at {path}. Check Git LFS.")
    return "data:image/png;base64," + base64.b64encode(data).decode("ascii")


def sources():
    names = {f"{zoom}-{number}" for zoom in ZOOMS for number in (1, 2, 3)}
    keys = {}
    with (CAPTURES / "Key.csv").open(encoding="utf-8-sig", newline="") as rows:
        for row in csv.DictReader(rows):
            name = row["sheet"]
            group = keys.setdefault(name, [])
            rank, team = int(row["rank"]), row["faction"]
            if (name not in names or int(row["slot"]) != len(group) + 1 or len(group) >= 12
                    or team not in ("Grove", "Crown") or rank not in range(1, 5)
                    or row["detail"] != str(("Near", "Normal", "Maximum").index(name.split("-")[0]))):
                raise ValueError(f"Invalid figure on {name}")
            group.append([team, row["role"], rank])
    if set(keys) != names or any(len(v) != 12 for v in keys.values()):
        raise ValueError("Expected nine complete groups")
    roles = [{(i[0], i[1]) for k, v in keys.items() if k.startswith(z) for i in v} for z in ZOOMS]
    if len(roles[0]) != 36 or roles[0] != roles[1] or roles[1] != roles[2]:
        raise ValueError("Expected the same 36 faction and role pairs at each distance")
    pictures = {name: image(CAPTURES / (name + ".png")) for name in sorted(names)}
    for stage in ("after", "royal"):
        scenes = ["island", "bridge", "west", "overview"]
        if stage == "royal":
            scenes.extend(["herald", "keep"])
        for scene in scenes:
            pictures[stage + "-" + scene] = image(VIEWS / stage / (scene + ".png"))
    return keys, pictures


def build(dest, revision="local"):
    if not re.fullmatch(r"local|[0-9a-f]{7,40}", revision):
        raise ValueError("Supply the build's short or full commit hash")
    keys, pictures = sources()
    text = Path(__file__).with_name("Playtest.html").read_text(encoding="utf-8")
    for token, data in [("/*KEY*/{}", keys), ("/*IMAGES*/{}", pictures),
                        ('/*REVISION*/"local"', revision)]:
        if text.count(token) != 1:
            raise ValueError(f"Template needs a single {token} placeholder")
        text = text.replace(token, json.dumps(data, separators=(",", ":")).replace("</", r"<\/"))
    dest.parent.mkdir(exist_ok=True, parents=True)
    with dest.open("x", encoding="utf-8", newline="\n") as output:
        output.write(text)
    if dest.read_text(encoding="utf-8") != text:
        raise ValueError("Worksheet failed readback")
    print(f"Verified 108 positions and {len(pictures)} original captures in {dest}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("destination", type=Path)
    parser.add_argument("--revision", default="local")
    args = parser.parse_args()
    build(args.destination, args.revision)
