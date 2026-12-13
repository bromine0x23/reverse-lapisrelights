import * as THREE from 'three';

// Matches `Physical.RuntimeOpt.SpringColliderID` (Assembly-CSharp.dll, 1.5.0).
const COLLIDER_ID_BY_NAME = new Map([
  ['hips', 1],
  ['spine', 2],
  ['leftupleg', 3],
  ['leftleg', 4],
  ['leftfoot', 5],
  ['rightupleg', 6],
  ['rightleg', 7],
  ['rightfoot', 8],
  ['leftshoulder', 9],
  ['leftarm', 10],
  ['leftforearm', 11],
  ['lefthand', 12],
  ['neck', 13],
  ['head_end', 14],
  ['rightshoulder', 15],
  ['rightarm', 16],
  ['rightforearm', 17],
  ['righthand', 18],
  ['spine1', 19],
  ['bip001_pelvis', 20],
  ['bip001_spine', 21],
  ['bip001_l_thigh', 22],
  ['bip001_l_calf', 23],
  ['bip001_l_foot', 24],
  ['bip001_r_thigh', 25],
  ['bip001_r_calf', 26],
  ['bip001_r_foot', 27],
  ['bip001_l_clavicle', 28],
  ['bip001_l_upperarm', 29],
  ['bip001_l_forearm', 30],
  ['bip001_l_hand', 31],
  ['bip001_neck', 32],
  ['head_point', 33],
  ['bip001_r_clavicle', 34],
  ['bip001_r_upperarm', 35],
  ['bip001_r_forearm', 36],
  ['bip001_r_hand', 37],
  ['bip001_spine1', 38],
]);

// `SpringManager.SB_TARGET_FR = 30`
const SB_TARGET_FR = 30;
const DEG2RAD = Math.PI / 180;
const TWO_PI = Math.PI * 2;

function nodeDepth(obj, stopAt) {
  let d = 0;
  let cur = obj;
  while (cur && cur !== stopAt) {
    d++;
    cur = cur.parent;
  }
  return d;
}

function wrapDeltaAngle(angle, base) {
  let d = (angle - base) % TWO_PI;
  if (d > Math.PI) d -= TWO_PI;
  if (d < -Math.PI) d += TWO_PI;
  return d;
}

/**
 * Runtime Verlet SpringBone solver mirroring `SpringBoneJob` (Lapis Re:Lights 1.5.0).
 * Reads `part.descriptor.spring` from all loaded parts of a `CharacterModel`,
 * resolves cross-part colliders against the reference skeleton, and solves
 * hair / skirt / ribbon / breast chains in world space.
 */
export class SpringSystem {
  constructor() {
    this.model = null;
    this.enabled = true;
    this.windStrength = 0.0; // 0..1 UI slider
    this.windAzimuth = 25;   // degrees
    this.bones = [];
    this.colliders = [];
    this._time = 0;
    this._needsReset = true;
    this._prevRootPos = new THREE.Vector3();
    this._hasPrevRoot = false;
  }

  setEnabled(enabled) {
    const next = !!enabled;
    if (this.enabled === next) return;
    this.enabled = next;
    if (!next) {
      this.restoreRestPose();
    } else {
      this._needsReset = true;
    }
  }

  setWind(strength, azimuthDeg = this.windAzimuth) {
    this.windStrength = Math.max(0, Math.min(1, Number(strength) || 0));
    this.windAzimuth = Number(azimuthDeg) || 0;
  }

  attach(model) {
    if (this.model && this.model !== model) {
      this.restoreRestPose();
    }
    this.model = model || null;
    this.rebuild();
  }

  restoreRestPose() {
    for (const b of this.bones) {
      b.node.quaternion.copy(b.baseLocalQ);
    }
  }

  reset() {
    this._needsReset = true;
    this._hasPrevRoot = false;
  }

  /** Rebuild spring bone chains and colliders from currently loaded parts. */
  rebuild() {
    this.restoreRestPose();
    this.bones = [];
    this.colliders = [];
    this._needsReset = true;
    this._hasPrevRoot = false;
    const model = this.model;
    if (!model || !model.parts || !model.parts.size) return;

    // Index bone nodes per part and build a reference lookup (prefer Body)
    const partNodes = new Map();
    const refLookup = new Map();
    const bodyPart = model.parts.get('Body');
    const orderedParts = bodyPart
      ? [bodyPart, ...[...model.parts.values()].filter((p) => p !== bodyPart)]
      : [...model.parts.values()];

    for (const part of orderedParts) {
      const map = new Map();
      part.root.traverse((obj) => {
        if (obj.isMesh || !obj.name) return;
        const lower = obj.name.toLowerCase();
        if (!map.has(lower)) map.set(lower, obj);
        if (!refLookup.has(lower)) refLookup.set(lower, obj);
      });
      partNodes.set(part, map);
    }

    // 1. Collect colliders from all parts (deduplicated by node+radius+sibling)
    const colliderList = [];
    const colliderByNode = new Map();
    for (const part of orderedParts) {
      const sp = part.descriptor?.spring;
      if (!sp?.colliders?.length) continue;
      const ownMap = partNodes.get(part);
      for (const c of sp.colliders) {
        const lower = c.node.toLowerCase();
        // Prefer Body reference skeleton for torso/legs, fall back to own part (e.g. Head_End)
        const node = refLookup.get(lower) || ownMap.get(lower);
        if (!node) continue;
        const id = COLLIDER_ID_BY_NAME.get(lower) || 0;
        const offset = c.offset
          ? new THREE.Vector3(c.offset[0], c.offset[1], c.offset[2])
          : new THREE.Vector3();
        const entry = {
          id,
          nameLower: lower,
          node,
          radius: c.radius || 0.05,
          offset,
          siblingName: c.sibling ? c.sibling.toLowerCase() : '',
          siblingIndex: -1,
          siblingNode: null,
          siblingRadius: c.radius || 0.05,
          center: new THREE.Vector3(),
          end: new THREE.Vector3(),
          worldRadius: c.radius || 0.05,
          worldSiblingRadius: c.radius || 0.05,
        };
        const idx = colliderList.length;
        colliderList.push(entry);
        if (!colliderByNode.has(lower)) colliderByNode.set(lower, idx);
      }
    }

    // Resolve capsule collider siblings
    for (const c of colliderList) {
      if (!c.siblingName) continue;
      const sibIdx = colliderByNode.get(c.siblingName);
      if (sibIdx !== undefined && sibIdx >= 0) {
        c.siblingIndex = sibIdx;
        c.siblingRadius = colliderList[sibIdx].radius;
      } else {
        const sibNode = refLookup.get(c.siblingName);
        if (sibNode) {
          c.siblingNode = sibNode;
          c.siblingRadius = c.radius;
        }
      }
    }
    this.colliders = colliderList;

    // 2. Collect spring bones per part
    const rawBones = [];
    for (const part of orderedParts) {
      const sp = part.descriptor?.spring;
      if (!sp?.bones?.length) continue;
      const ownMap = partNodes.get(part);
      const partBoneIndex = new Map();
      const startIdx = rawBones.length;

      for (const b of sp.bones) {
        const lower = b.node.toLowerCase();
        const childLower = b.child.toLowerCase();
        const node = ownMap.get(lower);
        const child = ownMap.get(childLower);
        if (!node || !child || !node.parent) continue;

        // Snapshot true bind-pose local quaternion once
        if (!node.userData.__springRestQ) {
          node.userData.__springRestQ = (node.userData.__restQ || node.quaternion).clone();
        }
        const baseLocalQ = node.userData.__springRestQ.clone();
        const baseLocalEuler = new THREE.Euler().setFromQuaternion(baseLocalQ, 'YXZ');

        const axis = new THREE.Vector3(b.axis[0], b.axis[1], b.axis[2]);
        if (axis.lengthSq() < 1e-8) axis.set(-1, 0, 0);
        else axis.normalize();

        const localLen = child.position.length();
        if (localLen < 1e-5) continue;

        const isHair = lower.includes('hair');
        const colliderSet = b.colliders && b.colliders.length ? new Set(b.colliders) : null;
        const limitLow = b.limitLow
          ? [b.limitLow[0] * DEG2RAD, b.limitLow[1] * DEG2RAD, b.limitLow[2] * DEG2RAD]
          : null;
        const limitHigh = b.limitHigh
          ? [b.limitHigh[0] * DEG2RAD, b.limitHigh[1] * DEG2RAD, b.limitHigh[2] * DEG2RAD]
          : null;

        const entry = {
          part,
          nameLower: lower,
          node,
          child,
          depth: nodeDepth(node, part.root),
          baseLocalQ,
          baseLocalEuler,
          axis,
          localLength: localLen,
          radius: b.radius || 0.01,
          stiffness: b.stiffness ?? 0.05,
          drag: b.drag ?? 0.4,
          externalForce: new THREE.Vector3(b.force[0], b.force[1], b.force[2]),
          isHair,
          colliderSet,
          limitLow,
          limitHigh,
          siblingName: b.sibling ? b.sibling.toLowerCase() : '',
          siblingIndex: -1,
          phase: (rawBones.length * 1.6180339) % TWO_PI,
          currTip: new THREE.Vector3(),
          prevTip: new THREE.Vector3(),
          worldPos: new THREE.Vector3(),
          worldLength: localLen,
        };
        partBoneIndex.set(lower, rawBones.length);
        rawBones.push(entry);
      }

      // Link sibling indices within this part
      for (let i = startIdx; i < rawBones.length; i++) {
        const entry = rawBones[i];
        if (entry.siblingName && partBoneIndex.has(entry.siblingName)) {
          entry.siblingIndex = partBoneIndex.get(entry.siblingName);
        }
      }
    }

    // Topological sort (parent before child) while preserving sibling index links
    const order = rawBones.map((_, i) => i).sort((a, b) => rawBones[a].depth - rawBones[b].depth);
    const remap = new Int32Array(rawBones.length);
    const sorted = new Array(rawBones.length);
    for (let i = 0; i < order.length; i++) {
      remap[order[i]] = i;
      sorted[i] = rawBones[order[i]];
    }
    for (const entry of sorted) {
      if (entry.siblingIndex >= 0) entry.siblingIndex = remap[entry.siblingIndex];
    }
    this.bones = sorted;
  }

  _updateColliders() {
    for (const c of this.colliders) {
      const m = c.node.matrixWorld;
      const sx = _vScale.setFromMatrixColumn(m, 0).length() || 1;
      c.worldRadius = c.radius * sx;
      c.center.copy(c.offset).applyMatrix4(m);
      if (c.siblingIndex >= 0) {
        const sib = this.colliders[c.siblingIndex];
        const sm = sib.node.matrixWorld;
        const ssx = _vScale.setFromMatrixColumn(sm, 0).length() || 1;
        c.worldSiblingRadius = sib.radius * ssx;
        c.end.copy(sib.offset).applyMatrix4(sm);
      } else if (c.siblingNode) {
        c.worldSiblingRadius = c.worldRadius;
        c.end.setFromMatrixPosition(c.siblingNode.matrixWorld);
      }
    }
  }

  _resetTips() {
    const model = this.model;
    if (!model) return;
    const rootObj = model.root.parent || model.root;
    rootObj.updateMatrixWorld(true);
    for (const b of this.bones) {
      b.node.quaternion.copy(b.baseLocalQ);
    }
    rootObj.updateMatrixWorld(true);
    for (const b of this.bones) {
      const pos = _vPos.setFromMatrixPosition(b.node.matrixWorld);
      const childPos = _vChild.setFromMatrixPosition(b.child.matrixWorld);
      b.worldPos.copy(pos);
      b.worldLength = Math.max(pos.distanceTo(childPos), 1e-4);
      b.currTip.copy(childPos);
      b.prevTip.copy(childPos);
    }
    this._updateColliders();
    // Gentle settle passes so hair/skirt rest cleanly outside colliders
    for (let k = 0; k < 12; k++) {
      this._step(0.5, _vZero);
    }
    this._needsReset = false;
  }

  update(dt) {
    const model = this.model;
    if (!this.enabled || !model || !this.bones.length) return;

    // Ensure world matrices reflect turntable pivot, latest animation & anchored roots
    (model.root.parent || model.root).updateMatrixWorld(true);

    // Detect teleport / large root jump
    const rootPos = _vRoot.setFromMatrixPosition(model.root.matrixWorld);
    if (this._hasPrevRoot && rootPos.distanceToSquared(this._prevRootPos) > 1.0) {
      this._needsReset = true;
    }
    this._prevRootPos.copy(rootPos);
    this._hasPrevRoot = true;

    if (this._needsReset) {
      this._resetTips();
      return;
    }

    const clampedDt = Math.max(0, Math.min(dt, 0.05));
    if (clampedDt <= 1e-6) return;
    this._time += clampedDt;

    // Compute gentle gusting wind vector in world space
    const windBase = _vWind.set(0, 0, 0);
    if (this.windStrength > 1e-4) {
      const az = this.windAzimuth * DEG2RAD;
      const amp = this.windStrength * 0.012;
      windBase.set(Math.sin(az) * amp, 0.001 * this.windStrength, Math.cos(az) * amp);
    }

    this._updateColliders();

    const substeps = clampedDt > 0.025 ? 2 : 1;
    const td = (clampedDt / substeps) * SB_TARGET_FR;
    for (let s = 0; s < substeps; s++) {
      this._step(td, windBase);
    }
  }

  _step(td, windBase) {
    const bones = this.bones;
    const colliders = this.colliders;
    const hasWind = windBase.lengthSq() > 1e-12;
    const t = this._time;

    for (let i = 0; i < bones.length; i++) {
      const b = bones[i];
      const parent = b.node.parent;
      if (!parent) continue;

      // Decompose parent world transform (parent matrixWorld is already up-to-date due to topological sort)
      parent.matrixWorld.decompose(_vParentPos, _qParent, _vParentScale);
      const scale = (Math.abs(_vParentScale.x) + Math.abs(_vParentScale.y) + Math.abs(_vParentScale.z)) / 3 || 1;

      // Current bone world position & rest world rotation
      const pos = _vPos.copy(b.node.position).multiply(_vParentScale).applyQuaternion(_qParent).add(_vParentPos);
      b.worldPos.copy(pos);
      const baseWorldQ = _qBase.copy(_qParent).multiply(b.baseLocalQ);
      const boneLen = Math.max(b.localLength * scale, 1e-4);
      b.worldLength = boneLen;

      // Verlet integration (SpringBoneJob.cs lines 42-48)
      const prev = _vPrev.copy(b.prevTip);
      const tip = _vTip.copy(b.currTip);
      b.prevTip.copy(tip);

      // force = (baseWorldQ * axis * stiffness + externalForce + wind) * td + (prev - tip) * drag
      const aimDir = _vAim.copy(b.axis).applyQuaternion(baseWorldQ).normalize();
      const force = _vForce.copy(aimDir).multiplyScalar(b.stiffness).add(b.externalForce);
      if (hasWind) {
        const gust = 0.65 + 0.35 * Math.sin(t * 2.7 + b.phase) * Math.cos(t * 1.3 + b.phase * 0.7);
        force.addScaledVector(windBase, gust);
      }
      force.multiplyScalar(td);
      force.addScaledVector(_vTmp.copy(prev).sub(tip), b.drag);

      // tip = 2 * tip - prev + force
      tip.multiplyScalar(2).sub(prev).add(force);

      // Enforce bone length
      _vDir.copy(tip).sub(pos);
      const dist = _vDir.length();
      if (dist > 1e-6) {
        tip.copy(pos).addScaledVector(_vDir, boneLen / dist);
      } else {
        tip.copy(pos).addScaledVector(aimDir, boneLen);
      }

      // Collider push-out (sphere & tapered capsule)
      if (b.colliderSet && colliders.length) {
        const bRadius = b.radius * scale;
        for (let j = 0; j < colliders.length; j++) {
          const c = colliders[j];
          if (!b.colliderSet.has(c.id)) continue;

          let centerX = c.center.x;
          let centerY = c.center.y;
          let centerZ = c.center.z;
          let cRadius = c.worldRadius;

          if (c.siblingIndex >= 0 || c.siblingNode) {
            // Closest point on capsule segment [c.center, c.end]
            const ax = c.end.x - c.center.x;
            const ay = c.end.y - c.center.y;
            const az = c.end.z - c.center.z;
            const segLenSq = ax * ax + ay * ay + az * az;
            let ratio = 0;
            if (segLenSq > 1e-8) {
              ratio = ((tip.x - c.center.x) * ax + (tip.y - c.center.y) * ay + (tip.z - c.center.z) * az) / segLenSq;
              ratio = ratio < 0 ? 0 : ratio > 1 ? 1 : ratio;
            }
            centerX += ax * ratio;
            centerY += ay * ratio;
            centerZ += az * ratio;
            cRadius = c.worldRadius + (c.worldSiblingRadius - c.worldRadius) * ratio;
          }

          const sum = bRadius + cRadius;
          const dx = tip.x - centerX;
          const dy = tip.y - centerY;
          const dz = tip.z - centerZ;
          const dSq = dx * dx + dy * dy + dz * dz;
          if (dSq >= sum * sum) continue;

          const d = Math.sqrt(dSq);
          if (d > 1e-6) {
            const inv = sum / d;
            tip.set(centerX + dx * inv, centerY + dy * inv, centerZ + dz * inv);
          } else {
            tip.set(centerX, centerY + sum, centerZ);
          }

          // Re-project to bone length
          _vDir.copy(tip).sub(pos);
          const nd = _vDir.length();
          if (nd > 1e-6) {
            tip.copy(pos).addScaledVector(_vDir, boneLen / nd);
          }
        }
      }

      // Convert new tip direction into bone rotation
      _vDir.copy(tip).sub(pos);
      if (_vDir.lengthSq() > 1e-10) {
        _vDir.normalize();
        _qDelta.setFromUnitVectors(aimDir, _vDir);
        _qNewWorld.copy(_qDelta).multiply(baseWorldQ);
      } else {
        _qNewWorld.copy(baseWorldQ);
      }

      // Compute local quaternion
      _qLocal.copy(_qParent).invert().multiply(_qNewWorld);

      // Apply hair Euler rotation limits relative to baseLocalEuler
      if (b.isHair && b.limitLow && b.limitHigh) {
        _euler.setFromQuaternion(_qLocal, 'YXZ');
        const baseE = b.baseLocalEuler;
        let dx = wrapDeltaAngle(_euler.x, baseE.x);
        let dy = wrapDeltaAngle(_euler.y, baseE.y);
        let dz = wrapDeltaAngle(_euler.z, baseE.z);
        const cx = Math.max(b.limitLow[0], Math.min(b.limitHigh[0], dx));
        const cy = Math.max(b.limitLow[1], Math.min(b.limitHigh[1], dy));
        const cz = Math.max(b.limitLow[2], Math.min(b.limitHigh[2], dz));
        if (cx !== dx || cy !== dy || cz !== dz) {
          _euler.set(baseE.x + cx, baseE.y + cy, baseE.z + cz, 'YXZ');
          _qLocal.setFromEuler(_euler);
          _qNewWorld.copy(_qParent).multiply(_qLocal);
          _vDir.copy(b.axis).applyQuaternion(_qNewWorld).normalize();
          tip.copy(pos).addScaledVector(_vDir, boneLen);
        }
      }

      b.currTip.copy(tip);
      b.node.quaternion.copy(_qLocal);
      b.node.updateMatrix();
      b.node.matrixWorld.multiplyMatrices(parent.matrixWorld, b.node.matrix);
    }
  }
}

// Reusable scratch math objects (zero per-frame GC)
const _vZero = new THREE.Vector3();
const _vRoot = new THREE.Vector3();
const _vWind = new THREE.Vector3();
const _vScale = new THREE.Vector3();
const _vPos = new THREE.Vector3();
const _vChild = new THREE.Vector3();
const _vParentPos = new THREE.Vector3();
const _vParentScale = new THREE.Vector3();
const _vPrev = new THREE.Vector3();
const _vTip = new THREE.Vector3();
const _vAim = new THREE.Vector3();
const _vForce = new THREE.Vector3();
const _vDir = new THREE.Vector3();
const _vTmp = new THREE.Vector3();
const _qParent = new THREE.Quaternion();
const _qBase = new THREE.Quaternion();
const _qDelta = new THREE.Quaternion();
const _qNewWorld = new THREE.Quaternion();
const _qLocal = new THREE.Quaternion();
const _euler = new THREE.Euler(0, 0, 0, 'YXZ');
