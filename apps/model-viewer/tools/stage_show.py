"""Collect stage emitters, animator clips and music Timeline curves in GLB extras."""

import math
import sqlite3
import struct
import zlib
from functools import lru_cache

from lapis_assets import assets_root


def crc(text):
    return zlib.crc32(text.encode())


PROPERTIES = {crc(k): k for k in (
    "m_IsActive", "m_Enabled", "Intensity", "spotAngle", "Scale",
    "color.r", "color.g", "color.b", "color.a",
    "m_Intensity", "m_Color.r", "m_Color.g", "m_Color.b",
)}
TRANSFORMS = {1: ("position", 3), 2: ("quaternion", 4), 3: ("scale", 3), 4: ("euler", 3)}


@lru_cache(maxsize=1)
def stage_music():
    path = assets_root() / "MasterData/master_data.sqlite3"
    music = {}
    if path.exists():
        db = sqlite3.connect(path.resolve().as_uri() + "?mode=ro", uri=True)
        try:
            for scene, song in db.execute("""
                SELECT DISTINCT s.Resource, t.Path FROM BattleStage b
                JOIN SceneData s ON b.MainSceneId = s.ID
                JOIN TimelineData t ON b.LiveTimeLine = t.ID
                WHERE t.IsLive = 1 ORDER BY t.Path
            """):
                music.setdefault(scene.split("/")[-1].lower(), []).append(song.lower().split("/")[-2])
        finally:
            db.close()
    return music


def channels(clip):
    """Unity 2019 StreamedClip: time, count, then (channel, cubic coefficients)."""
    data = clip["m_MuscleClip"]["m_Clip"]["data"]
    stream = data["m_StreamedClip"]
    curves = [[] for _ in range(stream["curveCount"])]
    words = stream["data"]
    raw = struct.pack(f"<{len(words)}I", *words)
    offset = 0
    while offset < len(raw):
        time, count = struct.unpack_from("<fi", raw, offset)
        offset += 8
        for _ in range(count):
            index, a, b, c, d = struct.unpack_from("<i4f", raw, offset)
            offset += 20
            if time >= 0 and time < 1e30:
                curves[index].append([time, a, b, c, d])
            elif time < 0:
                curves[index].append([0, 0, 0, 0, d])
    dense = data["m_DenseClip"]
    width = dense["m_CurveCount"]
    for i in range(width):
        samples = dense["m_SampleArray"][i::width]
        fps = dense["m_SampleRate"]
        curves.append([[dense["m_BeginTime"] + j / fps, 0, 0, (v2 - v) * fps, v]
                       for j, (v, v2) in enumerate(zip(samples, samples[1:] + samples[-1:]))])
    curves.extend([[[0, 0, 0, 0, v]] for v in data["m_ConstantClip"]["data"]])
    for curve in curves:
        if len(curve) > 1 and curve[1][0] == 0:
            curve.pop(0)
        for key in curve:
            if not all(map(math.isfinite, key[1:4])):
                key[1:4] = [0, 0, 0]
    return curves


def tracks(clip, paths, lights=False, bundle=None):
    curves = channels(clip)
    index = 0
    for binding in clip["m_ClipBindingConstant"]["genericBindings"]:
        attr, kind = binding["attribute"], binding["typeID"]
        prop, size = TRANSFORMS[attr] if kind == 4 and attr in TRANSFORMS else (PROPERTIES.get(attr), 1)
        if kind == 23:
            if attr == crc("m_Enabled"):
                prop = "rendererEnabled"
            elif attr & 0x0fffffff in (crc("_Color") & 0x0fffffff, crc("_TintColor") & 0x0fffffff):
                prop = "tint." + "rgba"[(attr >> 28) & 3]
        values = curves[index:index + size]
        index += size
        target = paths.get(binding["path"])
        if kind == 114 and prop == "m_Enabled" and bundle:
            if bundle.gameobject_name(binding["script"]["m_PathID"]) == "SimpleProjector":
                prop = "projectorEnabled"
        if lights:
            if kind != 108:
                continue
            target = str(binding["path"])
        if target is not None and prop and len(values) == size and all(values):
            yield [target, prop, values]


def particle(d):
    initial, emission, shape = d["InitialModule"], d["EmissionModule"], d["ShapeModule"]
    rate = emission["rateOverTime"]["scalar"]
    bursts = [[v["time"], v["countCurve"]["scalar"]] for v in emission["m_Bursts"]]
    if not emission["enabled"] or not (rate or bursts):
        return None

    def span(field):
        v = initial[field]
        return [v["minScalar"] if v["minMaxState"] == 3 else v["scalar"], v["scalar"]]

    colors = initial["startColor"]
    gradient = d["ColorModule"]["gradient"]["maxGradient"]
    return {
        "duration": d["lengthInSec"], "speed": d["simulationSpeed"], "loop": d["looping"],
        "rate": rate, "bursts": bursts, "limit": initial["maxNumParticles"],
        "life": span("startLifetime"), "size": span("startSize"), "velocity": span("startSpeed"),
        "gravity": initial["gravityModifier"]["scalar"],
        "colors": [[colors[k][c] for c in "rgba"] for k in
                   (["minColor", "maxColor"] if colors["minMaxState"] == 2 else ["maxColor"])],
        "alpha": [[gradient[f"atime{i}"] / 65535, gradient[f"key{i}"]["a"]]
                  for i in range(gradient["m_NumAlphaKeys"])] if d["ColorModule"]["enabled"] else [],
        "shape": shape["type"] if shape["enabled"] else -1,
        "radius": shape["radius"]["value"], "angle": shape["angle"],
        "box": [shape["m_Scale"][k] for k in "xyz"],
        "offset": [-shape["m_Position"]["x"], shape["m_Position"]["y"], shape["m_Position"]["z"]],
    }


class StageShow:
    def __init__(self, exporter, name):
        self.exporter = exporter
        self.lib = exporter.lib
        self.bundle = exporter.bundle
        self.paths = {}
        self.animators = []
        self.props = []
        self.songs = {}
        self.switches = set()
        for song in stage_music().get(name, []):
            path = self.lib.find(f"battle/song/{song}/timeline.bdl")
            if not path:
                continue
            bundle = self.lib.load(path)
            clips = []
            for obj in bundle.objects.values():
                if obj.type.name != "MonoBehaviour":
                    continue
                track = obj.read_typetree()
                if track["m_Name"] not in ("VFX Light Track", "Light Track", "Eff Track", "Eff Light Track"):
                    continue
                clip = self.lib.resolve(bundle, track.get("m_InfiniteClip"))
                if not clip or track.get("m_Muted"):
                    continue
                data = clip.read_typetree()
                clips.append((track["m_Name"], data))
                if track["m_Name"].startswith("Eff"):
                    self.switches.update(b["path"] for b in data["m_ClipBindingConstant"]["genericBindings"]
                                         if b["typeID"] == 1)
            self.songs[song] = (bundle, clips)

    def switched(self, path):
        root, _, relative = path.partition("/")
        return root.startswith(("FX_", "Eff_")) and crc(relative) in self.switches

    def components(self, components, path, active):
        extras = {}
        if path == "FX_BG304/Naraku":
            extras["lift"] = True
        for obj in components:
            if obj.type.name == "MonoBehaviour":
                d = obj.read_typetree()
                if "coneRadiusStart" in d:
                    extras["beam"] = {k: d[k] for k in (
                        "color", "Intensity", "spotAngle", "coneRadiusStart", "fadeStart", "fadeEnd",
                        "alphaInside", "alphaOutside", "m_Enabled", "noiseIntensity", "noiseEnabled")}
                if "VolumBeam" in d:
                    extras["projector"] = d["Scale"]
            elif obj.type.name == "Animator" and active:
                d = obj.read_typetree()
                if d["m_Enabled"] and d["m_Controller"]["m_PathID"]:
                    self.animators.append((path, d["m_Controller"]))
        by_type = {o.type.name: o for o in components}
        if active and "ParticleSystem" in by_type and "ParticleSystemRenderer" in by_type:
            renderer = by_type["ParticleSystemRenderer"].read_typetree()
            emitter = particle(by_type["ParticleSystem"].read_typetree())
            if emitter and renderer["m_Enabled"]:
                for ptr in renderer["m_Materials"]:
                    source, mat = self.lib.resolve_ref(self.bundle, ptr)
                    if not mat:
                        continue
                    props = mat.read_typetree()["m_SavedProperties"]
                    main = dict(props["m_TexEnvs"]).get("_MainTex", {})
                    emitter["texture"] = self.exporter.texture(source, main)
                    break
                extras["emitter"] = emitter
        return extras

    def relative_paths(self, root):
        return {crc(path[len(root) + 1:]): index for path, index in self.paths.items()
                if path == root or path.startswith(root + "/")}

    def finish(self):
        for root, ptr in self.animators:
            source, ctrl = self.lib.resolve_ref(self.bundle, ptr)
            if ctrl is None:
                continue
            for ref in ctrl.read_typetree().get("m_AnimationClips", []):
                clip = self.lib.resolve(source, ref)
                if not clip:
                    continue
                d = clip.read_typetree()
                bound = list(tracks(d, self.relative_paths(root)))
                if bound:
                    self.props.append({"name": d["m_Name"], "duration": d["m_MuscleClip"]["m_StopTime"],
                                       "tracks": bound})
                    break
        vfx = self.relative_paths("VFX Light")
        effects = {crc(path.partition("/")[2]): index for path, index in self.paths.items()
                   if path.startswith(("FX_", "Eff_")) and "/" in path}
        shows = []
        for song, (bundle, clips) in self.songs.items():
            show = {"name": song, "duration": 0, "tracks": []}
            for label, data in clips:
                show["duration"] = max(show["duration"], data["m_MuscleClip"]["m_StopTime"])
                paths = effects if label.startswith("Eff") else vfx
                for track in tracks(data, paths, label == "Light Track", bundle):
                    index, prop, _ = track
                    if label.startswith("Eff") and prop in ("position", "scale", "quaternion", "euler"):
                        self.exporter.glb.nodes[index]["extras"]["prop"] = True
                    show["tracks"].append(track)
            if show["tracks"]:
                shows.append(show)
        return {"shows": shows, "props": self.props}
