"""Create the offline Crownmere review next to the packaged game from Git LFS."""
import argparse
import csv
from html import escape
import json
from pathlib import Path
import shutil

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = ROOT / "Review/Production/PlayReview"
SHOTS = [
    ("Roster/01-Roster", "Compare the five founders"),
    ("Interface/01c-Pin", "Identify a worker at maximum distance"),
    ("Gameplay/05-Cutting", "Cutting timber at the forest edge"),
    ("Gameplay/06-Hauling", "Carry a sealed load"),
    ("Gameplay/07-Joinery", "Edric works on the shed"),
    ("Gameplay/10-Play", "Follow the working settlement"),
    ("Progression/07-Returned", "Bram returns to Lumber at stage IV"),
    ("Angles/Founders", "Compare all five founders by profession"),
    ("Angles/Run", "Inspect the mounted stride"),
]
CHAPTERS = {
    "Crownmere": {"TIMBER": "Chopping", "BERRIES": "Gathering", "HAULING": "Hauling",
                  "SCOUTING": "Exploration", "CONSTRUCTION": "Building",
                  "LOCAL DELIVERY": "Delivery"},
    "Workshop": {"AT WORK": "Work poses", "THE GROVE": "Grove",
                 "CROWN CAVALRY": "Knights", "GROVE CAVALRY": "Centaurs",
                 "FLOWERING CANOPY": "Treewalkers", "SIEGE WORKSHOP": "Siege"},
}


def prepare(destination):
    media = destination / "Review"
    page = destination / "Crownmere.html"
    if media.exists() or page.exists():
        raise FileExistsError("Use a fresh handoff directory")
    gallery = []
    for name, title in SHOTS:
        if not (EVIDENCE / (name + ".png")).is_file():
            raise FileNotFoundError(name)
        src = "Review/" + name + ".png"
        gallery.append(f'<figure><a href="{src}"><img loading="lazy" alt="" src="{src}">'
                       f'<figcaption>{escape(title)} ↗</figcaption></a></figure>')
    cuts = {}
    for clip, wanted in CHAPTERS.items():
        with (EVIDENCE / (clip + ".tsv")).open(encoding="utf-8-sig", newline="") as f:
            rows = csv.DictReader(f, delimiter="\t")
            cuts[clip] = [[int(r["frame"]), wanted[r["section"]]]
                          for r in rows if r["section"] in wanted]
        if len(cuts[clip]) != len(wanted):
            raise ValueError("Review chapter names for " + clip)
        if not (EVIDENCE / (clip + ".mp4")).is_file():
            raise FileNotFoundError(clip)
    for path in EVIDENCE.rglob("*"):
        if path.is_symlink():
            raise ValueError("Unexpected link at " + str(path))
        if path.is_file():
            with path.open("rb") as f:
                if f.read(64).startswith(b"version https://git-lfs.github.com/spec/v1"):
                    raise ValueError("Pull LFS content first")
    template = Path(__file__).with_name("Review.html").read_text(encoding="utf-8")
    html = template.replace("__SCREENS__", "\n".join(gallery)).replace("__CUTS__", json.dumps(cuts))
    # Keep repository-relative Markdown in the source project. All playable
    # content, evidence, timings and local review links work without GitHub.
    shutil.copytree(EVIDENCE, media, ignore=shutil.ignore_patterns("*.md"))
    with page.open("x", encoding="utf-8", newline="\n") as f:
        f.write(html)
    print(page, len(gallery), "screenshots and", sum(map(len, cuts.values())), "film chapters")


if __name__ == "__main__":
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("folder", type=Path, help="Fresh Windows and source bundle directory")
    prepare(cli.parse_args().folder)
