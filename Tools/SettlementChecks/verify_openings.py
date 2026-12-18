"""Verify a complete Phase 15 run, optionally against a second serializer."""
import argparse
import csv
from collections import Counter
from decimal import Decimal
from itertools import product
from pathlib import Path


def records(root, filename):
    with (root / (filename + ".csv")).open(newline="", encoding="utf-8-sig") as data:
        return list(csv.DictReader(data))


def require(value, message):
    if not value:
        raise ValueError(message)


def index(row):
    return row["preset"], row["bank"], row["policy"], int(row["minutes"])


def verify(root):
    data = records(root, "Openings")
    stamps = list(product("ABC", ("West", "East"), ("Balanced", "Aggressive", "Conservative"), (10, 20, 30)))
    require([index(r) for r in data] == stamps, "Missing or repeated scenario or checkpoint")
    replays = records(root, "Replays")
    require([index(r) for r in replays] == stamps, "Missing replay")
    for row, proof in zip(data, replays):
        preset, bank, plan, minute = key = index(row)
        elapsed = minute * 60
        cost, seconds = {"A": (25, 30), "B": (25, 45), "C": (35, 30)}[preset]

        def value(name):
            return Decimal(row[name])

        def total(fields):
            return sum(value(k) for k in fields.split())

        def check(condition, info):
            require(condition, f"{key}  {info}")

        check((value("camp_food"), value("camp_seconds")) == (cost, seconds), "preset")
        check(value("first_order_s") == 0 and value("first_arrival_s") == seconds, "timing")
        check(5 + value("arrivals") == value("population") == total("civilians trainees soldiers"), "population")
        check(value("civilians") == total("lumber harvesters builders scouts miners idle_roles"), "workforce")
        check(value("orders") == total("arrivals held_beds"), "orders")
        check(value("arrivals") == total("camp_arrivals keep_arrivals"), "tier receipts")
        check(value("recruitment_food") == cost * value("camp_arrivals") + 22 * value("keep_arrivals"), "charges")
        check(value("recruitment_gold") == 0, "Gold charged")
        check(40 + value("food_delivered") == total("food held_food recruitment_food eaten"), "pantry")
        check(value("wood_delivered") == total("wood held_wood spent_wood"), "lumber")
        buildings = Counter(row["completed"].split())
        check(value("beds") == 8 + 5 * buildings["Cottage"] == total("population held_beds available_beds"), "beds")
        check(0 <= value("held_beds") <= value("peak_queue") <= 5 and value("available_beds") >= 0, "limits")
        check(buildings["Keep"] == int(row["keep_done_s"] != "NA"), "Keep count")
        check(total("working_queue_s queue_idle_s") == elapsed, "recruitment time")
        check(value("queue_idle_s") == total("idle_price_s idle_reserve_s idle_housing_s idle_other_s"), "idle causes")
        check(0 <= value("housing_stall_s") <= value("beds_booked_s") <= elapsed, "housing pressure")
        check((value("missed") == 0) == (row["first_missed_s"] == "NA"), "shortage time")
        check(proof["original_sha256"] == proof["replay_sha256"] and proof["comparison"] == "identical", "replay")
        check(int(proof["reloads"]) == {10: 10, 20: 14, 30: 18}[minute], "reload count")
        check(min(value(k) for k in ("food", "held_food", "recruitment_food", "wood", "held_wood")) >= 0, "negative stock")
        for field, result in row.items():
            check(result is not None and field is not None, "ragged CSV")
            if field.endswith("_s") and result != "NA" and field.startswith(("first_", "keep_", "starting_")):
                check(0 <= value(field) <= elapsed, "future observation " + field)
    print(f"PASS {root.name}  {len(data)} observations and identical snapshot replays, population, queue, housing and inventory ledgers")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("primary", type=Path)
    parser.add_argument("second", type=Path, nargs="?")
    args = parser.parse_args()
    verify(args.primary)
    if not args.second:
        return
    verify(args.second)
    for name in ("Openings", "Trace", "Downtime", "Graduates", "Enlistment", "Replays"):
        left, right = (records(path, name) for path in (args.primary, args.second))
        require(len(left) == len(right), name + " row count")
        for i, (a, b) in enumerate(zip(left, right), 2):
            # The Unity and SDK serializers use different JSON representations.
            if name == "Replays":
                for row in (a, b):
                    del row["original_sha256"], row["replay_sha256"]
            if a != b:
                fields = [field for field in a if a[field] != b.get(field)]
                raise ValueError(f"{name} row {i} differs on {fields}")
        print(f"PASS {name}  {len(left)} matching rows")


if __name__ == "__main__":
    main()
