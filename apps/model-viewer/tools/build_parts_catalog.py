"""Build a per-slot avatar-part catalog from the game's MasterData.

    python build_parts_catalog.py [--parts-dir models/parts] [--assets-dir ...]

Reads `MasterData/master_data.sqlite3` (+ `JP/master_data_lang.sqlite3`):

- `CharacterRole`      -> character id / name / ActorID / CharAvatarListID / Team / StandOrder
- `CharacterTeam`      -> unit name + TeamOrder (sidebar grouping and display order)
- `ActorData`          -> short name (from ScaleSettingsAsset) + DefaultAvatars
- `CharAvatarListData` -> AvatarData ids available to the character
- `AvatarData`         -> slot(s), asset path, display-name text id
- `AvatarAsset`        -> per-character path overrides for shared outfits

Writes a small index `models/manifest.json` (teams / slot order / expression
names / character index) plus one `models/characters/<short>.json` per
character with its slot key lists, facial data and part table, an
export-only `models/parts.index.json` (part key -> Unity asset path) and the
hand-editable `models/parts.names.csv` (part key / display name / dir / bundle).
Every part is keyed by its asset name (lowercase) and stored under its avatar
folder, so the web viewer can load `models/parts/<dir>/<key>/model.glb`.
"""

from __future__ import annotations

import argparse
import csv
import datetime
import json
import os
import re
import sqlite3
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
MODELS = ROOT / "models"
REPO = Path(__file__).resolve().parents[3]

# synthetic team for the shared mob model (`avatars/m01`); keeping it a real
# team keeps the viewer grouping logic uniform
MOB_TEAM_ID = 900
MOB_TEAM = {"id": MOB_TEAM_ID, "name": "其他", "order": 999}

# part name family -> slot, used for bundles that have no AvatarData row
SLOT_BY_FAMILY = {
    "suit": "Body",
    "hat": "Ornament",
    "vis": "FaceUp",
    "mask": "FaceDown",
    "face": "FaceDown",
    "tail": "Waist",
    "bac": "Back",
}
SKIP_BUNDLE_STEMS = {"human", "materials", "textures", "models"}

# Display order used by the viewer matches docs/logic/Characters.md and is read
# straight from MasterData: `CharacterTeam.TeamOrder` orders the units
# (LiGHTs, IV KLORE, この花は乙女, シュガーポケッツ, Sadistic★Candy, supernova,
# Ray) and `CharacterRole.StandOrder` orders characters inside a unit.


def data_dir() -> Path:
    env = os.environ.get("LAPIS_ASSETS_DIR", "assets/asset-202210111325-2-9d49b56a1f")
    p = Path(env)
    if not p.is_absolute():
        p = Path(__file__).resolve().parents[3] / p
    return p / "MasterData"


_ROOTS_CACHE: list[Path] | None = None
_BUNDLE_CACHE: dict[str, bool] = {}


def resource_roots() -> list[Path]:
    """Bundle roots (main asset dir first, then `assets/asset-latest`)."""
    global _ROOTS_CACHE
    if _ROOTS_CACHE is not None:
        return _ROOTS_CACHE
    env = os.environ.get("LAPIS_ASSETS_EXTRA_DIRS", "")
    roots: list[Path] = []
    main = Path(os.environ.get("LAPIS_ASSETS_DIR", "assets/asset-202210111325-2-9d49b56a1f"))
    if not main.is_absolute():
        main = REPO / main
    roots.append(main / "AssetBundles" / "assets" / "products" / "resources")
    if env:
        for item in env.split(os.pathsep):
            if item.strip():
                p = Path(item.strip())
                if not p.is_absolute():
                    p = REPO / p
                roots.append(p / "AssetBundles" / "assets" / "products" / "resources")
    else:
        extra = main.parent / "asset-latest" / "AssetBundles" / "assets" / "products" / "resources"
        if extra.exists():
            roots.append(extra)
    _ROOTS_CACHE = [r for r in roots if r.exists()]
    return _ROOTS_CACHE


def bundle_available(asset_path: str) -> bool:
    parent, _, _ = (asset_path or "").replace("\\", "/").rpartition("/")
    if not parent:
        return False
    rel = (parent + ".bdl").replace("\\", "/").lower()
    cached = _BUNDLE_CACHE.get(rel)
    if cached is None:
        cached = any((root / rel).exists() for root in resource_roots())
        _BUNDLE_CACHE[rel] = cached
    return cached


def _avatar_setting_name(bundle_path: Path) -> str | None:
    """Name of the `AvatarSetting` inside a bundle (None for helper bundles)."""
    try:
        import UnityPy
    except Exception:  # noqa: BLE001
        return None

    try:
        env = UnityPy.load(str(bundle_path))
    except Exception:  # noqa: BLE001
        return None
    for obj in env.objects:
        if obj.type.name != "MonoBehaviour":
            continue
        try:
            tt = obj.read_typetree()
        except Exception:  # noqa: BLE001
            continue
        if "m_Type" in tt and "m_Prefab" in tt:
            name = (tt.get("m_Name") or "").strip()
            if name:
                return name
    return None


# slot ordering: character parts first (base face/hair, R, SR, SSR, UR, event,
# others), then shared parts (all/ before base/), each group by version and id
RARITY_ORDER = {"base": -1, "r": 0, "sr": 1, "ssr": 2, "ur": 3, "eve": 4, "other": 5}
_GROUP_RE = re.compile(r"^ava_[a-z0-9]+?_(ssr|sr|ur|r|eve)?(\d+)$")

# `shapeId` letters map to the mesh's `<part><letter>_GEO` blend shapes
SHAPE_IDS = "ABCDEFGHIJ"

# `eFaceExpression` enum names (Assembly-CSharp).  `expressioneventdata.bdl`
# only covers the ids the scripts use; the facial data of several characters
# also ships variants like `ANXIETY`, `SMILE_ALL` or `happy5`, which only the
# enum names.
FACE_EXPRESSION_NAMES = """
1 USUALLY
2 ANGRY
3 SAD
4 HAPPY
5 THINK
6 SURPRISE
7 SERIOUS
8 SHY
9 BAD
10 BITTER_SMILE
11 DOYA
12 DELSION
13 RELAX
14 ANIXUETY
15 PANIC
16 SERIOUSLY
17 AMAZEED
18 WORRY
19 EMBARRASSED
20 SHY_SMILE
21 EMBARRASSED_SMILE
22 ANXIETY
23 HAPPINESS
24 TRY_HARD
25 LOUR
26 LOOKS_VERY_SORRY
27 CRY_WITH_JOY
28 SORROWFUL
29 NERVOUS
30 FORCED_SMILE
31 CRY
32 PAIN
33 INDIGNANT
34 EARNEST
35 VAINLY_ATTEMPT2
36 FLUSTERED
37 FRANTIC
38 ASTONISHMENT
39 THINKING_SERIOUSLY
40 BLUSHING_BUT_COLD
41 LISTLESS
42 ANIXUETY2
43 WINK
44 RELAX2
45 IMMERSION
46 SQUEEZE_YOUR_EYES_WITHOUT_LAUGHING
47 WAIL
48 CLOSE_YOUR_EYES_AND_CRY
49 BE_SCARED
50 SOME_HELPLESS
51 LOSE_ONES_MIND
52 MYSTERIOUS
53 BE_EXCITED2
54 CHUUNIBYOU
55 CHUUNIBYOU_2
56 LAUGH
57 PRIMNESS
58 ANGRY1
59 LANGUOR
97 SMILE_ALL
98 PANIC_ALL
99 SHY_ALL
100 DOYA_ALL
101 USUALLY2
102 ANGRY2
103 SAD2
104 HAPPY2
105 THINK2
106 SURPRISE2
107 SERIOUS2
108 SHY2
109 BAD2
110 BITTER_SMILE2
111 DOYA2
198 LAZY
199 MOE
200 blink
201 USUALLY3
202 ANGRY3
203 SAD3
204 HAPPY3
205 THINK3
206 SURPRISE3
207 SERIOUS3
208 SHY3
209 BAD3
210 BITTER_SMILE3
211 DOYA3
212 wink2
213 happy4
214 happy5
215 openmouse
216 openmouse2
217 tired
218 what
219 openeye
999 UNKNOWN
"""


def enum_expression_names() -> dict[int, str]:
    names = {}
    for line in FACE_EXPRESSION_NAMES.strip().splitlines():
        eid, _, name = line.strip().partition(" ")
        if eid.isdigit() and name:
            names[int(eid)] = name
    return names


def read_expression_names() -> tuple[dict[int, str], dict[int, float]]:
    """Expression id -> name and id -> transition duration.

    `eFaceExpression` is complete (includes ids only the facial data uses),
    `expressioneventdata.bdl` names the ids the scripts actually play and
    carries each expression's `transitionDuration` (0.1–0.5 s).
    """
    names = enum_expression_names()
    transitions: dict[int, float] = {}
    rel = "actors/settings/expressioneventdata.bdl"
    path = next((root / rel for root in resource_roots() if (root / rel).exists()), None)
    if path is None:
        return names, transitions
    try:
        import UnityPy
    except Exception:  # noqa: BLE001
        return names, transitions
    try:
        env = UnityPy.load(str(path))
    except Exception:  # noqa: BLE001
        return names, transitions
    for obj in env.objects:
        if obj.type.name != "MonoBehaviour":
            continue
        try:
            tt = obj.read_typetree()
        except Exception:  # noqa: BLE001
            continue
        eid = tt.get("expression")
        name = (tt.get("m_Name") or "").strip()
        if eid is None:
            continue
        duration = tt.get("transitionDuration")
        if duration is not None:
            transitions[eid] = round(float(duration), 3)
        if not name:
            continue
        # keep the plainest name for duplicated ids
        if eid not in names or len(name) < len(names[eid]):
            names[eid] = name
    return names, transitions


def read_facial_expressions(short: str) -> tuple[list[dict], dict | None]:
    """Per-character `FAC_*` facial data from `human.bdl`.

    Each entry: expression id, auto blink, cheek / forehead shade / eye
    parameters and the blend shape weights split by `eFacialParts`
    (1 = brow, 2 = eye, 4/5/6 = mouth open / half close / close).

    Also returns the character's blink settings (`BlinkDuration`,
    `BlinkInterval`, `BlinkThreshold`, `BlinkCurve`) used by auto blink.
    """
    empty: tuple[list[dict], dict | None] = ([], None)
    rel = f"actors/avatars/{short.lower()}/human.bdl"
    path = next((root / rel for root in resource_roots() if (root / rel).exists()), None)
    if path is None:
        return empty
    try:
        import UnityPy
    except Exception:  # noqa: BLE001
        return empty
    try:
        env = UnityPy.load(str(path))
    except Exception:  # noqa: BLE001
        return empty
    facial = None
    for obj in env.objects:
        if obj.type.name != "MonoBehaviour":
            continue
        try:
            tt = obj.read_typetree()
        except Exception:  # noqa: BLE001
            continue
        if (tt.get("m_Name") or "").upper().startswith("FAC_"):
            facial = tt
            break
    if not facial:
        return empty
    curve = []
    for key in (facial.get("BlinkCurve") or {}).get("m_Curve") or []:
        curve.append([round(float(key.get("time") or 0.0), 4), round(float(key.get("value") or 0.0), 4)])
    blink = {
        "duration": round(float(facial.get("BlinkDuration") or 0.3), 3),
        "interval": round(float(facial.get("BlinkInterval") or 3.0), 3),
        "threshold": round(float(facial.get("BlinkThreshold") or 0.5), 3),
        "curve": curve or [[0.0, 1.0], [0.5, 0.0], [1.0, 1.0]],
    }
    out = []
    for entry in facial.get("facialData") or []:
        eid = entry.get("expression")
        if eid is None:
            continue
        blends = []
        for b in entry.get("blendData") or []:
            parts = b.get("parts")
            shape = (b.get("shapeId") or "").strip().upper()
            value = b.get("blendValue")
            if parts is None or shape not in SHAPE_IDS or value is None:
                continue
            blends.append([int(parts), SHAPE_IDS.index(shape), round(float(value), 1)])
        item = {
            "id": int(eid),
            "blink": int(bool(entry.get("blink"))),
            "blends": blends,
        }
        # optional face parameters only when non-zero
        for key, raw in (
            ("cheek", entry.get("cheekPower")),
            ("forehead", entry.get("foreheadShade")),
            ("eyeHighlight", entry.get("eyeHighlight")),
            ("eyeScale", entry.get("eyeScale")),
        ):
            if raw:
                item[key] = round(float(raw), 3)
        out.append(item)
    out.sort(key=lambda e: e["id"])
    return out, blink


def split_asset_folder(asset_path: str) -> tuple[str, str]:
    """`Actors/Avatars/LIN/Ava_Lin_R001/<part>/<asset>` -> ('lin', 'ava_lin_r001')."""
    parts = (asset_path or "").replace("\\", "/").split("/")
    idx = next((i for i, seg in enumerate(parts) if seg.lower() == "avatars"), None)
    if idx is None:
        return "", ""
    rest = parts[idx + 1 :]
    folder = rest[0].lower() if rest else ""
    group = rest[1].lower() if len(rest) >= 4 else ""
    return folder, group


def part_dir(asset_path: str) -> str:
    """Sub-folder under `models/parts`: `All/...` -> 'all', `ALP/...` -> 'alp'."""
    folder, _ = split_asset_folder(asset_path)
    return folder or "other"


def part_order_key(item: dict, short: str = "") -> tuple:
    folder, group = split_asset_folder(item.get("asset", ""))
    pid = item.get("id")
    tail = pid if pid is not None else float("inf")
    if folder in ("all", "base"):
        scope = 0 if folder == "all" else 1
        m = re.search(r"(\d+)$", group)
        version = int(m.group(1)) if m else 10**6
        return (1, scope, version, tail, group)
    subtype = "other"
    version = 0
    if not group:
        subtype = "base"
    else:
        m = _GROUP_RE.match(group)
        if m:
            subtype = m.group(1) or "other"
            version = int(m.group(2))
    # parts belonging to the character itself before borrowed ones
    own = 0 if short and (group.startswith(f"ava_{short}_") or group.startswith(f"hum_{short}_")) else 1
    return (0, RARITY_ORDER.get(subtype, 5), own, version, tail, group)


def generic_character(
    folder: str,
    short: str,
    label: str,
    avatar_rows: dict[int, dict],
    label_for,
    bundle_file,
    bundle_available,
    read_scale,
    read_expressions,
) -> dict | None:
    """Synthetic character for a shared model folder outside `CharacterRole`.

    `m01` is the generic mob/student model: `human.bdl` holds its face and hair
    and `ava_m01_suit_r001.bdl` the default uniform.  The bundles sit directly
    in the avatar folder, so the asset paths are `<folder>/<bundle>/<asset>`.
    """
    root = f"Actors/Avatars/{folder}"
    specs = [
        ("Head", "素顔", f"{root}/human/Hum_{short}_Face_00"),
        ("Hair", "デフォルトヘア", f"{root}/human/Hum_{short}_Hair_00"),
        ("Body", "", f"{root}/ava_{folder}_suit_r001/Ava_{short}_Suit_R001"),
    ]
    row_ids: dict[str, int] = {}
    for aid, row in avatar_rows.items():
        path = row.get("AvatarPath") or ""
        if path:
            row_ids.setdefault(asset_key(path), aid)

    slots: dict[str, dict[str, dict]] = {}
    defaults: dict[str, str] = {}
    for slot, fixed_name, asset in specs:
        if not bundle_available(asset):
            continue
        key = asset_key(asset)
        given = fixed_name or ""
        slots[slot] = {
            key: {
                "id": row_ids.get(key),
                "key": key,
                "label": label_for({"Name": 0}, slot, asset),
                "name": given,
                "bundle": bundle_file(asset),
                "asset": asset,
                "dir": part_dir(asset),
            }
        }
        defaults[slot] = key
    if not slots:
        return None
    expressions, blink = read_expressions(folder)
    return {
        "id": 0,
        "short": short,
        "name": label,
        "label": label,
        "team": MOB_TEAM_ID,
        "scale": read_scale(folder),
        "expressions": expressions,
        "blink": blink,
        "defaults": defaults,
        "slots": slots,
        "_order": (MOB_TEAM["order"], 0, 0),
    }


def read_scale_settings(short: str) -> dict | None:
    """`SCL_<CHAR>000` body-type settings from the character's `human.bdl`.

    `ScaleSettings` is the game's per-character body preset: `scaleRatio` is a
    uniform root scale (height), `listScaleData` rescales bones (neck / head
    proportions) and `breastUp/Down/Larger/Small` are blend shape weights.
    """
    rel = f"actors/avatars/{short.lower()}/human.bdl"
    path = next((root / rel for root in resource_roots() if (root / rel).exists()), None)
    if path is None:
        return None
    try:
        import UnityPy
    except Exception:  # noqa: BLE001
        return None
    try:
        env = UnityPy.load(str(path))
    except Exception:  # noqa: BLE001
        return None
    for obj in env.objects:
        if obj.type.name != "MonoBehaviour":
            continue
        try:
            tt = obj.read_typetree()
        except Exception:  # noqa: BLE001
            continue
        if "listScaleData" not in tt:
            continue
        bones = []
        for entry in tt.get("listScaleData") or []:
            name = (entry.get("m_BoneName") or "").strip()
            scale = entry.get("m_Scale") or {}
            if not name:
                continue
            bones.append({
                "name": name,
                "scale": [
                    round(float(scale.get("x", 1.0)), 6),
                    round(float(scale.get("y", 1.0)), 6),
                    round(float(scale.get("z", 1.0)), 6),
                ],
            })
        return {
            "name": tt.get("m_Name") or "",
            "ratio": round(float(tt.get("scaleRatio") or 1.0), 6),
            "isLoli": bool(tt.get("isLoli")),
            "bones": bones,
            "breast": {
                "up": int(tt.get("breastUp") or 0),
                "down": int(tt.get("breastDown") or 0),
                "larger": int(tt.get("breastLarger") or 0),
                "smaller": int(tt.get("breastSmall") or 0),
            },
        }
    return None


def scan_orphan_parts(
    playable_folders: set[str],
    avatar_rows: dict[int, dict],
    overrides: dict[int, dict[int, str]],
    args: argparse.Namespace,
) -> dict[str, dict]:
    """Bundle-only avatar parts that no AvatarData row references.

    These are story / cut assets: infer the character from the folder (or the
    `Ava_<char>_` prefix) and the slot from the asset name family.
    """
    if getattr(args, "no_orphans", False):
        return {}
    referenced: set[str] = set()
    for aid, avatar in avatar_rows.items():
        paths = [avatar.get("AvatarPath") or ""]
        paths.extend((overrides.get(aid) or {}).values())
        for path in paths:
            parent, _, _ = (path or "").replace("\\", "/").rpartition("/")
            if parent:
                referenced.add((parent + ".bdl").lower())

    playable_lower = {f.lower(): f for f in playable_folders}
    found: dict[str, dict] = {}
    for root in resource_roots():
        avatars = root / "actors" / "avatars"
        if not avatars.exists():
            continue
        for bdl in avatars.rglob("*.bdl"):
            rel = bdl.relative_to(root).as_posix().lower()
            if rel in referenced:
                continue
            stem = bdl.stem.lower()
            if stem in SKIP_BUNDLE_STEMS or stem.startswith(("hum_", "pp_", "bg_", "eff_")):
                continue
            if "_test" in stem:
                continue
            # `<Group>.bdl` next to a `<Group>/` folder is a stub for the real
            # per-part bundle; nothing to export there.
            if (bdl.parent / bdl.stem).is_dir():
                continue
            name = _avatar_setting_name(bdl)
            if not name:
                continue
            lname = name.lower()
            if not lname.startswith(("ava_", "hum_")):
                continue
            parts = lname.split("_")
            slot = SLOT_BY_FAMILY.get(parts[2] if len(parts) > 2 else "")
            if not slot:
                continue
            segs = rel.split("/")
            folder = segs[2] if len(segs) > 3 else ""
            character = folder if folder in playable_lower else None
            if character is None:
                m = re.match(r"(?:ava|hum)_([a-z0-9]+)_", lname)
                character = m.group(1) if m and m.group(1) in playable_lower else None
            if character is None:
                continue
            if lname in found:
                continue
            asset_path = "Actors/Avatars/" + "/".join(segs[2:-1] + [bdl.stem]) + "/" + name
            label = lname[len("ava_"):] if lname.startswith("ava_") else lname
            label = re.sub(r"^(?:[a-z0-9]+_)?(suit|hat|vis|mask|face|tail|bac)_", "", label)
            found[lname] = {
                "asset": asset_path,
                "slot": slot,
                "character": None if folder == "all" else character,
                "label": label.replace("_", " "),
            }
    return found


# Map `AvatarData.WeaponAnimController` weapon type -> baked Humanoid Idle clip in `wea_change.bdl`
WEAPON_IDLE_CLIP_OVERRIDES = {
    "knightsword": "Ani_Nor_KnightSword_idle001",
    "twoguns": "Ani_Nor_TwoGun_Idle001",
}


def weapon_pose_clip(controller_path: str) -> str:
    if not controller_path:
        return ""
    stem = controller_path.replace("\\", "/").rsplit("/", 1)[-1]
    m = re.match(r"^Wea_([A-Za-z0-9]+?)_\d+_Controller$", stem, re.I)
    if not m:
        return ""
    wtype = m.group(1)
    override = WEAPON_IDLE_CLIP_OVERRIDES.get(wtype.lower())
    return override if override else f"Ani_Nor_{wtype}_Idle001"


def parse_cs_set(text: str) -> list[int]:
    if not text:
        return []
    return [int(x) for x in re.findall(r"-?\d+", text)]


def parse_cs_dict(text: str) -> dict[int, str]:
    """Parse `{{101,"path"},{102,"path"}}` into {101: 'path'}."""
    out: dict[int, str] = {}
    for m in re.finditer(r"\{\s*(-?\d+)\s*,\s*\"([^\"]*)\"\s*\}", text or ""):
        out[int(m.group(1))] = m.group(2)
    return out


def asset_key(path: str) -> str:
    return path.replace("\\", "/").rstrip("/").rsplit("/", 1)[-1].lower()


def slot_list(text: str) -> list[str]:
    if not text:
        return []
    return re.findall(r'"([^"]+)"', text)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets-dir", default=None)
    parser.add_argument("--parts-dir", default=str(MODELS / "parts"))
    parser.add_argument(
        "--no-orphans",
        action="store_true",
        help="skip bundle-only parts that have no AvatarData row (faster)",
    )
    args = parser.parse_args()
    if args.assets_dir:
        os.environ["LAPIS_ASSETS_DIR"] = args.assets_dir

    md = data_dir()
    db = sqlite3.connect(md / "master_data.sqlite3")
    db.row_factory = sqlite3.Row
    lang_db = sqlite3.connect(md / "JP" / "master_data_lang.sqlite3")
    lang_db.row_factory = sqlite3.Row
    lang = {row["ID"]: row["Value"] for row in lang_db.execute("SELECT ID, Value FROM Language")}

    actors = {row["ID"]: dict(row) for row in db.execute("SELECT * FROM ActorData")}
    avatar_rows = {row["ID"]: dict(row) for row in db.execute("SELECT * FROM AvatarData")}
    lists = {row["ID"]: row["Avatar"] for row in db.execute("SELECT ID, Avatar FROM CharAvatarListData")}
    teams = {
        row["ID"]: {
            "id": row["ID"],
            "name": (lang.get(row["Name"], "") or "").strip(),
            "order": int(row["TeamOrder"]),
        }
        for row in db.execute("SELECT ID, Name, TeamOrder FROM CharacterTeam")
    }
    teams[MOB_TEAM_ID] = dict(MOB_TEAM)
    assets: dict[int, dict[int, str]] = {}
    for row in db.execute("SELECT AvatarID, AvatarPath FROM AvatarAsset"):
        assets.setdefault(row["AvatarID"], {}).update(parse_cs_dict(row["AvatarPath"]))

    parts_dir = Path(args.parts_dir)

    # hand-editable display names (`key,name,dir,bundle`), see README; missing
    # keys are filled from AvatarData / Language below
    names_path = MODELS / "parts.names.csv"
    part_names: dict[str, str] = {}
    existing_name_keys: set[str] = set()
    existing_name_fields: list[str] = []
    if names_path.exists():
        try:
            with names_path.open("r", encoding="utf-8-sig", newline="") as handle:
                reader = csv.DictReader(handle)
                existing_name_fields = list(reader.fieldnames or [])
                for row in reader:
                    key = (row.get("key") or "").strip()
                    if not key:
                        continue
                    part_names[key] = row.get("name") or ""
                    existing_name_keys.add(key)
        except Exception as exc:  # noqa: BLE001
            print(f"warning: ignoring {names_path}: {exc}")

    # reusable label lookup: shared/borrowed assets often have their label on
    # a different character's AvatarData row
    path_labels: dict[str, str] = {}
    for row in avatar_rows.values():
        value = (lang.get(row["Name"], "") or "").strip()
        if value:
            path_labels.setdefault(row["AvatarPath"].lower(), value)

    def avatar_name(avatar: dict) -> str:
        """Localized `AvatarData` name (empty when the row has none)."""
        return (lang.get(avatar["Name"], "") or "").strip()

    def label_for(avatar: dict, slot: str, path: str) -> str:
        if slot == "Head":
            return "素顔"
        if slot == "Hair":
            return "デフォルトヘア"
        value = avatar_name(avatar)
        if value:
            return value
        value = path_labels.get(path.lower())
        if value:
            return value
        name = asset_key(path)
        for prefix in ("ava_", "hum_"):
            if name.startswith(prefix):
                name = name[len(prefix):]
                break
        name = re.sub(r"^(?:[a-z0-9]+_)?(suit|hat|vis|mask|face|tail|bac)_", "", name, flags=re.I)
        pretty = name.replace("_", " ")
        return pretty.upper() if slot in ("Head", "Hair") else pretty

    def bundle_file(path: str) -> str:
        parent, _, _ = (path or "").replace("\\", "/").rpartition("/")
        return f"{parent.rsplit('/', 1)[-1].lower()}.bdl"

    characters = []

    # Playable-character asset folders (plus shared folders and weapons) — AvatarData
    # also has monster / NPC records; those must not leak into the character lists.
    playable_folders = {"ALL", "BASE", "WEA"}
    for row in db.execute("SELECT ActorID FROM CharacterRole"):
        if row[0] in actors:
            m = re.search(r"/avatars/([^/]+)/human", actors[row[0]]["ScaleSettingsAsset"], re.I)
            if m:
                playable_folders.add(m.group(1).upper())

    def folder_allowed(path: str) -> bool:
        m = re.search(r"/avatars/([^/]+)/", path, re.I)
        return bool(m) and m.group(1).upper() in playable_folders

    def path_folder(path: str) -> str:
        m = re.search(r"/avatars/([^/]+)/", path or "", re.I)
        return m.group(1).lower() if m else ""

    def bundle_rel(path: str) -> str:
        parent, _, _ = (path or "").replace("\\", "/").rpartition("/")
        return (parent + ".bdl").lower()

    # -- pass 1: which AvatarData rows belong to which character -------------
    role_rows = []  # (role, actor, short, candidates, defaults)
    for role in db.execute("SELECT * FROM CharacterRole ORDER BY ID"):
        actor = actors.get(role["ActorID"])
        if not actor:
            continue
        m = re.search(r"/avatars/([^/]+)/human", actor["ScaleSettingsAsset"], re.I)
        if not m:
            continue
        short = m.group(1).upper()
        defaults = parse_cs_set(actor["DefaultAvatars"])
        owned = parse_cs_set(lists.get(role["CharAvatarListID"], ""))
        weapons = parse_cs_set(role["WeaponAvatarList"])
        personal_weapon = role["PersonalWeapon"]
        if personal_weapon and personal_weapon in weapons:
            weapons = [personal_weapon] + [w for w in weapons if w != personal_weapon]
        own_folder = short.lower()
        role_lo = role["ID"] * 10000
        role_hi = (role["ID"] + 1) * 10000
        candidates = []
        for aid, avatar in avatar_rows.items():
            path = assets.get(aid, {}).get(role["ID"]) or avatar["AvatarPath"]
            if not path:
                continue
            key = asset_key(path)
            folder = path_folder(path)
            # Rows inside the role's ID range that point at *another*
            # character's folder are aliases (e.g. `1050302 -> Ava_Alp_R001`,
            # the shared school uniform); using them would duplicate the
            # character's own `Ava_<Char>_Suit_R001`.
            foreign = bool(folder) and folder not in (own_folder, "all", "base")
            if (
                (role_lo <= aid < role_hi and not foreign)
                or folder == own_folder
                or key.startswith(f"ava_{own_folder}_")
                or key.startswith(f"hum_{own_folder}_")
                or role["ID"] in assets.get(aid, {})
            ):
                candidates.append(aid)
        candidates.sort()
        role_rows.append((role, actor, short, candidates, defaults, owned, weapons))

    attributed = {aid for _r, _a, _s, cands, _d, owned, weapons in role_rows for aid in (*cands, *owned, *weapons)}
    attributed |= {aid for _r, _a, _s, _c, defaults, _o, _w in role_rows for aid in defaults}

    # -- shared avatar rows (e.g. story costumes in `ALL`) --------------------
    # Rows with no role mapping / list entry are treated as shared: every
    # character may wear them.  Character-specific variants (`ava_all_*` twins
    # of an `ava_<char>_*` asset) and the `_l` / `_r` / numbered alternate
    # meshes are skipped — the game only ever lists the base asset.
    char_suffixes: set[str] = set()
    for aid in attributed:
        avatar = avatar_rows.get(aid)
        if not avatar:
            continue
        paths = [avatar.get("AvatarPath") or ""]
        paths.extend((assets.get(aid) or {}).values())
        for path in paths:
            m = re.match(r"ava_([a-z0-9]+)_(.+)$", asset_key(path))
            if m and m.group(1) != "all":
                char_suffixes.add(m.group(2))

    shared_groups: dict[str, list[int]] = {}
    all_asset_keys = {asset_key(a["AvatarPath"]) for a in avatar_rows.values() if a.get("AvatarPath")}
    for aid, avatar in avatar_rows.items():
        if aid in attributed:
            continue
        path = avatar["AvatarPath"]
        if not path or path_folder(path) != "all" or aid in assets:
            continue
        if not slot_list(avatar["Slot"]) or "Temp" in slot_list(avatar["Slot"]):
            continue
        m = re.match(r"ava_all_(.+)$", asset_key(path))
        if not m:
            continue
        suffix = m.group(1)
        if suffix in char_suffixes:
            continue  # duplicate of a per-character variant
        base = re.sub(r"(?:_[lr]|_\d+)$", "", suffix)
        if base != suffix and f"ava_all_{base}" in all_asset_keys:
            continue  # `_l` / `_r` / numbered alternate of an existing asset
        shared_groups.setdefault(suffix, []).append(aid)
    shared_ids = sorted(aid for aids in shared_groups.values() for aid in aids)

    # -- asset-only bundles with no AvatarData row at all --------------------
    # Some story / cut parts only exist as a bundle (often `<Group>/<Part>.bdl`
    # or `<Group>.bdl`).  Recover their slot from the asset name family.
    orphan_parts = scan_orphan_parts(playable_folders, avatar_rows, assets, args)
    if orphan_parts:
        print(f"orphan parts: {len(orphan_parts)}")

    def resolve_asset(key: str, path: str) -> str:
        if bundle_available(path):
            return path
        orphan = orphan_parts.get(key)
        if orphan and bundle_available(orphan["asset"]):
            return orphan["asset"]
        return path

    def is_generic(key: str) -> bool:
        return key.startswith(("ava_all_", "hum_all_", "ava_base_", "hum_base_"))

    def item_priority(aid: int | None, key: str, owned: set[int], defaults: set[int]) -> tuple:
        """Higher wins when several assets of one bundle collapse into a slot."""
        score = 0
        if aid is not None and aid in defaults:
            score += 4
        if aid is not None and aid in owned:
            score += 2
        if not is_generic(key):
            score += 1
        return (score, -(aid if aid is not None else 0))

    for role, actor, short, candidates, defaults, owned, weapons in role_rows:
        name = lang.get(role["Name"], "") or role["Enname"]
        ids: list[int] = []
        seen: set[int] = set()
        for aid in candidates + shared_ids + list(defaults) + list(owned) + list(weapons):
            if aid in seen or aid not in avatar_rows:
                continue
            seen.add(aid)
            ids.append(aid)

        slots: dict[str, dict[str, dict]] = {}
        default_keys: dict[str, str] = {}
        # one AssetBundle holds every fit/variant of the same item, so within a
        # slot we keep a single entry per bundle
        slot_bundles: dict[str, dict[str, str]] = {}

        for aid in ids:
            avatar = avatar_rows[aid]
            path = avatar["AvatarPath"]
            if aid in assets and role["ID"] in assets[aid]:
                path = assets[aid][role["ID"]]
            if not path:
                continue
            if not folder_allowed(path):
                continue
            key = asset_key(path)
            path = resolve_asset(key, path)
            if not bundle_available(path):
                # the asset bundle is missing from every configured root
                # (e.g. `Ava_Kae_Hat_000`); don't list the part at all
                continue
            bundle = bundle_rel(path)
            display = label_for(avatar, slot_list(avatar["Slot"])[0] if avatar["Slot"] else "", path)
            given_name = avatar_name(avatar)
            if not given_name:
                # head / hair defaults have no localized name in AvatarData
                first_slot = (slot_list(avatar["Slot"]) or [""])[0]
                if first_slot in ("Head", "Hair"):
                    given_name = "素顔" if first_slot == "Head" else "デフォルトヘア"
            for slot in slot_list(avatar["Slot"]):
                if slot in ("Temp",):
                    continue
                bucket = slots.setdefault(slot, {})
                # Outfits pack every fit variant of one item into a single
                # bundle, so only one entry is kept.  Weapons, however, pack
                # distinct weapon skins (e.g. Wea_Sword_001 & 002) into one
                # bundle, so keep each weapon key separately.
                if slot != "Weapon":
                    bundle_map = slot_bundles.setdefault(slot, {})
                    current_key = bundle_map.get(bundle)
                    if current_key is not None and current_key != key:
                        current = bucket.get(current_key)
                        current_id = current["id"] if current else None
                        if item_priority(current_id, current_key, owned, defaults) >= item_priority(aid, key, owned, defaults):
                            continue
                        bucket.pop(current_key, None)
                    bundle_map[bundle] = key
                existing = bucket.get(key)
                if existing is None or existing["id"] is None or aid < existing["id"]:
                    item_data = {
                        "id": aid,
                        "key": key,
                        "label": display,
                        "name": given_name,
                        "bundle": bundle_file(path),
                        "asset": path,
                        "dir": part_dir(path),
                    }
                    if slot == "Weapon":
                        pose = weapon_pose_clip(avatar.get("WeaponAnimController") or "")
                        if pose:
                            item_data["pose"] = pose
                    bucket[key] = item_data
                if aid in defaults and slot != "Weapon":
                    default_keys[slot] = key

        # recovered bundles without any AvatarData row
        own_lower = short.lower()
        for key, orphan in orphan_parts.items():
            if orphan["character"] not in (None, own_lower):
                continue
            slot = orphan["slot"]
            bundle = bundle_rel(orphan["asset"])
            if slot_bundles.setdefault(slot, {}).get(bundle) not in (None, key):
                continue
            bucket = slots.setdefault(slot, {})
            if key in bucket:
                continue
            slot_bundles[slot][bundle] = key
            bucket[key] = {
                "id": None,
                "key": key,
                "label": orphan["label"],
                "name": "",
                "bundle": bundle_file(orphan["asset"]),
                "asset": orphan["asset"],
                "dir": part_dir(orphan["asset"]),
            }

        if not slots:
            continue
        team = teams.get(role["Team"])
        expressions, blink = read_facial_expressions(short)
        characters.append({
            "id": role["ID"],
            "short": short,
            "name": name,
            "label": name,
            "team": team["id"] if team else None,
            "scale": read_scale_settings(short),
            "expressions": expressions,
            "blink": blink,
            "defaults": default_keys,
            "slots": slots,
            "_order": (team["order"] if team else 999, role["StandOrder"], role["ID"]),
        })

    # -- generic actor `m01` (shared mob model) --------------------------------
    # `avatars/m01` is a reusable NPC/student model: its own `human.bdl` holds
    # the generic face/hair and `ava_m01_suit_r001.bdl` the default uniform.
    # It has no `CharacterRole` row, so add it as a synthetic character at the
    # end of the list (grouped under "其他").
    generic = generic_character(
        folder="m01",
        short="M01",
        label="モブ（共通）",
        avatar_rows=avatar_rows,
        label_for=label_for,
        bundle_file=bundle_file,
        bundle_available=bundle_available,
        read_scale=read_scale_settings,
        read_expressions=read_facial_expressions,
    )
    if generic:
        characters.append(generic)

    # units follow `CharacterTeam.TeamOrder`, characters follow
    # `CharacterRole.StandOrder` (same order as docs/logic/Characters.md)
    characters.sort(key=lambda c: c["_order"])
    for chara in characters:
        chara.pop("_order", None)

    # -- slot ordering: character parts first (base face/hair, R, SR, SSR, UR,
    #    event, others), then shared parts (all/ before base/), each group by
    #    version and finally by AvatarData id.
    for chara in characters:
        short_key = chara["short"].lower()
        for slot, buckets in list(chara["slots"].items()):
            chara["slots"][slot] = sorted(
                buckets.values(),
                key=lambda item, sk=short_key: part_order_key(item, sk),
            )

    # `parts` mirrors what the characters actually reference (a bundle-deduped
    # entry may be dropped from every slot); `specific` marks character-exclusive
    # parts (false = generic, usable by several characters).
    parts: dict[str, dict] = {}
    usage: dict[str, set[str]] = {}
    item_by_key: dict[str, dict] = {}
    for chara in characters:
        for slot, items in chara["slots"].items():
            for item in items:
                key = item["key"]
                usage.setdefault(key, set()).add(chara["short"])
                item_by_key.setdefault(key, item)
                info = parts.setdefault(key, {
                    "asset": item["asset"],
                    "dir": item.get("dir") or part_dir(item["asset"]),
                    "bundle": item["bundle"],
                    "name": item["name"],
                    "slots": [],
                    "label": item["label"],
                })
                if item.get("pose") and not info.get("pose"):
                    info["pose"] = item["pose"]
                if slot not in info["slots"]:
                    info["slots"].append(slot)
    for key, info in parts.items():
        # `specific` = character-exclusive part; otherwise it is generic
        # (`ava_all_*` / `hum_all_*`, used by several characters, or from the
        # shared mob folder `m01`)
        folder, _group = split_asset_folder(info["asset"])
        info["specific"] = not (
            len(usage[key]) > 1 or is_generic(key) or folder == "m01"
        )

    # -- the generic mob model wears the shared `all/` items: the NPC actors
    #    using `m01` are configured with generic rows such as
    #    `10001502 -> Ava_All_Suit_015`, so give it the whole `ava_all_*` set
    #    (one asset per bundle, preferring the base asset over `_l` / `_r`).
    m01 = next((c for c in characters if c["short"] == "M01"), None)
    if m01:
        buckets = {slot: {item["key"]: item for item in items} for slot, items in m01["slots"].items()}
        per_slot: dict[str, dict[str, list[tuple[int, dict, str, str]]]] = {}
        for aid, row in avatar_rows.items():
            path = row.get("AvatarPath") or ""
            if not path:
                continue
            key = asset_key(path)
            if not key.startswith("ava_all_") or not bundle_available(path):
                continue
            slots = [s for s in slot_list(row.get("Slot") or "") if s != "Temp"]
            if not slots:
                continue
            for slot in slots:
                per_slot.setdefault(slot, {}).setdefault(bundle_rel(path), []).append((aid, row, key, path))
        for slot, by_bundle in per_slot.items():
            bucket = buckets.setdefault(slot, {})
            taken = {bundle_rel(item["asset"]) for item in bucket.values()}
            for bundle, rows in by_bundle.items():
                if bundle in taken:
                    continue
                # base asset first, then the smallest AvatarData id
                rows.sort(key=lambda r: (r[2].endswith(("_l", "_r")), r[0]))
                aid, row, key, path = rows[0]
                if key.endswith(("_l", "_r")):
                    continue
                item = {
                    "id": aid,
                    "key": key,
                    "label": label_for(row, slot, path),
                    "name": avatar_name(row),
                    "bundle": bundle_file(path),
                    "asset": path,
                    "dir": part_dir(path),
                }
                bucket[key] = item
                taken.add(bundle)
                info = parts.setdefault(key, {
                    "asset": path,
                    "dir": item["dir"],
                    "bundle": item["bundle"],
                    "name": item["name"],
                    "slots": [],
                    "label": item["label"],
                    "specific": False,
                })
                for s in slot_list(row.get("Slot") or ""):
                    if s != "Temp" and s not in info["slots"]:
                        info["slots"].append(s)
        m01["slots"] = {
            slot: sorted(bucket.values(), key=lambda item: part_order_key(item, "m01"))
            for slot, bucket in buckets.items()
        }

    # mark availability
    available = 0
    for key, info in parts.items():
        info["available"] = (parts_dir / info["dir"] / key / "model.glb").exists()
        if info["available"]:
            available += 1

    # manual name overrides; only rewrite the CSV when its key set or columns
    # differ so hand edits / formatting are preserved between builds
    for key, info in parts.items():
        if key in part_names:
            info["name"] = part_names[key]
    if set(parts) != existing_name_keys or "dir" not in existing_name_fields:
        MODELS.mkdir(exist_ok=True)
        with names_path.open("w", encoding="utf-8-sig", newline="") as handle:
            writer = csv.writer(handle, lineterminator="\n")
            writer.writerow(["key", "name", "dir", "bundle"])
            for key, info in sorted(parts.items(), key=lambda kv: (kv[1].get("dir", ""), kv[0])):
                writer.writerow([
                    key,
                    info.get("name", ""),
                    info.get("dir", ""),
                    info.get("bundle", ""),
                ])

    # units actually present, in game order, for the sidebar grouping headers
    used_teams = {c["team"] for c in characters}
    team_list = [teams[tid] for tid in sorted(used_teams, key=lambda tid: teams[tid]["order"])]

    expression_names, transitions = read_expression_names()
    for chara in characters:
        for entry in chara["expressions"]:
            entry["transition"] = transitions.get(entry["id"], 0.2)

    # -- write the catalog: a small index (`manifest.json`) plus one file per
    #    character (`characters/<short>.json`) carrying its slots, facial data
    #    and the part-table entries it references
    MODELS.mkdir(exist_ok=True)
    characters_dir = MODELS / "characters"
    characters_dir.mkdir(exist_ok=True)
    for old in characters_dir.glob("*.json"):
        old.unlink()

    index = []
    for chara in characters:
        # slots are plain key lists; all display metadata lives in `parts`
        slots_out = {
            slot: [item["key"] for item in items]
            for slot, items in chara["slots"].items()
        }
        keys = sorted({key for keys_in_slot in slots_out.values() for key in keys_in_slot})
        char_parts = {}
        for key in keys:
            part = parts.get(key)
            if not part:
                continue
            # `specific` only appears for character-exclusive parts; `available`
            # only appears when a part is missing on disk
            entry = {
                "dir": part["dir"],
                "bundle": part["bundle"],
                "name": part["name"],
            }
            if part.get("specific"):
                entry["specific"] = True
            if part.get("pose"):
                entry["pose"] = part["pose"]
            if part.get("available") is False:
                entry["available"] = False
            char_parts[key] = entry
        # id / short / name / label / team already live in the index
        payload = {
            "scale": chara.get("scale"),
            "blink": chara.get("blink"),
            "defaults": chara.get("defaults") or {},
            "expressions": chara.get("expressions") or [],
            "slots": slots_out,
            "parts": char_parts,
        }
        rel = f"characters/{chara['short'].lower()}.json"
        (MODELS / rel).write_text(json.dumps(payload, ensure_ascii=False, indent=1), encoding="utf-8")
        index.append({
            "short": chara["short"],
            "label": chara["label"],
            "team": chara["team"],
            "file": rel,
        })

    # export-only index: part key -> Unity asset path (never loaded by the viewer)
    assets = {key: info["asset"] for key, info in sorted(parts.items())}
    (MODELS / "parts.index.json").write_text(
        json.dumps(
            {"generated": datetime.date.today().isoformat(), "assets": assets},
            ensure_ascii=False,
            indent=1,
        ),
        encoding="utf-8",
    )

    manifest = {
        "slotOrder": ["Head", "Hair", "Body", "Weapon", "Ornament", "FaceUp", "FaceDown", "Waist", "Back"],
        "teams": [{"id": t["id"], "name": t["name"]} for t in team_list],
        "expressions": [{"id": eid, "name": name} for eid, name in sorted(expression_names.items())],
        "characters": index,
    }
    (MODELS / "manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=1), encoding="utf-8")
    print(
        f"wrote {MODELS / 'manifest.json'} ({len(index)} characters) and "
        f"{len(index)} character files; {len(parts)} parts ({available} exported)"
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
