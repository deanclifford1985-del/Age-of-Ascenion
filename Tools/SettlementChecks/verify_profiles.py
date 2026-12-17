"""Recompute the timing tables from raw Unity Windows player captures. Python 3.9+."""
import argparse
import csv
from math import ceil, isfinite
from pathlib import Path

DEFAULT = Path(__file__).resolve().parents[2] / "Review/Production/Performance"
KEYS = ["P", "H", "Space", "Home", "F", "F", "F2", "Zoom in", "Zoom out", "E", "Escape", "P"]


def require(value, reason):
    if not value:
        raise ValueError(reason)


def rows(root, name):
    with (root / (name + ".csv")).open(encoding="utf-8-sig", newline="") as source:
        return list(csv.DictReader(source))


def values(group, column):
    data = [float(row[column]) for row in group]
    require(all(isfinite(x) and x >= 0 for x in data), "Invalid samples in " + column)
    return data


def percentiles(summary, group, name, source, tests):
    # The player uses nearest ranks, then prints intervals to four decimals
    # and percentiles to three. Allow for rounding of both outputs.
    data = sorted(values(group, source))
    for p in tests:
        key = name + "P" + str(p) + "ms"
        measured = data[ceil(p * len(data) / 100) - 1]
        require(abs(float(summary[key]) - measured) < .0006, key + " disagrees with frame data")


def verify(root):
    data = rows(root, "Frames")
    summary = rows(root, "Summary")
    require(data and len(summary) == 4, "Incomplete trial")
    field = "view" in data[0]
    label = "view" if field else "units"
    stages = ["Normal", "Near", "Maximum", "Delivery"] if field else ["50", "100", "250", "500"]
    require([row[label] for row in summary] == stages, "Unexpected test order")
    require(sum(int(row["samples"]) for row in summary) == len(data), "Unaccounted samples")
    counts = []
    for row in summary:
        group = [f for f in data if f[label] == row[label]]
        require(len(group) == int(row["samples"]) > 0, "Wrong number of frames")
        require([int(f["frame"]) for f in group] == list(range(len(group))), "Frame sequence")
        require(int(row["residentMiB"]) > 0, "Missing working set")
        require(int(row["reservedMiB"]) >= int(row["allocatedMiB"]) > 0, "Allocator snapshot")
        if field:
            percentiles(row, group, "draw", "drawMs", (50, 95))
            percentiles(row, group, "wall", "intervalMs", (50, 95, 99))
        else:
            n = int(row["units"])
            require(n == int(row["visible"]), "Formation outside frame")
            require(min(n, 144) == int(row["rankVariants"]), "Incorrect rank distribution")
            require(int(row["warmup"]) == 60 and len(group) == 180, "Short formation run")
            animated = values(group, "animated")
            require(max(animated) <= n, "Too many animation updates")
            require(abs(sum(animated) / len(group) - float(row["animatedPerSample"])) < .0501,
                    "Staggered animation count")
            for col in ["pose", "render"]:
                percentiles(row, group, col, col + "Ms", (50,))
            percentiles(row, group, "frame", "frameMs", (50, 95, 99))
            percentiles(row, group, "wall", "intervalMs", (50, 95))
        counts.append(sum(v > 1000 / 60 for v in values(group, "intervalMs")))
    if field:
        events = rows(root, "Input")
        require([key["input"] for key in events] == KEYS, "Input sequence")
        require(all(key["delayFrames"] == "1" for key in events), "Check input delay")
        values(events, "eventToStateMs")
        outcome = (root / "Outcome.txt").read_text(encoding="utf-8-sig")
        require(outcome.startswith("PASS ") and " at 1x," in outcome, "Settlement did not finish")
        opening = root / "Opening.csv"
        if opening.exists():
            marked = rows(root, "Opening")
            require(len(marked) == 1 and marked[0] in data, "Lost the shed completion marker")
    return len(data), [row["wallP95ms"] for row in summary], counts


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("roots", nargs="*", type=Path, default=[DEFAULT],
                        help="One or more player trial folders, or a directory of trials")
    folders = sorted({f.parent for root in parser.parse_args().roots for f in root.rglob("Summary.csv")})
    require(folders, "No profile folders found")
    total = 0
    for folder in folders:
        try:
            samples, timings, counts = verify(folder)
        except (OSError, ValueError, KeyError) as exc:
            raise ValueError(f"{folder} - {exc}") from exc
        total += samples
        print(f"{folder.name:16} {samples:5} frames    wall p95 ms {'  '.join(timings)}"
              f"    over 1/60 s {counts}")
    print(f"Verified {len(folders)} trials and {total:,} frame records.")


if __name__ == "__main__":
    main()
