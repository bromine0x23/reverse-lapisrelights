"""Bake humanoid animation clips for the model viewer with Unity 2019.4.

The game stores every action as a Unity Mecanim humanoid muscle clip, which has
no plain transform curves.  This script drives `tools/unity-baker` in batch mode:
the Editor loads `Skl_Std` from `actors/skeletons.bdl`, samples each clip at
30 fps and writes quantized binary tracks to `models/animations/`.

    python tools/bake_animations.py                    # common + favor + favor/like
    python tools/bake_animations.py --merge --category battle --category dance

The Unity editor is taken from `--unity`, `UNITY_2019_4`, or the default Hub
installation.  Asset paths follow `LAPIS_ASSETS_DIR` like the other tools.
"""

from __future__ import annotations

import argparse
import json
import os
import subprocess
import sys
from pathlib import Path

APP = Path(__file__).resolve().parents[1]
REPO = APP.parents[1]
TOOLS = APP / "tools"
UNITY_PROJECT = TOOLS / "unity-baker"
DEFAULT_ASSETS = "assets/asset-202210111325-2-9d49b56a1f"

CATEGORY_BUNDLES = {
    "common": ["animations/actor/common.bdl"],
    "favor": [
        "animations/actor/favor/ar_poss.bdl",
        "animations/actor/favor/clothes.bdl",
        "animations/actor/favor/show.bdl",
    ],
    "favor-like": [],
    "theme-scene": [],
    "battle": [
        "animations/actor/battle/attack.bdl",
        "animations/actor/battle/debut.bdl",
        "animations/actor/battle/win_fail.bdl",
    ],
    "weapon": [
        "animations/actor/battle/wea_change.bdl",
    ],
    "battle-session": [],
    "story": [],
    "dance": [],
}
CATEGORY_GLOBS = {
    "favor-like": "animations/actor/favor/like/*.bdl",
    "theme-scene": "animations/actor/favor/theme_scene/*.bdl",
    "battle-session": "animations/actor/battle/session/*.bdl",
    "story": "animations/actor/story/*.bdl",
    "dance": "animations/dance/*.bdl",
}
DEFAULT_CATEGORIES = ["common", "favor", "favor-like"]


def assets_dir() -> Path:
    root = Path(os.environ.get("LAPIS_ASSETS_DIR", DEFAULT_ASSETS))
    return root if root.is_absolute() else REPO / root


def actors_dir() -> Path:
    return assets_dir() / "AssetBundles" / "assets" / "products" / "resources" / "actors"


def find_unity(explicit: str | None) -> Path:
    candidates: list[Path] = []
    if explicit:
        candidates.append(Path(explicit))
    env = os.environ.get("UNITY_2019_4")
    if env:
        candidates.append(Path(env))
    candidates.append(Path(r"E:\Program Files\Unity\Hub\Editor\2019.4.40f1c1\Editor\Unity.exe"))
    candidates.append(Path(r"C:\Program Files\Unity\Hub\Editor\2019.4.40f1c1\Editor\Unity.exe"))
    for base in (r"C:\Program Files\Unity\Hub\Editor", r"E:\Program Files\Unity\Hub\Editor"):
        candidates.extend(sorted(Path(base).glob("2019.4.*/Editor/Unity.exe"), reverse=True))
    for candidate in candidates:
        if candidate.is_file():
            return candidate
    raise SystemExit(
        "找不到 Unity 2019.4；用 --unity 或 UNITY_2019_4 指定 Unity.exe 路径。"
    )


def bundles_for(categories: list[str], actors: Path) -> list[str]:
    result: list[str] = []
    for category in categories:
        names = list(CATEGORY_BUNDLES[category])
        pattern = CATEGORY_GLOBS.get(category)
        if pattern:
            found = sorted(
                p.relative_to(actors).as_posix() for p in actors.glob(pattern)
            )
            if not found:
                raise SystemExit(f"分类 {category} 没有找到任何 bundle：{actors / pattern}")
            names.extend(found)
        for name in names:
            if not (actors / name).is_file():
                raise SystemExit(f"缺少 bundle：{actors / name}")
            result.append(name)
    return result


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument(
        "--category",
        action="append",
        choices=list(CATEGORY_BUNDLES),
        help="要烘焙的分类（可重复；默认 common / favor / favor-like）",
    )
    parser.add_argument("--merge", action="store_true", help="保留动作索引里其他分类的条目")
    parser.add_argument("--fps", type=int, default=30)
    parser.add_argument("--unity", default=None)
    parser.add_argument("--out", default=str(APP / "models" / "animations"),
                        help="轨道目录，索引写入同级的 <目录名>.index.json")
    parser.add_argument("--log", default=str(APP / ".cache" / "bake_animations.log"))
    parser.add_argument("--dry-run", action="store_true")
    args = parser.parse_args()

    categories = args.category or DEFAULT_CATEGORIES
    actors = actors_dir()
    if not actors.is_dir():
        raise SystemExit(f"资源目录不存在：{actors}")

    bundles = bundles_for(categories, actors)
    out = Path(args.out).resolve()
    log = Path(args.log).resolve()
    log.parent.mkdir(parents=True, exist_ok=True)

    command = [
        str(find_unity(args.unity)),
        "-batchmode",
        "-nographics",
        "-quit",
        "-projectPath",
        str(UNITY_PROJECT),
        "-executeMethod",
        "AnimationBaker.Bake",
        "-lapisActors",
        str(actors),
        "-lapisOut",
        str(out),
        "-lapisFps",
        str(args.fps),
        "-lapisBundles",
        ";".join(bundles),
        "-logFile",
        str(log),
    ]
    if args.merge:
        command.extend(["-lapisMerge", "true"])

    print(f"categories : {', '.join(categories)}")
    print(f"bundles    : {len(bundles)}")
    print(f"unity      : {command[0]}")
    print(f"output     : {out}")
    if args.dry_run:
        return 0

    result = subprocess.run(command, cwd=REPO)
    if result.returncode != 0:
        print(f"\nUnity 退出码 {result.returncode}；日志末尾：", file=sys.stderr)
        try:
            lines = log.read_text(encoding="utf-8", errors="replace").splitlines()
        except OSError:
            lines = []
        for line in lines[-40:]:
            print("  " + line, file=sys.stderr)
        return result.returncode

    index_path = out.with_name(out.name + ".index.json")
    data = json.loads(index_path.read_text(encoding="utf-8"))
    counts: dict[str, int] = {}
    for clip in data.get("clips", []):
        counts[clip["category"]] = counts.get(clip["category"], 0) + 1
    size = sum(p.stat().st_size for p in out.rglob("*.bin"))
    print(f"\nwrote {index_path}")
    print(f"clips {len(data.get('clips', []))}: " + ", ".join(f"{k}={v}" for k, v in sorted(counts.items())))
    print(f"binary {size / 1e6:.2f} MB, {len(data.get('bones', []))} bones, {data.get('fps')} fps")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
