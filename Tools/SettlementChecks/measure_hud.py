"""Verify native player capture dimensions, camera parity and panel area.

Run with paths to the OldHud and NewHud capture folders, in that order.
"""
import argparse
import csv
import math
from pathlib import Path
import struct

SIZES = [(1280, 720), (1920, 1080), (2560, 1440), (3440, 1440)]
VIEWS = ["Selected", "Build", "Career", "Tab1", "Tab2", "Menu", "Roster", "OrdersLog", "Details"]
SCALES = [85, 90, 100, 110]


def rows(directory, filename):
    with (directory / filename).open(encoding="utf-8-sig", newline="") as stream:
        return list(csv.DictReader(stream))


def require(ok, message):
    if not ok:
        raise ValueError(message)


def dimensions(path):
    with path.open("rb") as stream:
        require(stream.read(8) == b"\x89PNG\r\n\x1a\n", path)
        stream.seek(16)
        return struct.unpack(">II", stream.read(8))


def area(directory, width, height, expected):
    panels = [p for p in rows(directory, "Panels.csv")
              if int(p["width"]) == width and int(p["height"]) == height]
    require(len(panels) == expected == len({p["panel"] for p in panels}), panels)
    boxes = [tuple(int(p[k]) for k in ["x", "y", "w", "h"]) for p in panels]
    require(all(0 <= x < x + dx <= width and 0 <= y < y + dy <= height
                for x, y, dx, dy in boxes), boxes)
    # Partition on rectangle edges. Count each covered cell exactly once.
    xs = sorted({v for x, y, dx, dy in boxes for v in (x, x + dx)})
    ys = sorted({v for x, y, dx, dy in boxes for v in (y, y + dy)})
    return sum((right - left) * (bottom - top)
               for left, right in zip(xs, xs[1:]) for top, bottom in zip(ys, ys[1:])
               if any(x <= left < x + dx and y <= top < y + dy for x, y, dx, dy in boxes))


def verify(before, after):
    old, new = [rows(d, "Camera.csv") for d in [before, after]]
    require(len(old) == len(new) == len(SIZES), "Expected four matched camera records")
    print("width,height,oldPixels,newPixels,oldPct,newPct,relativeReductionPct")
    for (width, height), a, b in zip(SIZES, old, new):
        require(a.keys() == b.keys(), "Camera schema mismatch")
        require((int(a["width"]), int(a["height"]), int(a["id"])) == (width, height, 1), a)
        for key in a:
            require(math.isclose(float(a[key]), float(b[key]), rel_tol=0, abs_tol=.0001),
                    (key, a[key], b[key]))
        prefix = f"{width}x{height}"
        require(dimensions(before / f"{prefix}.png") == (width, height), prefix)
        for scale in SCALES:
            require(dimensions(after / f"{prefix}-{scale}.png") == (width, height), (prefix, scale))
        first = area(before, width, height, 8)
        last = area(after, width, height, 5)
        pct = 100 / (width * height)
        reduction = 100 * (1 - last / first)
        print(width, height, first, last, f"{pct * first:.2f}", f"{pct * last:.2f}",
              f"{reduction:.2f}", sep=",")
        require(reduction >= 10, f"Insufficient change at {prefix}")
    todo = {(w, h, v, s) for w, h in SIZES for v in VIEWS for s in SCALES}
    for row in rows(after, "Readability.csv"):
        state = (int(row["width"]), int(row["height"]), row["view"], int(row["scale"]))
        require(state in todo, state)
        todo.remove(state)
        require(int(row["smallestTextPx"]) >= 14 and int(row["buttons"]) > 0, row)
        require(not any(int(row[key]) for key in ["shortened", "overflow", "intersections"]), row)
    require(not todo, todo)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("before", type=Path)
    parser.add_argument("after", type=Path)
    args = parser.parse_args()
    verify(args.before, args.after)
