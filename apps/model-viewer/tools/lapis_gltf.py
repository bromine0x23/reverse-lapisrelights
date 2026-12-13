"""Minimal glTF 2.0 / GLB writer used by the Lapis model exporter.

Only the features needed by the viewer are implemented: skinned meshes with
joints/weights, morph targets (blend shapes), embedded PNG textures and plain
node hierarchies.
"""

from __future__ import annotations

import json
import struct
from dataclasses import dataclass

import numpy as np

FLOAT = 5126
UNSIGNED_BYTE = 5121
UNSIGNED_SHORT = 5123
UNSIGNED_INT = 5125

ARRAY_BUFFER = 34962
ELEMENT_ARRAY_BUFFER = 34963

COMPONENTS = {"SCALAR": 1, "VEC2": 2, "VEC3": 3, "VEC4": 4, "MAT4": 16}


@dataclass
class TextureRef:
    index: int
    name: str
    width: int
    height: int


class GLTFBuilder:
    def __init__(self):
        self.bin = bytearray()
        self.buffer_views: list[dict] = []
        self.accessors: list[dict] = []
        self.nodes: list[dict] = []
        self.meshes: list[dict] = []
        self.materials: list[dict] = []
        self.skins: list[dict] = []
        self.images: list[dict] = []
        self.textures: list[dict] = []
        self.samplers: list[dict] = [{"magFilter": 9729, "minFilter": 9987, "wrapS": 10497, "wrapT": 10497}]
        self.scene_nodes: list[int] = []
        self._texture_by_name: dict[str, TextureRef] = {}
        self._material_by_name: dict[str, int] = {}

    # -- low level -------------------------------------------------------
    def _align(self, n: int = 4):
        while len(self.bin) % n:
            self.bin.append(0)

    def add_buffer_view(self, data: bytes, target: int | None = None) -> int:
        self._align(4)
        offset = len(self.bin)
        self.bin.extend(data)
        view = {"buffer": 0, "byteOffset": offset, "byteLength": len(data)}
        if target is not None:
            view["target"] = target
        self.buffer_views.append(view)
        return len(self.buffer_views) - 1

    def add_accessor(
        self,
        values: np.ndarray,
        component_type: int,
        type_name: str,
        *,
        target: int | None = None,
        byte_stride: int | None = None,
        normalized: bool = False,
        min_max: bool = False,
    ) -> int:
        values = np.ascontiguousarray(values)
        view = self.add_buffer_view(values.tobytes(), target)
        accessor = {
            "bufferView": view,
            "componentType": component_type,
            "count": int(values.shape[0]),
            "type": type_name,
        }
        if byte_stride:
            accessor["byteStride"] = byte_stride
        if normalized:
            accessor["normalized"] = True
        if min_max and values.size:
            accessor["min"] = [float(x) for x in values.min(axis=0)]
            accessor["max"] = [float(x) for x in values.max(axis=0)]
        self.accessors.append(accessor)
        return len(self.accessors) - 1

    # -- scene graph -----------------------------------------------------
    def add_node(self, **kwargs) -> int:
        node = {k: v for k, v in kwargs.items() if v is not None}
        self.nodes.append(node)
        return len(self.nodes) - 1

    def set_children(self, node: int, children: list[int]):
        if children:
            self.nodes[node]["children"] = children

    def add_scene_root(self, node: int):
        if node not in self.scene_nodes:
            self.scene_nodes.append(node)

    # -- textures --------------------------------------------------------
    def add_png_texture(self, name: str, png: bytes, width: int, height: int) -> TextureRef:
        existing = self._texture_by_name.get(name)
        if existing:
            return existing
        view = self.add_buffer_view(png)
        self.images.append({"name": name, "bufferView": view, "mimeType": "image/png"})
        self.textures.append({"sampler": 0, "source": len(self.images) - 1, "name": name})
        ref = TextureRef(len(self.textures) - 1, name, width, height)
        self._texture_by_name[name] = ref
        return ref

    # -- materials -------------------------------------------------------
    def add_material(self, material: dict) -> int:
        name = material.get("name")
        if name and name in self._material_by_name:
            return self._material_by_name[name]
        self.materials.append(material)
        index = len(self.materials) - 1
        if name:
            self._material_by_name[name] = index
        return index

    # -- output ----------------------------------------------------------
    def to_glb(self, extra: dict | None = None) -> bytes:
        gltf = {
            "asset": {"version": "2.0"},
            "scene": 0,
            "scenes": [{"nodes": self.scene_nodes}],
            "nodes": self.nodes,
            "buffers": [{"byteLength": len(self.bin)}],
        }
        if self.buffer_views:
            gltf["bufferViews"] = self.buffer_views
        if self.accessors:
            gltf["accessors"] = self.accessors
        if self.meshes:
            gltf["meshes"] = self.meshes
        if self.materials:
            gltf["materials"] = self.materials
        if self.skins:
            gltf["skins"] = self.skins
        if self.images:
            gltf["images"] = self.images
            gltf["textures"] = self.textures
            gltf["samplers"] = self.samplers
        if extra:
            gltf.update(extra)

        json_chunk = json.dumps(gltf, ensure_ascii=False, separators=(",", ":")).encode("utf-8")
        json_chunk += b" " * ((4 - len(json_chunk) % 4) % 4)
        bin_chunk = bytes(self.bin)
        bin_chunk += b"\0" * ((4 - len(bin_chunk) % 4) % 4)

        total = 12 + 8 + len(json_chunk) + (8 + len(bin_chunk) if bin_chunk else 0)
        out = bytearray()
        out += struct.pack("<III", 0x46546C67, 2, total)
        out += struct.pack("<II", len(json_chunk), 0x4E4F534A)
        out += json_chunk
        if bin_chunk:
            out += struct.pack("<II", len(bin_chunk), 0x004E4942)
            out += bin_chunk
        return bytes(out)
