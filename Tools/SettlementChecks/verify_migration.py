"""Independently unpack a compact five-founder save and compare it with its original."""
import argparse
import base64
import hashlib
import json
from pathlib import Path
import struct


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def verify(original, compact):
    old, envelope = read(original), read(compact)
    if old["version"] != 1 or envelope["version"] != 2:
        raise ValueError("Expected a V1 simulation and V2 save")
    data = base64.b64decode(envelope["map"], validate=True)
    if hashlib.sha256(data).digest() != base64.b64decode(envelope["checksum"], validate=True):
        raise ValueError("Incorrect map checksum")
    current = envelope["state"]
    cells = len(old["fog"])
    if current["fog"] or list(data[:cells]) != old["fog"]:
        raise ValueError("Fog differs")
    current["fog"] = list(data[:cells])
    jobs = {x["id"]: x for x in current["jobs"]}
    if len(jobs) != len(current["jobs"]):
        raise ValueError("Repeated job ID")
    nodes = iter(struct.iter_unpack("<HHHBB", data[cells:]))
    all_jobs = []
    for i in range(len(old["jobs"])):
        if i in jobs:
            all_jobs.append(jobs.pop(i))
            continue
        cell, door, owner, remaining, flags = next(nodes)
        if flags & ~3:
            raise ValueError("Unknown job flags")
        all_jobs.append(dict(type=flags & 1, id=i, cell=cell, access=door-1, owner=owner,
                             remaining=remaining, paid=0, cancelled=False, complete=remaining == 0,
                             progress=0, contributions=[] if flags & 2 else None))
    if jobs or next(nodes, None) is not None:
        raise ValueError("Extra job records")
    current["jobs"] = all_jobs
    if (current.pop("rosterVersion"), current.pop("nextPersonId")) != (1, 6):
        raise ValueError("Unexpected resident ledger")
    if len(current["people"]) != 5:
        raise ValueError("Expected the original five residents")
    for resident in current["people"]:
        if resident.pop("admissionKey") != 0 or resident.pop("fromHousehold") is not False:
            raise ValueError("Unexpected founder transaction")
    if current != old:
        changes = [k for k in old.keys() | current.keys() if k not in current or
                   k not in old or old[k] != current[k]]
        raise ValueError("Changed fields: " + ", ".join(sorted(changes)))
    print(f"PASS  {compact.name}  tick {old['ticks']}  {cells} fog cells  "
          f"{len(all_jobs)} ordered tickets  five founders  all original values match")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("original", type=Path)
    parser.add_argument("converted", nargs="+", type=Path)
    args = parser.parse_args()
    for path in args.converted:
        verify(args.original, path)
