"""Assemble an offline visual review using the pinned originals and actual Unity captures."""
import argparse
import base64
import hashlib
import json
from pathlib import Path
import struct
import subprocess

ROOT = Path(__file__).resolve().parents[2]
REFERENCE = "53c08e0c395db94609f249ab4a414f0f25a85113"
# Row and column guides in the original PNG coordinates. No source pixels are edited.
GUIDES = {
    "Crown-Trades": ([84, 379, 667, 1005], [252, 557, 864, 1170, 1515]),
    "Crown-Foundations": ([76, 295, 516, 734, 1005], [296, 594, 890, 1188, 1515]),
    "Crown-Resources": ([84, 379, 672, 1005], [210, 530, 850, 1170, 1515]),
    "Crown-Cavalry": ([84, 382, 679, 1005], [240, 575, 879, 1188, 1515]),
    "Crown-Command": ([83, 377, 667, 1005], [235, 570, 863, 1166, 1515]),
    "Crown-Siege": ([93, 490, 924], [219, 580, 915, 1265, 1658]),
    "Grove-Siege": ([86, 461, 925], [204, 540, 868, 1220, 1655]),
    "Grove-Foundations": ([76, 307, 508, 725, 1005], [283, 584, 888, 1193, 1515]),
    "Grove-Cavalry": ([73, 371, 655, 1005], [204, 545, 855, 1160, 1515]),
    "Grove-Command": ([80, 377, 665, 1005], [219, 550, 845, 1150, 1515]),
    "Grove-Trades": ([80, 381, 670, 1005], [221, 550, 845, 1156, 1515]),
    "Grove-Resources": ([80, 376, 667, 1005], [215, 546, 842, 1155, 1515]),
}


def git(*args):
    return subprocess.check_output(["git", "--no-optional-locks", *args], cwd=ROOT)


def png(data):
    if not data.startswith(b"\x89PNG\r\n\x1a\n"):
        raise ValueError("Missing PNG. Check Git LFS and fetch the art branch.")
    width, height = struct.unpack(">II", data[16:24])
    encoded = base64.b64encode(data).decode("ascii")
    return dict(w=width, h=height, sha256=hashlib.sha256(data).hexdigest(),
                image="data:image/png;base64,"+encoded)


def build(dest):
    ledger = (ROOT / "UNIT_ASSET_STATUS.md").read_text(encoding="utf-8").splitlines()
    sheets = []
    for name, (ys, xs) in GUIDES.items():
        art = png(git("show", REFERENCE + ":Docs/UnitConcepts/" + name + ".png"))
        capture = png((ROOT / "Review/Production/Gallery" / (name+".png")).read_bytes())
        rows = [line.strip("|").strip().split(" | ") for line in ledger
                if line.startswith("| ") and ("/"+name+".png)") in line]
        roles = [row[1] for row in rows[::4]]
        assert len(roles) == len(ys)-1 and len(rows) == 4*len(roles)
        for n, row in enumerate(rows):
            assert len(row) == 11 and row[1] == roles[n//4]
            assert row[2] == ("I", "II", "III", "IV")[n % 4]
            assert f"{n//4+1}/{row[2]}]" in row[3] and REFERENCE in row[3]
        assert xs[-1] < art["w"] and ys[-1] < art["h"]
        sheets.append(dict(key=name, roles=roles, rows=ys, cols=xs, art=art, unity=capture,
                           facts=[[r[4], r[6], r[7], r[8]] for r in rows]))
    assert sum(len(s["roles"]) for s in sheets) == 36
    template = Path(__file__).with_name("Comparison.html").read_text(encoding="utf-8")
    assert template.count("/*SHEET_DATA*/[]") == 1
    payload = json.dumps(sheets, ensure_ascii=True, separators=(",", ":")).replace("</", r"<\/")
    html = template.replace("/*SHEET_DATA*/[]", payload)
    dest.parent.mkdir(exist_ok=True, parents=True)
    with dest.open("x", encoding="utf-8", newline="\n") as page:
        page.write(html)
    assert dest.read_text(encoding="utf-8") == html
    print("12 paired originals and renders, 144 variants", dest, dest.stat().st_size)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("destination", type=Path)
    build(parser.parse_args().destination)
