import * as THREE from 'three';

// Baked clips are produced by tools/unity-baker (Unity 2019.4, Skl_Std avatar).
// Layout is documented in README.md ("动作烘焙"): 28-byte header followed by
// int16 quaternions for every bone and float32 root positions.
const HEADER_BYTES = 28;
const MAGIC = 0x4e41504c; // 'LPAN'

export const CATEGORY_LABELS = {
  other: '通用',
  favor: '互动',
  favor_like: '好感',
  favor_theme_scene: '场景',
  weapon: '武器持握',
  battle: '战斗',
  battle_session: '战斗演出',
  story: '剧情',
  dance: '舞蹈',
};

function decodeClip(buffer, entry, boneCount) {
  if (buffer.byteLength < HEADER_BYTES) throw new Error(`clip truncated: ${entry.file}`);
  const view = new DataView(buffer);
  if (view.getUint32(0, true) !== MAGIC) throw new Error(`bad clip header: ${entry.file}`);
  const version = view.getUint32(4, true);
  if (version !== 1) throw new Error(`unsupported clip version ${version}: ${entry.file}`);
  const frames = view.getUint32(8, true);
  const bones = view.getUint32(12, true);
  const posCount = view.getUint32(16, true);
  const length = view.getFloat32(20, true);
  const fps = view.getUint32(24, true);
  if (bones !== boneCount) throw new Error(`bone count mismatch: ${entry.file}`);
  const quatBytes = frames * bones * 4 * 2;
  const posBytes = frames * posCount * 3 * 4;
  if (buffer.byteLength < HEADER_BYTES + quatBytes + posBytes) {
    throw new Error(`clip data truncated: ${entry.file}`);
  }
  return {
    entry,
    frames,
    bones,
    posCount,
    length,
    fps,
    quats: new Int16Array(buffer, HEADER_BYTES, frames * bones * 4),
    pos: posCount
      ? new Float32Array(buffer, HEADER_BYTES + quatBytes, frames * posCount * 3)
      : null,
  };
}

export class AnimationLibrary {
  constructor(base = 'models/animations') {
    this.base = base;
    this.index = null;
    this.bones = null;
    this.boneIndex = null;
    this.groups = null;
    this.categories = null;
    this.cache = new Map();
    this._loading = null;
  }

  load() {
    if (!this._loading) {
      this._loading = this._load().catch((error) => {
        this._loading = null;
        throw error;
      });
    }
    return this._loading;
  }

  async _load() {
    const response = await fetch(`${this.base}/index.json`);
    if (!response.ok) throw new Error(`animations: ${response.status}`);
    const index = await response.json();
    this.index = index;
    this.bones = index.bones.map((name) => name.toLowerCase());
    this.boneIndex = new Map(this.bones.map((name, i) => [name, i]));
    this.groups = new Map();
    this.categories = [];
    for (const entry of index.clips) {
      if (!this.groups.has(entry.category)) {
        this.groups.set(entry.category, []);
        this.categories.push(entry.category);
      }
      this.groups.get(entry.category).push(entry);
    }
    return this;
  }

  clipBones(entry) {
    if (entry?.bones && entry.bones.length) {
      if (!entry._bonesLower) {
        entry._bonesLower = entry.bones.map((name) => name.toLowerCase());
      }
      return entry._bonesLower;
    }
    return this.bones;
  }

  async clip(entry) {
    if (this.cache.has(entry.file)) return this.cache.get(entry.file);
    const boneCount = this.clipBones(entry).length;
    const promise = fetch(`${this.base}/${entry.file}`)
      .then((response) => {
        if (!response.ok) throw new Error(`clip: ${response.status}`);
        return response.arrayBuffer();
      })
      .then((buffer) => decodeClip(buffer, entry, boneCount));
    this.cache.set(entry.file, promise);
    try {
      return await promise;
    } catch (error) {
      this.cache.delete(entry.file);
      throw error;
    }
  }

  /** Sample a clip into a pose (bone order matches `clipBones(entry)`). */
  async pose(entry, time = 0) {
    const clip = await this.clip(entry);
    const bones = this.clipBones(entry);
    const count = bones.length;
    const quats = bones.map(() => new THREE.Quaternion());
    const last = clip.frames - 1;
    const x = Math.max(0, Math.min(last, time * clip.fps));
    const i0 = Math.floor(x);
    const i1 = Math.min(last, i0 + 1);
    const frac = x - i0;
    const data = clip.quats;
    const inv = 1 / 32767;
    for (let i = 0; i < count; i++) {
      const a = i0 * count * 4 + i * 4;
      const qa = _quatA.set(data[a] * inv, data[a + 1] * inv, data[a + 2] * inv, data[a + 3] * inv);
      const target = quats[i];
      if (frac <= 0 || i1 === i0) {
        target.copy(qa);
      } else {
        const b = i1 * count * 4 + i * 4;
        const qb = _quatB.set(data[b] * inv, data[b + 1] * inv, data[b + 2] * inv, data[b + 3] * inv);
        target.slerpQuaternions(qa, qb, frac);
      }
    }
    let rootPos = null;
    const slot = clip.entry.pos
      ? clip.entry.pos.findIndex((name) => name.toLowerCase() === 'bip001')
      : -1;
    if (clip.pos && slot >= 0) {
      const stride = clip.posCount * 3;
      const p0 = i0 * stride + slot * 3;
      const p1 = i1 * stride + slot * 3;
      rootPos = new THREE.Vector3(
        clip.pos[p0] + (clip.pos[p1] - clip.pos[p0]) * frac,
        clip.pos[p0 + 1] + (clip.pos[p1 + 1] - clip.pos[p0 + 1]) * frac,
        clip.pos[p0 + 2] + (clip.pos[p1 + 2] - clip.pos[p0 + 2]) * frac
      );
    }
    return { quats, rootPos };
  }
}

export class AnimationPlayer {
  constructor() {
    this.library = null;
    this.model = null;
    this.entry = null;
    this.clip = null;
    this.time = 0;
    this.playing = false;
    this.loop = true;
    this.speed = 1;
    this.fadeDuration = 0.22;
    this.fadeFrom = null;
    this.fadeTime = 0;
    this.onTime = null;
    this._token = 0;
    this._bones = null;
    this._quats = [];
    this._posEntries = [];
    this._posMap = new Map();
  }

  get length() {
    return this.clip ? this.clip.length : 0;
  }

  attach(model) {
    this.model = model;
    this.fadeFrom = null;
    this.fadeTime = 0;
    if (!model) return;
    if (this.library) model.setAnimationBones(this._bones || this.library.bones);
    if (this.clip) this.update(0);
    else model.applyAnimationPose(null, null, null, 1);
  }

  setLibrary(library) {
    this.library = library;
    if (library && this.model) this.model.setAnimationBones(this._bones || library.bones);
  }

  async play(entry) {
    if (!this.model || !this.library || !entry) return;
    const token = ++this._token;
    const clip = await this.library.clip(entry);
    if (token !== this._token) return;
    const bones = this.library.clipBones(entry);
    this._bones = bones;
    this.model.setAnimationBones(bones);
    this.entry = entry;
    this.clip = clip;
    this.time = 0;
    this.playing = true;
    this.loop = !entry.oneshot;
    this.fadeFrom = this.model.capturePose();
    this.fadeTime = 0;
    const boneIndex = new Map(bones.map((name, i) => [name, i]));
    this._posEntries = [];
    this._posMap = new Map();
    if (clip.pos && clip.entry.pos) {
      for (let slot = 0; slot < clip.entry.pos.length; slot++) {
        const idx = boneIndex.get(clip.entry.pos[slot].toLowerCase());
        if (idx !== undefined) {
          const vec = new THREE.Vector3();
          this._posEntries.push({ slot, idx, vec });
          this._posMap.set(idx, vec);
        }
      }
    }
    if (this._quats.length !== bones.length) {
      this._quats = bones.map(() => new THREE.Quaternion());
    }
    this.update(0);
    if (this.onTime) this.onTime(this.time, this.length, this.playing);
  }

  stop(immediate = false) {
    this._token++;
    this.entry = null;
    this.clip = null;
    this.time = 0;
    this.playing = false;
    this._posEntries = [];
    this._posMap.clear();
    if (this.model && !immediate) {
      this.fadeFrom = this.model.capturePose();
      this.fadeTime = 0;
    } else {
      this.fadeFrom = null;
      this.fadeTime = 0;
      this._bones = this.library?.bones || null;
      if (this.model && this._bones) {
        this.model.setAnimationBones(this._bones);
        this.model.applyAnimationPose(null, null, null, 1);
      }
    }
    if (this.onTime) this.onTime(0, 0, false);
  }

  /** Re-apply the model's base pose when no clip is active. */
  refreshBase() {
    if (this.clip || !this.model) return;
    this.model.applyAnimationPose(null, null, null, 1);
  }

  seek(time) {
    if (!this.clip) return;
    this.time = Math.max(0, Math.min(this.clip.length, time));
    // a scrub should jump to the target frame instead of blending from the
    // pose captured when the clip started
    this.fadeFrom = null;
    this.fadeTime = 0;
    this.update(0);
    if (this.onTime) this.onTime(this.time, this.length, this.playing);
  }

  _sample(time) {
    const clip = this.clip;
    const count = this._bones ? this._bones.length : this.library.bones.length;
    const last = clip.frames - 1;
    const x = Math.max(0, Math.min(last, time * clip.fps));
    const i0 = Math.floor(x);
    const i1 = Math.min(last, i0 + 1);
    const frac = x - i0;
    const data = clip.quats;
    const inv = 1 / 32767;
    const base0 = i0 * count * 4;
    const base1 = i1 * count * 4;
    for (let i = 0; i < count; i++) {
      const a = base0 + i * 4;
      const qa = _quatA.set(data[a] * inv, data[a + 1] * inv, data[a + 2] * inv, data[a + 3] * inv);
      const target = this._quats[i];
      if (frac <= 0 || i1 === i0) {
        target.copy(qa);
      } else {
        const b = base1 + i * 4;
        const qb = _quatB.set(data[b] * inv, data[b + 1] * inv, data[b + 2] * inv, data[b + 3] * inv);
        target.slerpQuaternions(qa, qb, frac);
      }
    }
    if (clip.pos && this._posEntries.length) {
      const stride = clip.posCount * 3;
      const frame0 = i0 * stride;
      const frame1 = i1 * stride;
      for (let k = 0; k < this._posEntries.length; k++) {
        const item = this._posEntries[k];
        const p0 = frame0 + item.slot * 3;
        const p1 = frame1 + item.slot * 3;
        item.vec.set(
          clip.pos[p0] + (clip.pos[p1] - clip.pos[p0]) * frac,
          clip.pos[p0 + 1] + (clip.pos[p1 + 1] - clip.pos[p0 + 1]) * frac,
          clip.pos[p0 + 2] + (clip.pos[p1 + 2] - clip.pos[p0 + 2]) * frac
        );
      }
    }
  }

  update(dt) {
    const model = this.model;
    if (!model) return;
    if (this.clip) {
      if (this.playing) this.time += dt * this.speed;
      let t = this.time;
      if (this.loop) {
        if (t >= this.clip.length) {
          t = this.clip.length > 0 ? t % this.clip.length : 0;
        }
      } else if (t >= this.clip.length) {
        t = this.clip.length;
        this.time = t;
        this.playing = false;
      }
      this._sample(t);
      let fadeT = 1;
      if (this.fadeFrom) {
        this.fadeTime += dt;
        fadeT = this.fadeTime / this.fadeDuration;
        if (fadeT >= 1) {
          fadeT = 1;
          this.fadeFrom = null;
        }
      }
      const posMap = this._posMap.size ? this._posMap : null;
      model.applyAnimationPose(this._quats, posMap, this.fadeFrom, fadeT);
      if (this.onTime) this.onTime(this.time, this.clip.length, this.playing);
    } else if (this.fadeFrom) {
      this.fadeTime += dt;
      let fadeT = this.fadeTime / this.fadeDuration;
      if (fadeT >= 1) fadeT = 1;
      model.applyAnimationPose(null, null, this.fadeFrom, fadeT);
      if (fadeT >= 1) {
        this.fadeFrom = null;
        this._bones = this.library?.bones || null;
        if (this._bones) model.setAnimationBones(this._bones);
        model.applyAnimationPose(null, null, null, 1);
      }
    }
  }
}

const _quatA = new THREE.Quaternion();
const _quatB = new THREE.Quaternion();
