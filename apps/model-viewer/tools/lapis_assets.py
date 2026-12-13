"""Helpers for reading Lapis Re:LiGHTs Unity AssetBundles with UnityPy.

The game ships Unity 2019.4 AssetBundles built for Android.  All avatar parts
(face / hair / body / equipment) are stored as ScriptableObject (`AvatarSetting`)
plus a prefab that contains:

    <PartRoot>
      Reference/                 <- a private copy of the skeleton bind pose
        Bip001/...
      <Part>_GRP/
        <Part>_GEO (SkinnedMeshRenderer + Mesh + Material)

`AvatarSetting.m_Type` is 0 for "attach" parts (a hat parented to a bone such as
`Head_Point`) and 1 for "skinning" parts (body / face / hair / skinned outfit).
"""

from __future__ import annotations

import os
from dataclasses import dataclass, field
from pathlib import Path
from typing import Iterable

import UnityPy

DEFAULT_ASSETS_DIR = "assets/asset-202210111325-2-9d49b56a1f"


def assets_root() -> Path:
    root = Path(os.environ.get("LAPIS_ASSETS_DIR", DEFAULT_ASSETS_DIR))
    if not root.is_absolute():
        # relative to the repository root (three levels above this file)
        root = Path(__file__).resolve().parents[3] / root
    return root


def bundle_root() -> Path:
    return assets_root() / "AssetBundles" / "assets" / "products" / "resources"


def extra_bundle_roots() -> list[Path]:
    """Additional asset roots, e.g. resources removed from the final manifest.

    `LAPIS_ASSETS_EXTRA_DIRS` may hold a `os.pathsep` separated list; otherwise
    `assets/asset-latest/...` next to the main asset directory is used.
    """
    roots: list[Path] = []
    env = os.environ.get("LAPIS_ASSETS_EXTRA_DIRS", "")
    if env:
        for item in env.split(os.pathsep):
            if item.strip():
                p = Path(item)
                if not p.is_absolute():
                    p = Path(__file__).resolve().parents[3] / p
                roots.append(p)
        return roots
    candidate = assets_root().parent / "asset-latest" / "AssetBundles" / "assets" / "products" / "resources"
    if candidate.exists():
        roots.append(candidate)
    return roots


@dataclass
class Bundle:
    path: Path
    rel: str
    env: object
    serialized: object
    objects: dict[int, object]
    container: dict[str, int]
    externals: list[str] = field(default_factory=list)

    def obj(self, path_id: int):
        return self.objects.get(path_id)

    def read(self, path_id: int):
        o = self.objects.get(path_id)
        return o.read() if o is not None else None

    def typetree(self, path_id: int):
        o = self.objects.get(path_id)
        return o.read_typetree() if o is not None else None

    def gameobject_name(self, path_id: int) -> str | None:
        o = self.objects.get(path_id)
        if o is None:
            return None
        try:
            return o.read().m_Name
        except Exception:  # noqa: BLE001 - GameObject has no m_Name on other types
            return None


class AssetLibrary:
    """Caches opened bundles and resolves cross-bundle references."""

    def __init__(self, root: Path | None = None, cache_dir: Path | None = None, extra_roots: list[Path] | None = None):
        self.root = root or bundle_root()
        self.extras = extra_roots if extra_roots is not None else extra_bundle_roots()
        self._bundles: dict[Path, Bundle] = {}
        self._cab_index: dict[str, Path] | None = None
        self.cache_dir = cache_dir or (Path(__file__).resolve().parents[1] / ".cache")

    # -- bundle loading -------------------------------------------------
    def find(self, rel: str | Path) -> Path | None:
        p = Path(rel)
        if p.is_absolute():
            return p if p.exists() else None
        for base in (self.root, *self.extras):
            candidate = base / p
            if candidate.exists():
                return candidate
        return None

    def load(self, rel: str | Path) -> Bundle:
        path = self.find(rel)
        if path is None:
            searched = ", ".join(str(b / rel) for b in (self.root, *self.extras))
            raise FileNotFoundError(f"AssetBundle not found: {rel} (searched: {searched})")
        path = path.resolve()
        cached = self._bundles.get(path)
        if cached is not None:
            return cached
        env = UnityPy.load(str(path))
        if not env.files:
            raise RuntimeError(f"unreadable AssetBundle (encrypted or unsupported): {path}")
        bf = next(iter(env.files.values()))
        serialized = next(f for f in bf.files.values() if hasattr(f, "externals"))
        objects = {o.path_id: o for o in env.objects}
        container = {}
        for name, info in (bf.container or {}).items():
            container[name.lower()] = info.path_id if hasattr(info, "path_id") else info
        externals = [e.path.rsplit("/", 2)[-2] for e in serialized.externals]
        try:
            rel_name = str(path.relative_to(self.root)).replace("\\", "/")
        except ValueError:
            rel_name = str(path)
        bundle = Bundle(path, rel_name, env, serialized, objects, container, externals)
        self._bundles[path] = bundle
        return bundle

    def bundle_for_asset(self, asset_path: str) -> tuple[Bundle, str]:
        """`Actors/Avatars/TIA/Human/Hum_Tia_Face_00` -> (bundle, asset name)."""
        asset_path = asset_path.replace("\\", "/")
        parent, _, name = asset_path.rpartition("/")
        bundle = self.load(parent + ".bdl")
        return bundle, name

    # -- reference resolution ------------------------------------------
    def resolve(self, bundle: Bundle, pptr: dict | None):
        if not pptr:
            return None
        if pptr.get("m_FileID", 0) == 0:
            pid = pptr.get("m_PathID", 0)
            return bundle.obj(pid) if pid else None
        return self.resolve_ref(bundle, pptr)[1]

    def cab_index(self) -> dict[str, Path]:
        """CAB name -> bundle path, so external PPtrs can be followed.

        Scanning all bundles the first time takes a few seconds; the result is
        cached in `.cache/cab_index.json`.
        """
        if self._cab_index is not None:
            return self._cab_index
        import json

        cache_file = self.cache_dir / "cab_index.json"
        if cache_file.exists():
            data = json.loads(cache_file.read_text(encoding="utf-8"))
            index = {k: Path(v) for k, v in data.items()}
            # a stale cache (different asset version) is worse than a rescan
            if index and all(p.exists() for p in list(index.values())[:5]):
                self._cab_index = index
                return index

        index: dict[str, Path] = {}
        for base in (self.root, *self.extras):
            for path in base.rglob("*.bdl"):
                try:
                    env = UnityPy.load(str(path))
                    bf = next(iter(env.files.values()))
                    for name in bf.files.keys():
                        if name.endswith(".resS"):
                            continue
                        index.setdefault(name.lower(), path)
                except Exception:  # noqa: BLE001
                    continue
        self.cache_dir.mkdir(parents=True, exist_ok=True)
        cache_file.write_text(
            json.dumps({k: str(v) for k, v in index.items()}, indent=0),
            encoding="utf-8",
        )
        self._cab_index = index
        return index

    def resolve_ref(self, bundle: Bundle, pptr: dict | None):
        """Return (bundle, object or None) for a PPtr, following externals."""
        if not pptr or not pptr.get("m_PathID"):
            return bundle, None
        file_id = pptr.get("m_FileID", 0)
        if file_id == 0:
            return bundle, bundle.obj(pptr["m_PathID"])
        try:
            cab = bundle.externals[file_id - 1]
        except IndexError:
            return bundle, None
        path = self.cab_index().get(cab.lower())
        if path is None:
            return bundle, None
        target = self.load(path)
        return target, target.obj(pptr["m_PathID"])

    def shader_name(self, bundle: Bundle, pptr: dict | None) -> str | None:
        if not pptr:
            return None
        target, obj = self.resolve_ref(bundle, pptr)
        if obj is None or obj.type.name != "Shader":
            return None
        tt = obj.read_typetree()
        parsed = tt.get("m_ParsedForm") or {}
        return parsed.get("m_Name") or obj.read().m_Name or None

    # -- prefab helpers -------------------------------------------------
    def transform_of_gameobject(self, bundle: Bundle, go_pid: int) -> int | None:
        go = bundle.typetree(go_pid)
        if not go:
            return None
        for comp in go.get("m_Component", []):
            c = comp["component"]
            if c["m_FileID"] != 0:
                continue
            obj = bundle.obj(c["m_PathID"])
            if obj is not None and obj.type.name == "Transform":
                return c["m_PathID"]
        return None

    def components_of_transform(self, bundle: Bundle, tf_pid: int):
        tt = bundle.typetree(tf_pid)
        go_pid = tt["m_GameObject"]["m_PathID"]
        go = bundle.typetree(go_pid)
        out = []
        for comp in go.get("m_Component", []):
            c = comp["component"]
            if c["m_FileID"] != 0:
                continue
            obj = bundle.obj(c["m_PathID"])
            if obj is not None:
                out.append(obj)
        return out

    def walk_transform_tree(self, bundle: Bundle, root_tf_pid: int) -> list[dict]:
        """Depth-first list of {pid, name, path, parent, tt} for a prefab root."""
        result: list[dict] = []

        def walk(pid: int, path: str, parent: int | None):
            tt = bundle.typetree(pid)
            name = bundle.gameobject_name(tt["m_GameObject"]["m_PathID"]) or "?"
            item_path = f"{path}/{name}" if path else name
            result.append({"pid": pid, "name": name, "path": item_path, "parent": parent, "tt": tt})
            for child in tt.get("m_Children", []):
                walk(child["m_PathID"], item_path, pid)

        walk(root_tf_pid, "", None)
        return result


def local_trs(tt: dict) -> dict:
    pos = tt["m_LocalPosition"]
    rot = tt["m_LocalRotation"]
    scale = tt["m_LocalScale"]
    return {
        "translation": [pos["x"], pos["y"], pos["z"]],
        "rotation": [rot["x"], rot["y"], rot["z"], rot["w"]],
        "scale": [scale["x"], scale["y"], scale["z"]],
    }


def find_avatar_setting(bundle: Bundle, asset_name: str):
    """`AvatarSetting` for `asset_name`; falls back to the only one in the bundle.

    A few bundles name the setting generically (`AvatarSetting` instead of the
    asset name, e.g. `Ava_Chl_Suit_Eve001`), so a strict name match misses them.
    """
    lname = asset_name.lower()
    candidates = []
    for obj in bundle.objects.values():
        if obj.type.name != "MonoBehaviour":
            continue
        try:
            data = obj.read()
        except Exception:  # noqa: BLE001
            continue
        script = data.m_Script
        script_name = script.read().m_Name if script else None
        if script_name != "AvatarSetting":
            continue
        candidates.append(obj)
        if (data.m_Name or "").lower() == lname:
            return obj
    if len(candidates) == 1:
        return candidates[0]
    return None


def iter_bundles(root: Path, pattern: str = "*.bdl") -> Iterable[Path]:
    return root.rglob(pattern)
