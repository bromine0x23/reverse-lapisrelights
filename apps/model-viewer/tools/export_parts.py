"""Export individual avatar parts referenced by the model catalog
(`models/manifest.json`, `models/characters/<short>.json` and the export-only
Unity asset map `models/parts.index.json`).

    python export_parts.py                       # every part of every character
    python export_parts.py --character TIA LIN   # only these characters
    python export_parts.py --slot Body Ornament  # only these slots
    python export_parts.py --limit 40            # smoke test

Each part becomes `models/parts/<dir>/<key>/model.glb` (+ model.json) containing the
part's own skeleton, skin and textures, with attach parts anchored to the
canonical `Skl_Std` skeleton.  The viewer combines the parts freely.
"""

from __future__ import annotations

import argparse
import json
import os
import sys
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(Path(__file__).resolve().parent))

MODELS = ROOT / "models"
PARTS_DIR = MODELS / "parts"


def export_one(task: dict) -> dict:
    from lapis_assets import AssetLibrary
    from export_avatar import AvatarExporter

    if task.get("assets_dir"):
        os.environ["LAPIS_ASSETS_DIR"] = task["assets_dir"]
    lib = AssetLibrary()
    out = PARTS_DIR / task.get("dir", "other") / task["key"]
    exporter = AvatarExporter(lib, out, task["label"])
    exporter.add_skeleton()
    exporter.add_part(task["asset"], "Part")
    result = exporter.finish()
    return {
        "key": task["key"],
        "bytes": result["stats"]["bytes"],
        "warnings": result["warnings"],
    }


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--character", nargs="*", default=[], help="short names, e.g. TIA LIN")
    parser.add_argument("--slot", nargs="*", default=[], help="Head Hair Body Ornament ...")
    parser.add_argument("--limit", type=int, default=0)
    parser.add_argument("--workers", type=int, default=max(1, min(6, (os.cpu_count() or 2) // 2)))
    parser.add_argument("--skip-existing", action="store_true")
    parser.add_argument("--assets-dir", default=None)
    args = parser.parse_args()

    if args.assets_dir:
        os.environ["LAPIS_ASSETS_DIR"] = args.assets_dir

    manifest = json.loads((MODELS / "manifest.json").read_text(encoding="utf-8"))
    characters = []
    parts: dict[str, dict] = {}
    for entry in manifest["characters"]:
        # newer catalogs keep the per-character data in `characters/<key>.json`
        chara = entry
        if "slots" not in chara:
            chara = {**entry, **json.loads((MODELS / entry["file"]).read_text(encoding="utf-8"))}
        characters.append(chara)
        parts.update(chara.get("parts") or {})

    # Unity asset paths live in the export-only index, not in the viewer files
    assets_path = MODELS / "parts.index.json"
    assets: dict[str, str] = {}
    if assets_path.exists():
        assets = json.loads(assets_path.read_text(encoding="utf-8")).get("assets") or {}

    wanted_chars = {c.upper() for c in args.character}
    wanted_slots = {s for s in args.slot}

    selected_keys: set[str] = set()
    for chara in characters:
        if wanted_chars and chara["short"].upper() not in wanted_chars:
            continue
        for slot, items in chara["slots"].items():
            if wanted_slots and slot not in wanted_slots:
                continue
            for item in items:
                selected_keys.add(item if isinstance(item, str) else item["key"])

    tasks = []
    for key in sorted(selected_keys):
        part = parts.get(key)
        if not part:
            continue
        asset = assets.get(key) or part.get("asset")
        if not asset:
            continue
        part_dir = part.get("dir") or "other"
        if args.skip_existing and (PARTS_DIR / part_dir / key / "model.glb").exists():
            continue
        tasks.append({
            "key": key,
            "dir": part_dir,
            "asset": asset,
            "label": part.get("name") or key,
            "assets_dir": args.assets_dir,
        })
    if args.limit:
        tasks = tasks[: args.limit]

    print(f"exporting {len(tasks)} parts with {args.workers} workers ...")
    ok = 0
    failed = 0
    if args.workers <= 1:
        for i, task in enumerate(tasks, 1):
            try:
                res = export_one(task)
                ok += 1
                print(f"[{i}/{len(tasks)}] {task['key']} {res['bytes'] / 1e6:.1f} MB")
                for warning in res.get("warnings") or []:
                    print(f"    ! {task['key']}: {warning}")
            except Exception as exc:  # noqa: BLE001
                failed += 1
                print(f"[{i}/{len(tasks)}] FAILED {task['key']}: {exc}")
    else:
        with ProcessPoolExecutor(max_workers=args.workers) as pool:
            futures = {pool.submit(export_one, task): task for task in tasks}
            done = 0
            for future, task in futures.items():
                done += 1
                try:
                    res = future.result()
                    ok += 1
                    print(f"[{done}/{len(tasks)}] {task['key']} {res['bytes'] / 1e6:.1f} MB")
                    for warning in res.get("warnings") or []:
                        print(f"    ! {task['key']}: {warning}")
                except Exception as exc:  # noqa: BLE001
                    failed += 1
                    print(f"[{done}/{len(tasks)}] FAILED {task['key']}: {exc}")

    print(f"done: {ok} exported, {failed} failed")
    return 0 if failed == 0 else 1


if __name__ == "__main__":
    raise SystemExit(main())
