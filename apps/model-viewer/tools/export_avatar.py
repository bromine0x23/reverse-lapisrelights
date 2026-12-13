"""Export a Lapis Re:LiGHTs character avatar to a self-contained GLB.

Usage:
    python export_avatar.py --character TIA --body "Actors/Avatars/TIA/Ava_Tia_Ur002/..." \
        --equip "Actors/Avatars/TIA/Ava_Tia_Ur002/Ava_Tia_Hat_Ur002/Ava_Tia_Hat_Ur002" \
        --title "ティアラ UR002" --out ../../models/tia/ur002

The exporter merges the private bind-pose skeletons of every part into a single
glTF skin, embeds the Unity textures (main / shade / mask / specular / feature)
and writes a `model.json` describing how the original materials were set up so
the web viewer can rebuild the toon shading.
"""

from __future__ import annotations

import argparse
import io
import json
import sys
from pathlib import Path

import numpy as np

sys.path.insert(0, str(Path(__file__).resolve().parent))

from lapis_assets import AssetLibrary, find_avatar_setting, local_trs  # noqa: E402
from lapis_gltf import GLTFBuilder, FLOAT, UNSIGNED_BYTE, UNSIGNED_INT, UNSIGNED_SHORT, ARRAY_BUFFER, ELEMENT_ARRAY_BUFFER  # noqa: E402

from UnityPy.helpers.MeshHelper import MeshHandler  # noqa: E402

MIRROR = np.diag([-1.0, 1.0, 1.0, 1.0])


def convert_position(p) -> tuple[float, float, float]:
    return (-float(p[0]), float(p[1]), float(p[2]))


def convert_quaternion(q) -> list[float]:
    x, y, z, w = (float(v) for v in q)
    return [x, -y, -z, w]


def unity_matrix(tt) -> np.ndarray:
    """Matrix4x4 serialized as e00..e33 in row-major order (dict or UnityPy object)."""
    def f(name):
        return float(tt[name] if isinstance(tt, dict) else getattr(tt, name))

    return np.array(
        [
            [f("e00"), f("e01"), f("e02"), f("e03")],
            [f("e10"), f("e11"), f("e12"), f("e13")],
            [f("e20"), f("e21"), f("e22"), f("e23")],
            [f("e30"), f("e31"), f("e32"), f("e33")],
        ],
        dtype=np.float64,
    )


def convert_matrix(m: np.ndarray) -> np.ndarray:
    """Conjugate a Unity matrix by the X mirror used for glTF."""
    return MIRROR @ m @ MIRROR


def _trs_matrix(trs: dict) -> np.ndarray:
    """Local Unity TRS -> column-vector 4x4 matrix."""
    x, y, z, w = (float(v) for v in trs["rotation"])
    sx, sy, sz = (float(v) for v in trs["scale"])
    tx, ty, tz = (float(v) for v in trs["translation"])
    r = np.array(
        [
            [1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)],
            [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)],
            [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)],
        ],
        dtype=np.float64,
    )
    m = np.eye(4, dtype=np.float64)
    m[:3, :3] = r * np.array([sx, sy, sz], dtype=np.float64)
    m[:3, 3] = [tx, ty, tz]
    return m


def _vec3_rh(v: dict | None, default=(0.0, 0.0, 0.0)) -> list[float]:
    if not isinstance(v, dict):
        return list(default)
    return [
        round(-float(v.get("x", 0.0)), 6),
        round(float(v.get("y", 0.0)), 6),
        round(float(v.get("z", 0.0)), 6),
    ]


def _leaf(path: str | None) -> str:
    if not path:
        return ""
    return path.replace("\\", "/").rsplit("/", 1)[-1]


def extract_spring_setting(lib: AssetLibrary, bundle, setting: dict) -> dict | None:
    """Read `AvatarSetting.m_SpringSetting` and convert vectors to glTF RH space."""
    pptr = setting.get("m_SpringSetting")
    if not isinstance(pptr, dict) or not pptr.get("m_PathID"):
        return None
    _, spring_obj = lib.resolve_ref(bundle, pptr)
    if spring_obj is None:
        return None
    try:
        st = spring_obj.read_typetree()
    except Exception:  # noqa: BLE001
        return None
    bones = []
    for b in st.get("boneParameters") or []:
        node = _leaf(b.get("nodeName"))
        child = _leaf(b.get("childPath"))
        if not node or not child:
            continue
        entry = {
            "node": node,
            "child": child,
            "axis": _vec3_rh(b.get("boneAxis"), (-1.0, 0.0, 0.0)),
            "radius": round(float(b.get("radius", 0.01)), 6),
            "stiffness": round(float(b.get("stiffnessForce", 0.05)), 6),
            "drag": round(float(b.get("dragForce", 0.4)), 6),
            "force": _vec3_rh(b.get("externalForce"), (0.0, -0.001, 0.0)),
        }
        sib = _leaf(b.get("sibilingPath"))
        if sib:
            entry["sibling"] = sib
        cids = [int(x) for x in (b.get("colliderIDs") or []) if int(x) > 0]
        if cids:
            entry["colliders"] = cids
        if b.get("enableRotationLimit"):
            lo = b.get("lowRotationLimit") or {}
            hi = b.get("highRotationLimit") or {}
            # Unity LH -> glTF RH X-mirror: X angle keeps sign; Y and Z negate
            rlo = [
                round(float(lo.get("x", -360.0)), 4),
                round(-float(hi.get("y", 360.0)), 4),
                round(-float(hi.get("z", 360.0)), 4),
            ]
            rhi = [
                round(float(hi.get("x", 360.0)), 4),
                round(-float(lo.get("y", -360.0)), 4),
                round(-float(lo.get("z", -360.0)), 4),
            ]
            if any(abs(v) < 359.9 for v in (*rlo, *rhi)):
                entry["limitLow"] = rlo
                entry["limitHigh"] = rhi
        bones.append(entry)

    colliders = []
    for c in st.get("colliderParameters") or []:
        node = _leaf(c.get("nodeName"))
        if not node:
            continue
        entry = {
            "node": node,
            "radius": round(float(c.get("radius", 0.05)), 6),
        }
        off = _vec3_rh(c.get("offset"), (0.0, 0.0, 0.0))
        if any(abs(v) > 1e-6 for v in off):
            entry["offset"] = off
        sib = _leaf(c.get("sibilingPath"))
        if sib:
            entry["sibling"] = sib
        colliders.append(entry)

    if not bones and not colliders:
        return None
    return {"bones": bones, "colliders": colliders}


class AvatarExporter:
    def __init__(self, lib: AssetLibrary, out_dir: Path, title: str):
        self.lib = lib
        self.out_dir = out_dir
        self.title = title
        self.glb = GLTFBuilder()
        self.root = self.glb.add_node(name=title)
        self.glb.add_scene_root(self.root)
        self.reference_root = self.glb.add_node(name="Reference")
        self.glb.set_children(self.root, [self.reference_root])
        self.bones: dict[str, int] = {}
        self.bone_trs: dict[str, dict] = {}
        self.materials: dict[str, dict] = {}
        self.textures: dict[int, dict] = {}
        self.parts: list[dict] = []
        self.warnings: list[str] = []
        self.vertex_total = 0
        self.triangle_total = 0
        self.extra_bones = 0
        self.spring_bones: list[dict] = []
        self.spring_colliders: list[dict] = []

    # ------------------------------------------------------------------
    def ensure_bone(self, key: str, trs: dict) -> int:
        node = self.bones.get(key)
        if node is not None:
            prev = self.bone_trs[key]
            if any(abs(a - b) > 1e-5 for a, b in zip(prev["translation"], trs["translation"])):
                self.warnings.append(f"bone transform mismatch: {key}")
            return node
        node = self.glb.add_node(
            name=key.rsplit("/", 1)[-1],
            translation=[-trs["translation"][0], trs["translation"][1], trs["translation"][2]],
            rotation=convert_quaternion(trs["rotation"]),
            scale=list(trs["scale"]),
        )
        self.bones[key] = node
        self.bone_trs[key] = trs
        parent_key = key.rsplit("/", 1)[0]
        parent = self.bones.get(parent_key) if "/" in key else None
        if parent is None:
            parent = self.reference_root
        children = self.glb.nodes[parent].get("children", [])
        children.append(node)
        self.glb.nodes[parent]["children"] = children
        return node

    # ------------------------------------------------------------------
    def add_skeleton(self, asset: str = "Actors/Skeletons/Skl_Std"):
        """Register the canonical bind-pose skeleton as the shared bone tree.

        Single-part exports need it so attach parts (`m_Dummy`) find their bone
        even when no body part is exported in the same file.
        """
        bundle, _ = self.lib.bundle_for_asset(asset)
        root_go = None
        root_tf = None
        for obj in bundle.objects.values():
            if obj.type.name != "GameObject":
                continue
            data = obj.read()
            if (data.m_Name or "").lower() != asset.rsplit("/", 1)[-1].lower():
                continue
            root_go = obj
            root_tf = self.lib.transform_of_gameobject(bundle, obj.path_id)
            break
        if root_tf is None:
            raise RuntimeError(f"skeleton not found: {asset}")
        transforms = self.lib.walk_transform_tree(bundle, root_tf)
        reference = next((t for t in transforms if t["parent"] == root_tf and t["name"] == "Reference"), None)
        if reference is None:
            raise RuntimeError(f"skeleton has no Reference node: {asset}")
        prefix = reference["path"] + "/"
        for item in transforms:
            if item["pid"] == reference["pid"] or not item["path"].startswith(prefix):
                continue
            self.ensure_bone(item["path"][len(prefix) :], local_trs(item["tt"]))

    # ------------------------------------------------------------------
    def add_part(self, asset_path: str, label: str | None = None) -> None:
        bundle, asset_name = self.lib.bundle_for_asset(asset_path)
        setting_bundle = bundle
        setting_obj = find_avatar_setting(bundle, asset_name)
        if setting_obj is None:
            raise RuntimeError(f"AvatarSetting not found: {asset_path}")
        setting = setting_obj.read_typetree()
        spring_data = extract_spring_setting(self.lib, setting_bundle, setting)
        if spring_data:
            self.spring_bones.extend(spring_data["bones"])
            self.spring_colliders.extend(spring_data["colliders"])
        prefab_pptr = setting["m_Prefab"]
        prefab_bundle, prefab_obj = self.lib.resolve_ref(bundle, prefab_pptr)
        if prefab_obj is None:
            raise RuntimeError(f"prefab not found: {asset_path}")
        bundle = prefab_bundle
        prefab_pid = prefab_obj.path_id
        root_tf = self.lib.transform_of_gameobject(bundle, prefab_pid)
        if root_tf is None:
            raise RuntimeError(f"prefab has no transform: {asset_path}")
        transforms = self.lib.walk_transform_tree(bundle, root_tf)

        part_name = label or setting["m_Name"]
        part_info = {
            "name": part_name,
            "asset": asset_path,
            "type": "skinning" if setting["m_Type"] == 1 else "attach",
            "dummy": setting.get("m_Dummy") or "",
            "heel": None,
            "meshes": [],
        }
        if setting.get("m_HeelSetting", {}).get("m_PathID"):
            heel_tt = bundle.typetree(setting["m_HeelSetting"]["m_PathID"])
            if heel_tt:
                part_info["heel"] = {
                    "angle": heel_tt.get("tweakFootAngle"),
                    "height": heel_tt.get("tweakFootHeight"),
                }

        # -- register every bone of the part's own Reference copy ---------
        reference_child = None
        for item in transforms:
            if item["parent"] == root_tf and item["name"] == "Reference":
                reference_child = item
                break
        part_nodes: dict[int, int] = {}
        if reference_child is not None:
            ref_pid = reference_child["pid"]
            prefix = reference_child["path"] + "/"
            for item in transforms:
                if item["pid"] == ref_pid or not item["path"].startswith(prefix):
                    continue
                key = item["path"][len(prefix) :]
                self.ensure_bone(key, local_trs(item["tt"]))
        else:
            # Attach parts without a Reference tree keep a private skeleton
            # (e.g. spring-bone accessories); rebuild it below the dummy bone.
            dummy = (setting.get("m_Dummy") or "").strip()
            parent = self.root
            if dummy:
                node = self._attach_parent(dummy)
                if node is not None:
                    parent = node
            part_nodes = self._build_part_nodes(transforms, parent)

        # -- meshes -------------------------------------------------------
        for item in transforms:
            for comp in self.lib.components_of_transform(bundle, item["pid"]):
                if comp.type.name == "SkinnedMeshRenderer":
                    tt = comp.read_typetree()
                    if not self._has_local_material(bundle, tt):
                        continue
                    mesh_info = self._add_skinned_mesh(bundle, item, tt, transforms, reference_child, part_nodes)
                    part_info["meshes"].append(mesh_info)
                elif comp.type.name == "MeshRenderer":
                    tt = comp.read_typetree()
                    if not self._has_local_material(bundle, tt):
                        continue
                    mesh_info = self._add_static_mesh(bundle, item, tt, transforms, reference_child, setting, part_nodes)
                    if mesh_info:
                        part_info["meshes"].append(mesh_info)

        if not part_info["meshes"]:
            self.warnings.append(f"part has no renderable mesh: {asset_path}")
        self.parts.append(part_info)

    # ------------------------------------------------------------------
    def _build_part_nodes(self, transforms: list[dict], parent: int) -> dict[int, int]:
        """Create glTF nodes for a self-contained part hierarchy, preserving TRS."""
        nodes: dict[int, int] = {}
        for item in transforms:
            trs = local_trs(item["tt"])
            node = self.glb.add_node(
                name=item["name"],
                translation=[-trs["translation"][0], trs["translation"][1], trs["translation"][2]],
                rotation=convert_quaternion(trs["rotation"]),
                scale=list(trs["scale"]),
            )
            owner = parent if item["parent"] is None else nodes.get(item["parent"], parent)
            children = self.glb.nodes[owner].get("children", [])
            children.append(node)
            self.glb.nodes[owner]["children"] = children
            nodes[item["pid"]] = node
        return nodes

    # ------------------------------------------------------------------
    def _has_local_material(self, bundle, tt) -> bool:
        for mat in tt.get("m_Materials", []):
            if not mat.get("m_PathID"):
                continue
            _, obj = self.lib.resolve_ref(bundle, mat)
            if obj is not None and obj.type.name == "Material":
                return True
        return False

    def _mesh_primitive(self, bundle, mesh_pptr: dict, material_ptrs: list[dict], name: str):
        mesh_bundle, mesh_obj = self.lib.resolve_ref(bundle, mesh_pptr)
        if mesh_obj is None:
            raise RuntimeError(f"mesh not found: {mesh_pptr}")
        mesh = mesh_obj.read()
        handled = MeshHandler(mesh)
        handled.process()

        positions = np.asarray(handled.m_Vertices, dtype=np.float32)
        positions[:, 0] *= -1
        vertex_count = len(positions)

        normals = handled.m_Normals
        if normals:
            normals = np.asarray(normals, dtype=np.float32)[:, :3].copy()
            normals[:, 0] *= -1
        else:
            normals = np.zeros_like(positions)

        uv = handled.m_UV0
        if uv:
            uv = np.asarray(uv, dtype=np.float32).copy()
            uv[:, 1] = 1.0 - uv[:, 1]
        else:
            uv = np.zeros((vertex_count, 2), dtype=np.float32)

        uv1 = handled.m_UV1
        if uv1:
            uv1 = np.asarray(uv1, dtype=np.float32)[:, :2].copy()
            uv1[:, 1] = 1.0 - uv1[:, 1]
        else:
            uv1 = None

        # Export Unity vertex colors (normalized u8 VEC4, 4 bytes/vertex):
        #   R: outline width multiplier (or eye highlight overlay mask on eye_GEO)
        #   G: outline Z-offset pushback (1 - G)
        raw_colors = handled.m_Colors
        if raw_colors and len(raw_colors) >= vertex_count:
            col_arr = np.asarray(raw_colors[:vertex_count], dtype=np.float32)
            if col_arr.ndim == 2 and col_arr.shape[1] >= 3:
                if col_arr.shape[1] == 3:
                    col_arr = np.concatenate([col_arr, np.ones((vertex_count, 1), dtype=np.float32)], axis=1)
                else:
                    col_arr = col_arr[:, :4]
                colors = np.rint(np.clip(col_arr, 0.0, 1.0) * 255.0).astype(np.uint8)
            else:
                colors = None
        else:
            colors = None

        # Export tangents (X-mirrored for LH -> RH) for Hair smooth-normal outlines
        # and Body Feature anisotropic specular.
        raw_tangents = handled.m_Tangents
        if raw_tangents and len(raw_tangents) >= vertex_count:
            tan_arr = np.asarray(raw_tangents[:vertex_count], dtype=np.float32)
            if tan_arr.ndim == 2 and tan_arr.shape[1] >= 4:
                tangents = tan_arr[:, :4].copy()
                tangents[:, 0] *= -1.0
                tangents[:, 3] *= -1.0
            else:
                tangents = None
        else:
            tangents = None

        triangles = handled.get_triangles()
        submeshes = []
        primitives = []
        for i, tris in enumerate(triangles):
            tris = np.asarray(tris, dtype=np.uint32)
            if tris.size == 0:
                continue
            if material_ptrs and i >= len(material_ptrs):
                continue
            tris = tris.reshape(-1, 3)[:, ::-1].reshape(-1)  # Unity LH -> glTF RH winding
            submeshes.append(tris)
            mat_idx = self._material_index(bundle, material_ptrs[i] if i < len(material_ptrs) else None)
            prim_entry = {
                "attributes": {},
                "mode": 4,
            }
            if mat_idx is not None:
                prim_entry["material"] = mat_idx
            primitives.append(prim_entry)

        attributes = {
            "POSITION": self.glb.add_accessor(
                positions, FLOAT, "VEC3", target=ARRAY_BUFFER, min_max=True
            ),
            "NORMAL": self.glb.add_accessor(normals, FLOAT, "VEC3", target=ARRAY_BUFFER),
            "TEXCOORD_0": self.glb.add_accessor(uv, FLOAT, "VEC2", target=ARRAY_BUFFER),
        }
        if colors is not None:
            attributes["COLOR_0"] = self.glb.add_accessor(
                colors, UNSIGNED_BYTE, "VEC4", target=ARRAY_BUFFER, normalized=True
            )
        if tangents is not None:
            attributes["TANGENT"] = self.glb.add_accessor(tangents, FLOAT, "VEC4", target=ARRAY_BUFFER)
        if uv1 is not None:
            attributes["TEXCOORD_1"] = self.glb.add_accessor(uv1, FLOAT, "VEC2", target=ARRAY_BUFFER)

        morph_targets = self._morph_targets(mesh, vertex_count)

        return {
            "name": name,
            "vertex_count": vertex_count,
            "positions": positions,
            "normals": normals,
            "attributes": attributes,
            "submeshes": submeshes,
            "primitives": primitives,
            "morph_targets": morph_targets,
            "mesh": mesh,
            "handled": handled,
        }

    def _morph_targets(self, mesh, vertex_count: int) -> dict:
        shapes = mesh.m_Shapes
        if not shapes or not getattr(shapes, "channels", None):
            return {"targets": [], "names": []}
        raw = shapes.vertices or []
        names: list[str] = []
        targets: list[dict] = []
        for channel in shapes.channels:
            delta = np.zeros((vertex_count, 3), dtype=np.float32)
            frame = channel.frameIndex
            shape = shapes.shapes[frame]
            first = shape.firstVertex
            count = shape.vertexCount
            for i in range(first, first + count):
                sv = raw[i]
                idx = sv.index
                if idx >= vertex_count:
                    continue
                v = sv.vertex
                delta[idx] = (-float(v.x), float(v.y), float(v.z))
            names.append(channel.name)
            targets.append(
                {"POSITION": self.glb.add_accessor(delta, FLOAT, "VEC3", target=ARRAY_BUFFER, min_max=True)}
            )
        return {"targets": targets, "names": names}

    # ------------------------------------------------------------------
    def _add_skinned_mesh(self, bundle, item, tt, transforms, reference_child, part_nodes):
        material_ptrs = list(tt["m_Materials"])
        material_names = []
        for mat in material_ptrs:
            _, obj = self.lib.resolve_ref(bundle, mat)
            material_names.append(obj.read().m_Name if obj else None)

        prim = self._mesh_primitive(bundle, tt["m_Mesh"], material_ptrs, item["name"])

        bone_path_by_pid = {t["pid"]: t["path"] for t in transforms}
        ref_prefix = reference_child["path"] + "/" if reference_child else ""
        joints = []
        for bone in tt["m_Bones"]:
            pid = bone["m_PathID"]
            if part_nodes:
                node = part_nodes.get(pid)
                if node is None:
                    self.warnings.append(f"local bone not found: {item['name']}")
                    node = self.root
                joints.append(node)
                continue
            path = bone_path_by_pid.get(pid)
            if path is None or not path.startswith(ref_prefix):
                self.warnings.append(f"bone outside Reference: {item['name']}")
                joints.append(self.reference_root)
                continue
            key = path[len(ref_prefix) :]
            joints.append(self.bones[key])

        # skin weights (Unity 2019.4 may omit channel 12 BlendWeights for 1-bone
        # rigid skinning, leaving only channel 13 BlendIndices with implicit weight 1.0)
        handled = prim["handled"]
        raw_weights = handled.m_BoneWeights or []
        raw_joints = handled.m_BoneIndices or []
        n = prim["vertex_count"]
        j = np.zeros((n, 4), dtype=np.uint16)
        w = np.zeros((n, 4), dtype=np.float32)
        nw = len(raw_weights)
        nj = len(raw_joints)
        for vi in range(min(n, max(nw, nj))):
            rj = np.asarray(raw_joints[vi], dtype=np.int64).reshape(-1)[:4] if vi < nj else np.zeros(0, dtype=np.int64)
            rw = np.asarray(raw_weights[vi], dtype=np.float32).reshape(-1)[:4] if vi < nw else np.zeros(0, dtype=np.float32)
            ws = np.zeros(4, dtype=np.float32)
            js = np.zeros(4, dtype=np.int64)
            js[: len(rj)] = rj
            if len(rw) > 0:
                ws[: len(rw)] = rw
            elif len(rj) > 0:
                ws[0] = 1.0
            order = np.argsort(-ws) if ws.sum() > 0 else np.arange(4)
            ws, js = ws[order], js[order]
            total = float(ws.sum())
            if total > 1e-8:
                ws = ws / total
            j[vi] = np.clip(js, 0, 65535)
            w[vi] = ws
        prim["attributes"]["JOINTS_0"] = self.glb.add_accessor(j, UNSIGNED_SHORT, "VEC4", target=ARRAY_BUFFER)
        # pack weights as normalized bytes (4 bytes/vertex instead of 16); the
        # rounding remainder is pushed onto the largest weight so each row
        # still sums to 1.0
        q = np.rint(np.clip(w, 0.0, 1.0) * 255.0).astype(np.int16)
        diff = 255 - q.sum(axis=1)
        q[np.arange(n), q.argmax(axis=1)] += diff
        q = np.clip(q, 0, 255).astype(np.uint8)
        q[w.sum(axis=1) <= 1e-8] = 0
        prim["attributes"]["WEIGHTS_0"] = self.glb.add_accessor(
            q, UNSIGNED_BYTE, "VEC4", target=ARRAY_BUFFER, normalized=True
        )

        # inverse bind matrices
        bindposes = prim["mesh"].m_BindPose or []
        ibms = []
        for k in range(len(joints)):
            if k < len(bindposes):
                m = convert_matrix(unity_matrix(bindposes[k]))
            else:
                m = np.eye(4)
            ibms.append(m.T.reshape(-1))
        ibm_accessor = self.glb.add_accessor(np.asarray(ibms, dtype=np.float32), FLOAT, "MAT4")

        skin = {
            "name": f"{item['name']}_skin",
            "joints": joints,
            "inverseBindMatrices": ibm_accessor,
        }
        self.glb.skins.append(skin)
        skin_index = len(self.glb.skins) - 1

        node = self.glb.add_node(name=item["name"], skin=skin_index)
        children = self.glb.nodes[self.root].get("children", [])
        children.append(node)
        self.glb.nodes[self.root]["children"] = children

        mesh_index = self._finalize_mesh(prim)
        self.glb.nodes[node]["mesh"] = mesh_index

        self.vertex_total += prim["vertex_count"]
        self.triangle_total += sum(len(s) // 3 for s in prim["submeshes"])
        return {
            "name": item["name"],
            "node": node,
            "mesh": mesh_index,
            "vertexCount": prim["vertex_count"],
            "material": material_names,
            "blendShapes": prim["morph_targets"]["names"],
            "joints": len(joints),
        }

    def _add_static_mesh(self, bundle, item, tt, transforms, reference_child, setting, part_nodes):
        mesh_filter = None
        for comp in self.lib.components_of_transform(bundle, item["pid"]):
            if comp.type.name == "MeshFilter":
                mesh_filter = comp.read_typetree()
        if not mesh_filter:
            return None
        _, mesh_obj = self.lib.resolve_ref(bundle, mesh_filter["m_Mesh"])
        if mesh_obj is None:
            self.warnings.append(f"skip unresolved static mesh on {item['name']}: {mesh_filter['m_Mesh']}")
            return None
        material_ptrs = list(tt["m_Materials"])
        material_names = []
        for mat in material_ptrs:
            _, obj = self.lib.resolve_ref(bundle, mat)
            material_names.append(obj.read().m_Name if obj else None)
        prim = self._mesh_primitive(bundle, mesh_filter["m_Mesh"], material_ptrs, item["name"])

        if part_nodes and item["pid"] in part_nodes:
            node = part_nodes[item["pid"]]
        else:
            # Attach parts are parented to a bone (m_Dummy).  The prefab keeps
            # its own local hierarchy (Root -> *_GRP -> *_GEO), so rebuild that
            # chain below the bone instead of collapsing it.
            dummy = (setting.get("m_Dummy") or "").strip()
            parent = self.root
            if dummy:
                node = self._attach_parent(dummy)
                if node is not None:
                    parent = node

            by_pid = {t["pid"]: t for t in transforms}
            chain = []
            cur = item
            while cur is not None:
                chain.append(cur)
                cur = by_pid.get(cur["parent"]) if cur["parent"] else None
            chain.reverse()

            for entry in chain[:-1]:
                trs = local_trs(entry["tt"])
                node = self.glb.add_node(
                    name=entry["name"],
                    translation=[-trs["translation"][0], trs["translation"][1], trs["translation"][2]],
                    rotation=convert_quaternion(trs["rotation"]),
                    scale=list(trs["scale"]),
                )
                children = self.glb.nodes[parent].get("children", [])
                children.append(node)
                self.glb.nodes[parent]["children"] = children
                parent = node

            trs = local_trs(item["tt"])
            node = self.glb.add_node(
                name=item["name"],
                translation=[-trs["translation"][0], trs["translation"][1], trs["translation"][2]],
                rotation=convert_quaternion(trs["rotation"]),
                scale=list(trs["scale"]),
            )
            children = self.glb.nodes[parent].get("children", [])
            children.append(node)
            self.glb.nodes[parent]["children"] = children

        mesh_index = self._finalize_mesh(prim)
        self.glb.nodes[node]["mesh"] = mesh_index
        self.vertex_total += prim["vertex_count"]
        self.triangle_total += sum(len(s) // 3 for s in prim["submeshes"])
        return {
            "name": item["name"],
            "node": node,
            "mesh": mesh_index,
            "vertexCount": prim["vertex_count"],
            "material": material_names,
            "blendShapes": [],
            "joints": 0,
        }

    DUMMY_FALLBACK = {
        "Head_Point": ("Bip001_Head", "Head_End"),
        "Spine_Point": ("Bip001_Spine1", "Bip001_Spine"),
        "Hip_Point": ("Bip001_Pelvis",),
        "LeftHand_Point": ("Bip001_L_Hand",),
        "RightHand_Point": ("Bip001_R_Hand",),
        "HeadHit": ("Bip001_Head",),
    }

    @staticmethod
    def _qmul(a, b):
        ax, ay, az, aw = a
        bx, by, bz, bw = b
        return [
            aw * bx + ax * bw + ay * bz - az * by,
            aw * by - ax * bz + ay * bw + az * bx,
            aw * bz + ax * by - ay * bx + az * bw,
            aw * bw - ax * bx - ay * by - az * bz,
        ]

    def _bone_world_rotation(self, key: str) -> list[float]:
        q = [0.0, 0.0, 0.0, 1.0]
        parts = key.split("/")
        for i in range(1, len(parts) + 1):
            node = self.bones.get("/".join(parts[:i]))
            if node is None:
                continue
            local = self.glb.nodes[node].get("rotation", [0.0, 0.0, 0.0, 1.0])
            q = self._qmul(q, local)
        return q

    def _attach_parent(self, dummy: str) -> int | None:
        key = None
        if dummy in self.bones:
            key = dummy
        else:
            for candidate in self.bones:
                if candidate.rsplit("/", 1)[-1] == dummy:
                    key = candidate
                    break
        if key:
            return self.bones[key]
        # reduced skeletons (e.g. common uniforms) may lack the *_Point helpers.
        # Those helpers are identity-rotation anchors below a biped bone, so
        # recreate one instead of using the rotated bone directly.
        for alt in self.DUMMY_FALLBACK.get(dummy, ()):
            for candidate in self.bones:
                if candidate.rsplit("/", 1)[-1] != alt:
                    continue
                world = self._bone_world_rotation(candidate)
                anchor = self.glb.add_node(
                    name=f"{dummy}_anchor",
                    translation=[0.0, 0.0, 0.0],
                    rotation=[-world[0], -world[1], -world[2], world[3]],
                    scale=[1.0, 1.0, 1.0],
                )
                children = self.glb.nodes[self.bones[candidate]].get("children", [])
                children.append(anchor)
                self.glb.nodes[self.bones[candidate]]["children"] = children
                self.warnings.append(f"attach dummy {dummy} -> anchor on {alt}")
                return anchor
        self.warnings.append(f"attach dummy bone not found: {dummy}")
        return None

    # ------------------------------------------------------------------
    def _finalize_mesh(self, prim: dict) -> int:
        primitives = []
        morph = prim["morph_targets"]
        for i, idx in enumerate(prim["submeshes"]):
            base = dict(prim["primitives"][i])
            base["attributes"] = prim["attributes"]
            # 16-bit indices unless the primitive really needs 32-bit
            if idx.size and int(idx.max()) < 65536:
                idx = idx.astype(np.uint16)
                index_type = UNSIGNED_SHORT
            else:
                index_type = UNSIGNED_INT
            base["indices"] = self.glb.add_accessor(
                idx, index_type, "SCALAR", target=ELEMENT_ARRAY_BUFFER
            )
            if morph["targets"]:
                base["targets"] = morph["targets"]
            primitives.append(base)
        mesh = {"name": prim["name"], "primitives": primitives}
        if morph["names"]:
            mesh["extras"] = {"targetNames": morph["names"]}
        self.glb.meshes.append(mesh)
        return len(self.glb.meshes) - 1

    def _material_index(self, bundle, mat_pptr: dict | None) -> int | None:
        if not mat_pptr:
            return None
        mat_bundle, obj = self.lib.resolve_ref(bundle, mat_pptr)
        if obj is None or obj.type.name != "Material":
            return None
        name = obj.read().m_Name
        desc = self.materials.get(name)
        if desc is None:
            desc = self._material_descriptor(mat_bundle, obj)
            self.materials[name] = desc
        gltf_mat = dict(desc["gltf"])
        gltf_mat["name"] = name
        return self.glb.add_material(gltf_mat)

    def _material_descriptor(self, bundle, obj) -> dict:
        tt = obj.read_typetree()
        props = tt.get("m_SavedProperties", {})
        tex_envs = {k: v for k, v in props.get("m_TexEnvs", [])}
        floats = {k: float(v) for k, v in props.get("m_Floats", [])}
        colors = {k: [float(v["r"]), float(v["g"]), float(v["b"]), float(v["a"])] for k, v in props.get("m_Colors", [])}
        shader = self.lib.shader_name(bundle, tt.get("m_Shader")) or ""
        keywords = tt.get("m_ShaderKeywords") or ""
        if isinstance(keywords, list):
            keywords = " ".join(str(k) for k in keywords)

        textures = {}
        for slot, prop in (
            ("main", "_MainTex"),
            ("shade", "_ShadeTex"),
            ("mask", "_MaskTex"),
            ("specular", "_SpecularTex"),
            ("feature", "_FeatureTex"),
        ):
            entry = tex_envs.get(prop)
            if not entry:
                continue
            mat_tex = entry
            pptr = mat_tex.get("m_Texture", {})
            if not pptr.get("m_PathID"):
                continue
            tex_bundle, tex_obj = self.lib.resolve_ref(bundle, pptr)
            if tex_obj is None or tex_obj.type.name != "Texture2D":
                continue
            tex = tex_obj.read()
            key = (str(tex_bundle.path), tex_obj.path_id)
            info = self.textures.get(key)
            if info is None:
                image = tex.image
                buf = io.BytesIO()
                image.save(buf, format="PNG", optimize=True)
                ref = self.glb.add_png_texture(tex.m_Name, buf.getvalue(), image.width, image.height)
                info = {
                    "name": tex.m_Name,
                    "index": ref.index,
                    "width": image.width,
                    "height": image.height,
                    "scale": [mat_tex.get("m_Scale", {}).get("x", 1.0), mat_tex.get("m_Scale", {}).get("y", 1.0)],
                    "offset": [mat_tex.get("m_Offset", {}).get("x", 0.0), mat_tex.get("m_Offset", {}).get("y", 0.0)],
                }
                self.textures[key] = info
            textures[slot] = {
                "index": info["index"],
            }
            # texture transforms are rare; only keep them when non-default
            if info["scale"] != [1.0, 1.0]:
                textures[slot]["scale"] = info["scale"]
            if info["offset"] != [0.0, 0.0]:
                textures[slot]["offset"] = info["offset"]

        # glTF fallback material
        gltf_mat: dict = {"pbrMetallicRoughness": {"metallicFactor": 0.0, "roughnessFactor": 0.8}}
        if "main" in textures:
            gltf_mat["pbrMetallicRoughness"]["baseColorTexture"] = {"index": textures["main"]["index"]}
        if "Color" in colors:
            gltf_mat["pbrMetallicRoughness"]["baseColorFactor"] = colors["Color"]
        if "Cutout" in shader:
            gltf_mat["alphaMode"] = "MASK"
            gltf_mat["alphaCutoff"] = floats.get("_Cutoff", 0.5)
        elif "Transparent" in shader:
            gltf_mat["alphaMode"] = "BLEND"
        else:
            gltf_mat["alphaMode"] = "OPAQUE"
        if "OutlineColor" in colors:
            gltf_mat["extras"] = {"outlineColor": colors["OutlineColor"]}

        return {
            "shader": shader,
            "keywords": str(keywords).strip(),
            "textures": textures,
            "floats": floats,
            "colors": colors,
            "gltf": gltf_mat,
        }

    # ------------------------------------------------------------------
    def finish(self) -> dict:
        data = self.glb.to_glb()
        self.out_dir.mkdir(parents=True, exist_ok=True)
        (self.out_dir / "model.glb").write_bytes(data)
        # Only what the viewer reads: material setup, export stats and the
        # part type / dummy bone. Everything else (asset path, mesh tables,
        # glTF fallback material, keywords, warnings) is derivable from the
        # GLB or the catalog and would just bloat the per-part JSON.
        materials = {}
        for name, desc in self.materials.items():
            entry = {
                "shader": desc.get("shader", ""),
                "textures": desc.get("textures", {}),
                "floats": desc.get("floats", {}),
                "colors": desc.get("colors", {}),
            }
            if desc.get("keywords"):
                entry["keywords"] = desc["keywords"]
            materials[name] = entry
        model_json = {
            "stats": {
                "bones": len(self.bones) + self.extra_bones,
                "vertices": self.vertex_total,
                "triangles": self.triangle_total,
                "bytes": len(data),
            },
            "parts": [
                {
                    "type": p.get("type"),
                    "dummy": p.get("dummy"),
                }
                for p in self.parts
            ],
            "materials": materials,
        }
        if self.spring_bones or self.spring_colliders:
            model_json["spring"] = {
                "bones": self.spring_bones,
                "colliders": self.spring_colliders,
            }
        (self.out_dir / "model.json").write_text(
            json.dumps(model_json, ensure_ascii=False, indent=2), encoding="utf-8"
        )
        # callers print/aggregate the warnings; they are not stored in the file
        return {**model_json, "warnings": self.warnings}


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--character", required=True, help="character short name, e.g. TIA (informational)")
    parser.add_argument("--body", required=True, help="body AvatarSetting asset path")
    parser.add_argument("--equip", action="append", default=[], help="equipment AvatarSetting asset path")
    parser.add_argument("--title", default=None)
    parser.add_argument("--out", required=True, help="output directory")
    parser.add_argument("--assets-dir", default=None, help="override LAPIS_ASSETS_DIR")
    args = parser.parse_args()

    import os

    if args.assets_dir:
        os.environ["LAPIS_ASSETS_DIR"] = args.assets_dir

    lib = AssetLibrary()
    out = Path(args.out)
    exporter = AvatarExporter(lib, out, args.title or args.character)
    human = f"Actors/Avatars/{args.character}/Human"
    exporter.add_part(f"{human}/Hum_{args.character.capitalize()}_Face_00", "Face")
    exporter.add_part(f"{human}/Hum_{args.character.capitalize()}_Hair_00", "Hair")
    exporter.add_part(args.body, "Body")
    for i, equip in enumerate(args.equip):
        exporter.add_part(equip, f"Equip{i + 1}")
    result = exporter.finish()
    print(json.dumps(result["stats"], ensure_ascii=False))
    for warning in result["warnings"]:
        print("WARN:", warning)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
