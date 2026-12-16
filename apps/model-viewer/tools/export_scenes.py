"""Export static scene prefabs and their baked lighting for the web viewer."""

import argparse
import io
import json
from pathlib import Path

import numpy as np
from UnityPy.helpers.MeshHelper import MeshHandler
from UnityPy.export.Texture2DConverter import parse_image_data

from lapis_assets import AssetLibrary, local_trs
from lapis_gltf import ARRAY_BUFFER, ELEMENT_ARRAY_BUFFER, FLOAT, UNSIGNED_INT, UNSIGNED_SHORT, GLTFBuilder
from stage_show import StageShow


OUTPUT = Path(__file__).resolve().parents[1] / "models" / "scenes"
STAGES = ["bg301", "bg302_mix", "bg303", "bg304", "bg305", "bg306", "bg307", "bg2004"]
REMOVED_VARIANTS = {"scneario1-3bg302", "bg302_scneario1-3", "bg306_stage"}
MAIN = ["bg105", "bg106", "bg107", "bg108"]
GROUPS = {"scene_main": "主界面", "scene_stage": "舞台", "scene_battle": "战斗", "scene_talk": "对话"}


def battle_scenes():
    lib = AssetLibrary()
    for path in sorted((lib.root / "sceneassets/scene_battle").glob("*/prefab.bdl")):
        bundle = lib.load(path)
        for name, pid in sorted(bundle.container.items()):
            # Exclude standalone props and effects, including BG211_FX_W_01.
            if (name.startswith(path.parent.name) and "_fx_" not in name
                    and bundle.obj(pid).type.name == "GameObject"):
                yield name


class SceneExporter:
    def __init__(self, lib, bundle):
        self.lib = lib
        self.bundle = bundle
        self.glb = GLTFBuilder()
        self.meshes = {}
        self.materials = {}
        self.textures = {}
        self.shaders = {}
        self.sky = []

    def image(self, name, image):
        buf = io.BytesIO()
        image.save(buf, format="PNG", compress_level=3)
        return self.glb.add_png_texture(name, buf.getvalue(), *image.size).index

    def skybox(self, renderer):
        # Unity uses an oversized built-in primitive; only the cubemap is needed.
        for ptr in renderer["m_Materials"]:
            source, mat = self.lib.resolve_ref(self.bundle, ptr)
            if mat is None:
                continue
            props = mat.read_typetree()["m_SavedProperties"]
            entry = dict(props["m_TexEnvs"]).get("_Tex", {})
            obj = self.lib.resolve(source, entry.get("m_Texture"))
            if obj is None or obj.type.name != "Cubemap":
                continue
            cube = obj.read()
            data = cube.get_image_data()
            # Each face includes its own mip chain, in +X,-X,+Y,-Y,+Z,-Z order.
            stride = cube.m_CompleteImageSize
            for i in range(6):
                face = parse_image_data(data[i * stride:(i + 1) * stride], cube.m_Width, cube.m_Height,
                                        cube.m_TextureFormat, obj.version, obj.platform, flip=False)
                self.sky.append(self.image(f"{cube.m_Name}_face{i}", face))
            break

    def texture(self, bundle, entry):
        source, obj = self.lib.resolve_ref(bundle, entry.get("m_Texture"))
        if obj is None or obj.type.name != "Texture2D":
            return None
        key = source.path, obj.path_id
        if key not in self.textures:
            tex = obj.read()
            name = f"{tex.m_Name}_{len(self.textures)}"
            self.textures[key] = self.image(name, tex.image)
        return self.textures[key]

    def material(self, ptr):
        source, obj = self.lib.resolve_ref(self.bundle, ptr)
        if obj is None:
            return None
        key = source.path, obj.path_id
        if key in self.materials:
            return self.materials[key]
        data = obj.read_typetree()
        shader_ptr = data["m_Shader"]
        shader_key = source.path, shader_ptr["m_FileID"], shader_ptr["m_PathID"]
        if shader_key not in self.shaders:
            self.shaders[shader_key] = (self.lib.shader_name(source, shader_ptr) or "").lower()
        shader = self.shaders[shader_key]
        props = data["m_SavedProperties"]
        textures = dict(props["m_TexEnvs"])
        main = textures.get("_MainTex", {})
        index = self.texture(source, main)
        if index is None:
            if data["m_Name"] == "FX_MirrorRound":
                # BG302's glass floor sits above the clockwork.
                color = dict(props["m_Colors"])["_Color"]
                self.materials[key] = self.glb.add_material({
                    "name": data["m_Name"], "alphaMode": "BLEND", "doubleSided": True,
                    "pbrMetallicRoughness": {"baseColorFactor": [color[k] for k in "rgb"] + [0.38],
                                             "metallicFactor": 0, "roughnessFactor": 0.25},
                })
                return self.materials[key]
            # BG303 ships with one white, textureless material. Use viewer lights
            # rather than rendering the entire stage as a flat white silhouette.
            if data["m_Name"] == "BG303_all":
                self.materials[key] = self.glb.add_material({
                    "name": data["m_Name"],
                    "pbrMetallicRoughness": {"metallicFactor": 0, "roughnessFactor": 1},
                    "doubleSided": True,
                })
                return self.materials[key]
            return None
        color = dict(props["m_Colors"]).get("_Color", {})
        pbr = {"baseColorTexture": {"index": index},
               "baseColorFactor": [min(1, max(0, color.get(c, 1))) for c in "rgba"]}
        extras = {}
        if self.show:
            floats = dict(props["m_Floats"])
            scroll = [floats.get("_MainUSpeed", floats.get("_USpeed", 0)),
                      -floats.get("_MainVSpeed", floats.get("_VSpeed", 0))]
            if any(scroll):
                extras["scroll"] = scroll
            mask = textures.get("_MaskTex")
            if mask and (floats.get("_MaskUSpeed") or floats.get("_MaskVSpeed")):
                mask_index = self.texture(source, mask)
                if mask_index is not None:
                    extras["mask"] = mask_index
                    extras["maskScroll"] = [floats.get("_MaskUSpeed", 0), -floats.get("_MaskVSpeed", 0)]
                    extras["maskTransform"] = [
                        mask["m_Scale"]["x"], mask["m_Scale"]["y"], mask["m_Offset"]["x"],
                        1 - mask["m_Scale"]["y"] - mask["m_Offset"]["y"],
                    ]
        scale, offset = main["m_Scale"], main["m_Offset"]
        # V is flipped in glTF, including the translation of tiled textures.
        if (scale["x"], scale["y"], offset["x"], offset["y"]) != (1, 1, 0, 0):
            pbr["baseColorTexture"]["extensions"] = {"KHR_texture_transform": {
                "scale": [scale["x"], scale["y"]],
                "offset": [offset["x"], 1 - scale["y"] - offset["y"]],
            }}
        light = self.texture(source, textures.get("_LightMap", {}))
        if light is not None:
            extras["lightMap"] = light
        mat = {"name": f'{data["m_Name"]}_{len(self.materials)}', "pbrMetallicRoughness": pbr,
               "extensions": {"KHR_materials_unlit": {}}, "extras": extras}
        if "cutout" in shader:
            mat.update(alphaMode="MASK", alphaCutoff=dict(props["m_Floats"]).get("_Cutoff", 0.5), doubleSided=True)
        elif any(s in shader for s in ("transparent", "alpha blend", "alphablend", "additive", "(add)")):
            mat.update(alphaMode="BLEND", doubleSided=True)
            extras["additive"] = "add" in shader
        self.materials[key] = self.glb.add_material(mat)
        return self.materials[key]

    def mesh(self, mesh_filter, renderer):
        source, obj = self.lib.resolve_ref(self.bundle, mesh_filter["m_Mesh"])
        if obj is None:
            return None
        materials = tuple(self.material(p) for p in renderer["m_Materials"])
        key = source.path, obj.path_id, materials
        if key in self.meshes:
            return self.meshes[key]
        if not materials or all(m is None for m in materials):
            return None
        mesh = obj.read()
        handler = MeshHandler(mesh)
        handler.process()
        pos = np.array(handler.m_Vertices, dtype=np.float32)
        pos[:, 0] *= -1
        attrs = {"POSITION": self.glb.add_accessor(pos, FLOAT, "VEC3", target=ARRAY_BUFFER, min_max=True)}
        if handler.m_Normals and any(m is not None and "extensions" not in self.glb.materials[m] for m in materials):
            normals = np.array(handler.m_Normals, dtype=np.float32)[:, :3]
            normals[:, 0] *= -1
            attrs["NORMAL"] = self.glb.add_accessor(normals, FLOAT, "VEC3", target=ARRAY_BUFFER)
        for i, channel in enumerate((handler.m_UV0, handler.m_UV1)):
            if channel:
                uv = np.array(channel, dtype=np.float32)[:, :2]
                uv[:, 1] = 1 - uv[:, 1]
                attrs[f"TEXCOORD_{i}"] = self.glb.add_accessor(uv, FLOAT, "VEC2", target=ARRAY_BUFFER)
        primitives = []
        dtype, component = (np.uint16, UNSIGNED_SHORT) if len(pos) < 65536 else (np.uint32, UNSIGNED_INT)
        for i, tris in enumerate(handler.get_triangles()):
            mat = materials[min(i, len(materials) - 1)]
            if mat is None or not len(tris):
                continue
            indices = np.asarray(tris, dtype=dtype)[:, ::-1].reshape(-1)
            index = self.glb.add_accessor(indices, component, "SCALAR", target=ELEMENT_ARRAY_BUFFER)
            primitives.append({"attributes": attrs, "indices": index, "material": mat})
        if not primitives:
            return None
        self.meshes[key] = len(self.glb.meshes)
        self.glb.meshes.append({"name": mesh.m_Name, "primitives": primitives})
        return self.meshes[key]

    def node(self, pid, parent=None, parent_active=True):
        transform = self.bundle.typetree(pid)
        go = self.bundle.typetree(transform["m_GameObject"]["m_PathID"])
        path = "/".join(filter(None, (parent, go["m_Name"]))) if parent is not None else ""
        # Selected prefab roots (e.g. BG423_Dark/Light) can start disabled.
        # BG3001 starts with just the sky enabled. Show its dormant scenery groups.
        scenery = self.name == "bg3001" and parent == "GameObject" and go["m_Name"].startswith("BG3001_")
        active = parent_active and (parent is None or scenery or go["m_IsActive"]
                                    or (self.show and self.show.switched(path)))
        # Timeline can activate light rigs which are off in the prefab.
        if not active and not (self.show and path.startswith("VFX Light")):
            return None
        objects = self.lib.components_of_transform(self.bundle, pid)
        extras = self.show.components(objects, path, active) if self.show else {}
        components = {o.type.name: o for o in objects}
        mesh = None
        if active and "MeshFilter" in components and "MeshRenderer" in components:
            renderer = components["MeshRenderer"].read_typetree()
            if renderer["m_Enabled"]:
                if go["m_Name"].lower() == "sky" and not self.sky:
                    self.skybox(renderer)
                mesh = self.mesh(components["MeshFilter"].read_typetree(), renderer)
        elif active and "SkinnedMeshRenderer" in components and self.bundle.path.parent.parent.name == "scene_battle":
            # Preview animated scenery (trees, etc.) in its mesh bind pose.
            renderer = components["SkinnedMeshRenderer"].read_typetree()
            if renderer["m_Enabled"]:
                mesh = self.mesh(renderer, renderer)
        children = [n for child in transform["m_Children"]
                    if (n := self.node(child["m_PathID"], path, active)) is not None]
        if mesh is None and not children and not extras:
            return None
        if self.show:
            index = len(self.glb.nodes)
            self.show.paths[path] = index
            extras["stageNode"] = index
            if not go["m_IsActive"]:
                extras["inactive"] = True
        trs = local_trs(transform)
        trs["translation"][0] *= -1
        x, y, z, w = trs["rotation"]
        trs["rotation"] = [x, -y, -z, w]
        return self.glb.add_node(name=go["m_Name"], mesh=mesh, children=children or None, extras=extras or None, **trs)

    def export(self, name):
        self.name = name
        self.show = StageShow(self, name) if name in STAGES else None
        root = self.lib.transform_of_gameobject(self.bundle, self.bundle.container[name])
        if root is None:
            raise ValueError(f"{name}: not a scene prefab; check the GameObject names in {self.bundle.rel}")
        node = self.node(root)
        if node is None:
            raise ValueError(f"{name}: no renderable nodes")
        self.glb.add_scene_root(node)
        extra = {"extensionsUsed": ["KHR_materials_unlit", "KHR_texture_transform"]}
        if self.show:
            extra["extras"] = {"show": self.show.finish()}
        if self.sky:
            extra.setdefault("extras", {})["skyFaces"] = self.sky
        return self.glb.to_glb(extra)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("scenes", nargs="*", type=str.lower)
    parser.add_argument("--stages", action="store_true", help="Export all performance stages")
    parser.add_argument("--battles", action="store_true", help="Export all local battle scenes")
    args = parser.parse_args()
    default = not (args.scenes or args.stages or args.battles)
    names = MAIN.copy() if default else []
    if default or args.stages:
        names.extend(STAGES)
    if default or args.battles:
        names.extend(battle_scenes())
    names.extend(args.scenes)
    OUTPUT.mkdir(parents=True, exist_ok=True)
    catalog = OUTPUT.with_name("scenes.index.json")
    entries = json.loads(catalog.read_text(encoding="utf-8")) if catalog.exists() else {}
    for variant in REMOVED_VARIANTS:
        entries.pop(variant, None)
    for name in dict.fromkeys(names):
        if name in REMOVED_VARIANTS:
            parser.error(f"Unsupported stage variant: {name}")
        lib = AssetLibrary()
        for path in sorted((lib.root / "sceneassets").glob("scene_*/*/prefab.bdl")):
            if not name.startswith(path.parent.name):
                continue
            bundle = lib.load(path)
            if name not in bundle.container:
                continue
            data = SceneExporter(lib, bundle).export(name)
            (OUTPUT / f"{name}.glb").write_bytes(data)
            entries[name] = GROUPS[path.parent.parent.name]
            catalog.write_text(json.dumps(entries, ensure_ascii=False, indent=2), encoding="utf-8")
            print(f"{name}: {len(data) / 1048576:.1f} MiB", flush=True)
            break
        else:
            parser.error(f"Unknown scene prefab: {name}")


if __name__ == "__main__":
    main()
