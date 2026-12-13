import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { vertexShader, fragmentShader, outlineVertexShader, outlineFragmentShader } from './shaders.js';

const loader = new GLTFLoader();

// Clip-space depth nudge (in NDC units) that keeps the inverted-hull outline
// behind the surface at exactly coincident double-sided cloth sheets.
const OUTLINE_DEPTH_BIAS = 0.0008;

// scratch objects for the per-frame animation pose (no allocations)
const _poseQuat = new THREE.Quaternion();
const _posePos = new THREE.Vector3();
const _anchorRootInv = new THREE.Matrix4();
const _anchorDelta = new THREE.Matrix4();

export const lightState = {
  direction: new THREE.Vector3(-0.45, 0.6, 0.65).normalize(),
  color: new THREE.Color(1.0, 1.0, 1.0),
  ambient: new THREE.Color(0.76, 0.76, 0.8),
  intensity: 1.0,
  rim: 1.0,
  sceneRim: 0.0,
  rimColor: new THREE.Color(0.75, 0.86, 1.0),
  shade: 1.0,
  ao: 1.0,
  rampSoftness: 1.0,
  shaderLOD: 400,
  outline: true,
  outlineScale: 1.0,
  wireframe: false,
  pixelLightEnabled: false,
  pixelLightPos: new THREE.Vector4(-0.6, 0.4, -0.7, -1.0),
  pixelLightCol: new THREE.Vector4(0.65, 0.78, 1.0, 0.55),
};

const sharedUniforms = {
  uLightDir: { value: lightState.direction },
  uLightColor: { value: lightState.color },
  uAmbientColor: { value: lightState.ambient },
  uLightPower: { value: lightState.intensity },
  uRampSoftness: { value: lightState.rampSoftness },
  uRimStrength: { value: lightState.rim },
  uSceneRim: { value: lightState.sceneRim },
  uRimColor: { value: lightState.rimColor },
  uShadeStrength: { value: lightState.shade },
  uAOStrength: { value: lightState.ao },
  uShaderLOD: { value: lightState.shaderLOD },
  uTime: { value: 0 },
  uAspect: { value: 1 },
  uPixelLightEnabled: { value: 0 },
  uPixelLightPos: { value: lightState.pixelLightPos },
  uPixelLightCol: { value: lightState.pixelLightCol },
};

export function syncLightUniforms() {
  sharedUniforms.uLightPower.value = lightState.intensity;
  sharedUniforms.uRampSoftness.value = lightState.rampSoftness;
  sharedUniforms.uRimStrength.value = lightState.rim;
  sharedUniforms.uSceneRim.value = lightState.sceneRim;
  sharedUniforms.uShadeStrength.value = lightState.shade;
  sharedUniforms.uAOStrength.value = lightState.ao;
  sharedUniforms.uShaderLOD.value = lightState.shaderLOD;
  sharedUniforms.uPixelLightEnabled.value = lightState.pixelLightEnabled ? 1.0 : 0.0;
}

export function setFrameUniforms(timeSec, aspect) {
  sharedUniforms.uTime.value = timeSec;
  if (aspect > 0) sharedUniforms.uAspect.value = aspect;
}

function col(c, fallback = [1, 1, 1, 1]) {
  if (!c) return new THREE.Color(fallback[0], fallback[1], fallback[2]);
  return new THREE.Color(c[0], c[1], c[2]);
}

function vec4(c, fallback = [1, 1, 1, 1]) {
  if (!c || c.length < 4) return new THREE.Vector4(...fallback);
  return new THREE.Vector4(c[0], c[1], c[2], c[3]);
}

function materialKind(descriptor) {
  const shader = (descriptor && descriptor.shader) || '';
  if (shader.includes('/Eye')) return { defines: { KIND_EYE: '1' }, kind: 'eye' };
  if (shader.includes('/Brow')) return { defines: { KIND_BROW: '1' }, kind: 'brow' };
  if (shader.includes('/Face')) return { defines: { KIND_FACE: '1' }, kind: 'face' };
  if (shader.includes('/Hair')) return { defines: { KIND_HAIR: '1' }, kind: 'hair' };
  if (shader.includes('Sparkle')) return { defines: { KIND_SPARKLE: '1' }, kind: 'sparkle' };
  if (shader.includes('/Enemy')) return { defines: { KIND_ENEMY: '1' }, kind: 'enemy' };
  if (shader.includes('/Effect/') || shader.includes('/Unlit/') || shader.includes('Particles')) {
    return { defines: { KIND_EFFECT: '1' }, kind: 'effect' };
  }
  return { defines: {}, kind: 'body' };
}

async function loadTexture(parser, index, colorSpace) {
  const texture = await parser.getDependency('texture', index);
  texture.colorSpace = colorSpace;
  texture.flipY = false;
  texture.needsUpdate = true;
  return texture;
}

async function buildToonMaterial(mesh, descriptor, textures, fallback) {
  const { defines, kind } = materialKind(descriptor);
  const floats = (descriptor && descriptor.floats) || {};
  const colors = (descriptor && descriptor.colors) || {};
  const keywords = (descriptor && descriptor.keywords) || '';
  const extraDefines = { ...defines };
  if (textures.shade) extraDefines.HAS_SHADE = '1';
  if (textures.mask) extraDefines.HAS_MASK = '1';
  if (textures.specular) extraDefines.HAS_SPECULAR = '1';
  if (textures.feature) extraDefines.HAS_FEATURE = '1';
  const hasVertexColor = !!mesh.geometry.attributes.color;
  const hasTangent = !!mesh.geometry.attributes.tangent;
  if (hasVertexColor) extraDefines.HAS_VERTEX_COLOR = '1';
  if (hasTangent) extraDefines.USE_TANGENT = '1';

  // Costume shaders sample the second UV set (Unity `uv2`, glTF TEXCOORD_1);
  // face/hair/eye shaders use the first one.
  const usesUv2 = (kind === 'body' || kind === 'sparkle' || kind === 'enemy') && !!mesh.geometry.attributes.uv1;
  if (usesUv2) extraDefines.USE_UV1 = '1';

  const shaderName = (descriptor && descriptor.shader) || '';
  const isEffect = kind === 'effect';
  const isGemEffect = isEffect && /\/Gem\//i.test(shaderName);
  const isAdditive = isEffect && (isGemEffect || /(\(Add\)|Additive|_Add\b|Addtive)/i.test(shaderName));
  const isCutout = !isEffect && shaderName.includes('Cutout');
  const isTransparent = !isEffect && shaderName.includes('Transparent');
  if (isCutout) extraDefines.ALPHA_CUTOUT = '1';
  if (isTransparent) extraDefines.ALPHA_BLEND = '1';

  const rampVal = floats._Ramp !== undefined ? floats._Ramp : 0.95;
  const specRampVal = floats._SpecularRamp !== undefined ? floats._SpecularRamp : rampVal;
  const defaultShininess = kind === 'hair' ? 5.0 : 1.0;
  const shininessVal =
    floats._Shinness !== undefined
      ? floats._Shinness
      : floats._Shininess !== undefined
        ? floats._Shininess
        : defaultShininess;
  const anisoActive =
    (floats.ANISOMODE !== undefined && floats.ANISOMODE > 0.5) ||
    keywords.includes('ANISOMODE_KAJIYAKAY') ||
    keywords.includes('ANISOMODE_CIRCLE');

  const baseColorVec = isGemEffect
    ? (colors._Vein3Color || colors._Vein1Color || colors._MainColor || [1, 1, 1, 1])
    : (colors._Color || colors._TintColor || colors._MainColor || [1, 1, 1, 1]);
  const uniforms = {
    ...sharedUniforms,
    uMainTex: { value: textures.main || null },
    uShadeTex: { value: textures.shade || null },
    uMaskTex: { value: textures.mask || null },
    uSpecTex: { value: textures.specular || null },
    uFeatureTex: { value: textures.feature || null },
    uColor: { value: vec4(baseColorVec, [1, 1, 1, 1]) },
    uCutoff: { value: floats._Cutoff !== undefined ? floats._Cutoff : 0.5 },
    uOpacity: { value: isGemEffect ? Math.min(floats._Opacticy ?? 0.5, 0.5) : 1.0 },
    uRamp: { value: rampVal },
    uSpecularRamp: { value: specRampVal },
    uLightRadiance: { value: floats._LightRadiance !== undefined ? floats._LightRadiance : 1.0 },
    uRimParam: { value: vec4(colors._RimParam, [-1, 10, 5, 1]) },
    uSpecularColor: { value: vec4(colors._SpecularColor, [0, 0, 0, 0]) },
    uShininess: { value: shininessVal },
    uAnisoMode: { value: anisoActive ? 1.0 : 0.0 },
    uAnisoOffset: { value: floats._AnisoOffset !== undefined ? floats._AnisoOffset : 0.0 },
    uSparkleParam: { value: vec4(colors._SparkleParam, [100, 1, 6, 2]) },
    uEmission: { value: col(colors._Emission, [0, 0, 0]) },
    uCheekColor: { value: col(colors._CheekColor, [1, 0.5, 0.5]) },
    uCheekPower: { value: floats._CheekPower || 0 },
    uForeheadShade: { value: floats._ForeheadShade || 0 },
    uRotAng: { value: floats._RotAng !== undefined ? floats._RotAng : 0.0 },
    uHighLight: { value: floats._HighLight !== undefined ? floats._HighLight : 1.0 },
    uBrightness: { value: floats._Brightness !== undefined ? floats._Brightness : 2.0 },
    uAmplitude: { value: floats._Amplitude !== undefined ? floats._Amplitude : 0.1 },
    uPeriod: { value: floats._Period !== undefined ? floats._Period : 5.0 },
  };

  const material = new THREE.ShaderMaterial({
    uniforms,
    vertexShader,
    fragmentShader,
    defines: extraDefines,
    vertexColors: hasVertexColor,
    transparent: isTransparent || isEffect,
    depthWrite: !isEffect,
    side: isEffect ? THREE.DoubleSide : THREE.FrontSide,
    blending: isAdditive ? THREE.AdditiveBlending : THREE.NormalBlending,
  });
  material.name = `${fallback.name}::toon`;
  material.userData.lapis = { descriptor, kind, floats, colors };
  // Game GLSL multiplies _Outline (default 1.2) by 0.003 in clip space
  const outlineFactor = floats._Outline !== undefined ? floats._Outline : 1.2;
  material.userData.outlineWidth = outlineFactor * 0.003;
  material.userData.outlineColor = vec4(colors._OutlineColor, [0.1098, 0.0625, 0.023, 1.0]);
  material.userData.hasOutlinePass = kind !== 'eye' && kind !== 'brow' && !isEffect && !isTransparent;
  material.userData.isTransparent = isTransparent;
  material.userData.kind = kind;
  return material;
}

function buildOutlineMaterial(baseMaterial, mesh) {
  const defines = {};
  if (baseMaterial.defines.ALPHA_CUTOUT) defines.OUTLINE_CUTOUT = '1';
  if (baseMaterial.defines.USE_UV1) defines.USE_UV1 = '1';
  const hasVertexColor = !!mesh.geometry.attributes.color;
  const hasTangent = !!mesh.geometry.attributes.tangent;
  if (hasVertexColor) defines.HAS_VERTEX_COLOR = '1';
  if (baseMaterial.userData.kind === 'hair' && hasTangent) {
    defines.OUTLINE_USE_TANGENT = '1';
    defines.USE_TANGENT = '1';
  }
  return new THREE.ShaderMaterial({
    uniforms: {
      uOutlineWidth: { value: (baseMaterial.userData.outlineWidth || 0.0036) * lightState.outlineScale },
      uOutlineDepthBias: { value: OUTLINE_DEPTH_BIAS },
      uAspect: sharedUniforms.uAspect,
      uLightColor: sharedUniforms.uLightColor,
      uLightPower: sharedUniforms.uLightPower,
      uColor: baseMaterial.uniforms.uColor,
      uOutlineColor: { value: baseMaterial.userData.outlineColor || new THREE.Vector4(0.1098, 0.0625, 0.023, 1.0) },
      uMainTex: { value: baseMaterial.uniforms.uMainTex?.value || null },
      uCutoff: { value: baseMaterial.uniforms.uCutoff?.value ?? 0.5 },
    },
    vertexShader: outlineVertexShader,
    fragmentShader: outlineFragmentShader,
    defines,
    vertexColors: hasVertexColor,
    side: THREE.BackSide,
    transparent: false,
  });
}

/** One exported avatar part (body, hair, hat, glasses, ...). */
export class PartModel {
  constructor(key, gltf, descriptor, slot) {
    this.key = key;
    this.gltf = gltf;
    this.descriptor = descriptor;
    this.slot = slot;
    this.root = gltf.scene;
    this.materials = [];
    this.outlines = [];
    this.transparentBacks = [];
    this.meshes = [];
    this.tmpTextures = [];
  }

  static async load(key, slot, dir, onProgress) {
    const base = dir ? `models/parts/${dir}/${key}` : `models/parts/${key}`;
    const [gltf, descriptor] = await Promise.all([
      new Promise((resolve, reject) =>
        loader.load(`${base}/model.glb`, resolve, onProgress, reject)
      ),
      fetch(`${base}/model.json`).then((r) => {
        if (!r.ok) throw new Error(`model.json: ${r.status}`);
        return r.json();
      }),
    ]);
    const part = new PartModel(key, gltf, descriptor, slot);
    await part.prepare();
    return part;
  }

  async prepare() {
    const parser = this.gltf.parser;
    const materialDescriptors = this.descriptor.materials || {};
    const textureCache = new Map();

    const textureFor = async (entry, colorSpace) => {
      if (!entry) return null;
      const cacheKey = `${entry.index}:${colorSpace}`;
      if (textureCache.has(cacheKey)) return textureCache.get(cacheKey);
      const tex = await loadTexture(parser, entry.index, colorSpace);
      textureCache.set(cacheKey, tex);
      this.tmpTextures.push(tex);
      return tex;
    };

    this.root.traverse((obj) => {
      if (!obj.isMesh) return;
      this.meshes.push(obj);
    });

    for (const mesh of this.meshes) {
      const fallback = Array.isArray(mesh.material) ? mesh.material[0] : mesh.material;
      const name = fallback?.name;
      const descriptor = materialDescriptors[name];
      if (!descriptor) continue;
      const textures = {
        main: await textureFor(descriptor.textures?.main, THREE.SRGBColorSpace),
        shade: await textureFor(descriptor.textures?.shade, THREE.SRGBColorSpace),
        mask: await textureFor(descriptor.textures?.mask, THREE.NoColorSpace),
        specular: await textureFor(descriptor.textures?.specular, THREE.SRGBColorSpace),
        feature: await textureFor(descriptor.textures?.feature, THREE.NoColorSpace),
      };
      const toon = await buildToonMaterial(mesh, descriptor, textures, fallback);
      mesh.userData.gltfMaterial = fallback;
      mesh.userData.toonMaterial = toon;
      mesh.material = toon;
      this.materials.push(toon);

      // Two-pass transparent sorting (game LOD 400/300):
      // Pass 0 BACK (Cull Front, ZWrite Off) -> Pass 1 FRONT (Cull Back, ZWrite On)
      if (toon.userData.isTransparent) {
        const backMat = toon.clone();
        backMat.side = THREE.BackSide;
        backMat.depthWrite = false;
        backMat.uniforms = toon.uniforms;
        let backMesh;
        if (mesh.isSkinnedMesh) {
          backMesh = new THREE.SkinnedMesh(mesh.geometry, backMat);
          backMesh.bind(mesh.skeleton, mesh.bindMatrix);
          backMesh.bindMode = mesh.bindMode;
          backMesh.morphTargetInfluences = mesh.morphTargetInfluences;
          backMesh.morphTargetDictionary = mesh.morphTargetDictionary;
        } else {
          backMesh = new THREE.Mesh(mesh.geometry, backMat);
        }
        backMesh.name = `${mesh.name}_transBack`;
        backMesh.position.copy(mesh.position);
        backMesh.quaternion.copy(mesh.quaternion);
        backMesh.scale.copy(mesh.scale);
        backMesh.frustumCulled = false;
        backMesh.castShadow = false;
        backMesh.receiveShadow = false;
        backMesh.renderOrder = 1;
        mesh.renderOrder = 2;
        mesh.parent.add(backMesh);
        mesh.userData.transparentBack = backMesh;
        this.transparentBacks.push(backMesh);
        this.materials.push(backMat);
      }

      let outline = null;
      if (!toon.transparent && toon.userData.hasOutlinePass) {
        const outlineMaterial = buildOutlineMaterial(toon, mesh);
        if (mesh.isSkinnedMesh) {
          outline = new THREE.SkinnedMesh(mesh.geometry, outlineMaterial);
          outline.bind(mesh.skeleton, mesh.bindMatrix);
          outline.bindMode = mesh.bindMode;
          outline.morphTargetInfluences = mesh.morphTargetInfluences;
          outline.morphTargetDictionary = mesh.morphTargetDictionary;
        } else {
          outline = new THREE.Mesh(mesh.geometry, outlineMaterial);
        }
        outline.name = `${mesh.name}_outline`;
        outline.position.copy(mesh.position);
        outline.quaternion.copy(mesh.quaternion);
        outline.scale.copy(mesh.scale);
        outline.frustumCulled = false;
        outline.castShadow = false;
        outline.receiveShadow = false;
        outline.renderOrder = -1;
        mesh.parent.add(outline);
        mesh.userData.outline = outline;
        this.outlines.push(outline);
      }
    }

    this.root.traverse((obj) => {
      if (obj.isMesh && !obj.name.endsWith('_outline') && !obj.name.endsWith('_transBack')) {
        obj.castShadow = true;
        obj.receiveShadow = true;
        obj.frustumCulled = false;
      }
    });
    this.setShaderLOD(lightState.shaderLOD);
  }

  setVisible(visible) {
    this.root.visible = visible;
    this.setShaderLOD(lightState.shaderLOD);
  }

  setOutline(enabled) {
    const allowOutline = enabled && this.root.visible && lightState.shaderLOD >= 300;
    for (const outline of this.outlines) outline.visible = allowOutline;
  }

  setShaderLOD(lod) {
    const allowOutline = lightState.outline && this.root.visible && lod >= 300;
    for (const outline of this.outlines) outline.visible = allowOutline;
    const dualPass = lod >= 300;
    for (const mesh of this.meshes) {
      const toon = mesh.userData.toonMaterial;
      if (!toon?.userData?.isTransparent) continue;
      const back = mesh.userData.transparentBack;
      if (dualPass) {
        toon.side = THREE.FrontSide;
        toon.depthWrite = true;
        if (back) back.visible = this.root.visible;
      } else {
        toon.side = THREE.DoubleSide;
        toon.depthWrite = false;
        if (back) back.visible = false;
      }
    }
  }

  setOutlineWidth(scale) {
    for (const mesh of this.meshes) {
      const toon = mesh.userData.toonMaterial;
      if (!toon) continue;
      const outline = mesh.userData.outline;
      if (outline) outline.material.uniforms.uOutlineWidth.value = (toon.userData.outlineWidth || 0.0036) * scale;
    }
  }

  setWireframe(enabled) {
    for (const material of this.materials) material.wireframe = enabled;
  }

  getMorphTargets() {
    const groups = [];
    for (const mesh of this.meshes) {
      if (!mesh.morphTargetDictionary) continue;
      groups.push({ mesh, names: Object.keys(mesh.morphTargetDictionary) });
    }
    return groups;
  }

  setMorphInfluence(mesh, index, value) {
    if (!mesh.morphTargetInfluences) return;
    mesh.morphTargetInfluences[index] = value;
    const outline = mesh.userData.outline;
    if (outline && outline.morphTargetInfluences) outline.morphTargetInfluences[index] = value;
    const back = mesh.userData.transparentBack;
    if (back && back.morphTargetInfluences) back.morphTargetInfluences[index] = value;
  }

  dispose() {
    for (const mesh of this.meshes) {
      mesh.geometry?.dispose();
      const material = mesh.userData.toonMaterial;
      if (material) {
        for (const value of Object.values(material.uniforms || {})) {
          if (value && value.value && value.value.isTexture) value.value.dispose();
        }
        material.dispose?.();
      }
      mesh.userData.outline?.material?.dispose?.();
      mesh.userData.transparentBack?.material?.dispose?.();
      mesh.userData.gltfMaterial?.dispose?.();
    }
    for (const tex of this.tmpTextures) tex.dispose?.();
    this.root.removeFromParent();
  }
}

/** A freely composed character made of one part per slot. */
export class CharacterModel {
  constructor() {
    this.root = new THREE.Group();
    this.parts = new Map();
    this._tokens = new Map();
    this.morphGroups = [];
    // skeleton animation (see js/animation.js)
    this.animBones = null;
    this.animNodes = null;
    this._animIndex = null;
    this._bipIndex = -1;
    this._anchored = null;
    this._anchorNodes = null;
    this._restMatrices = null;
    this._restInverse = null;
    this._basePose = null;
    this._baseRoot = null;
  }

  async setPart(slot, entry, onProgress) {
    const token = (this._tokens.get(slot) || 0) + 1;
    this._tokens.set(slot, token);
    const old = this.parts.get(slot);
    if (old) {
      old.dispose();
      this.parts.delete(slot);
    }
    if (!entry) return null;
    const part = await PartModel.load(entry.key, slot, entry.dir, onProgress);
    if (this._tokens.get(slot) !== token) {
      part.dispose();
      return null;
    }
    this.parts.set(slot, part);
    this.root.add(part.root);
    part.setOutlineWidth(lightState.outlineScale);
    part.setOutline(lightState.outline && this.root.visible);
    return part;
  }

  getPart(slot) {
    return this.parts.get(slot) || null;
  }

  setSlotVisible(slot, visible) {
    this.parts.get(slot)?.setVisible(visible);
  }

  setOutline(enabled) {
    for (const part of this.parts.values()) part.setOutline(enabled);
  }

  setShaderLOD(lod) {
    for (const part of this.parts.values()) part.setShaderLOD(lod);
  }

  setOutlineWidth(scale) {
    for (const part of this.parts.values()) part.setOutlineWidth(scale);
  }

  setWireframe(enabled) {
    for (const part of this.parts.values()) part.setWireframe(enabled);
  }

  /** Match EyeDirection.SetHighlight: _HighLight = 1.0 - highlight. */
  setEyeHighlight(highlight) {
    const val = Math.max(0, Math.min(1, 1.0 - (highlight || 0)));
    for (const part of this.parts.values()) {
      for (const mat of part.materials) {
        if (mat.userData?.kind === 'eye' && mat.uniforms?.uHighLight) {
          mat.uniforms.uHighLight.value = val;
        }
      }
    }
  }

  /** Match EyeDirection.SetEyeScale: scale EyeL_01 & EyeR_01 by max(1 - scale, 0.001). */
  setEyeScale(scale) {
    const s = Math.max(1.0 - (scale || 0), 0.001);
    for (const part of this.parts.values()) {
      part.root.traverse((obj) => {
        if (!obj.isBone || !obj.name) return;
        const lower = obj.name.toLowerCase();
        if (lower === 'eyel_01' || lower === 'eyer_01') {
          if (!obj.userData.__eyeBaseScale) obj.userData.__eyeBaseScale = obj.scale.toArray();
          const base = obj.userData.__eyeBaseScale;
          obj.scale.set(base[0] * s, base[1] * s, base[2] * s);
        }
      });
    }
  }

  getMorphTargets() {
    const groups = [];
    for (const part of this.parts.values()) {
      for (const group of part.getMorphTargets()) groups.push({ ...group, part });
    }
    return groups;
  }

  setMorphInfluence(mesh, index, value) {
    if (!mesh.morphTargetInfluences) return;
    mesh.morphTargetInfluences[index] = value;
    const outline = mesh.userData.outline;
    if (outline && outline.morphTargetInfluences) outline.morphTargetInfluences[index] = value;
    const back = mesh.userData.transparentBack;
    if (back && back.morphTargetInfluences) back.morphTargetInfluences[index] = value;
  }

  // ----------------------------------------------------------------
  // Skeleton animation.  Every part carries its own copy of the skeleton,
  // so a baked pose is applied by name to all copies at once.
  // ----------------------------------------------------------------

  /** `bones` is the baked bone order (lowercase), see models/animations. */
  setAnimationBones(bones) {
    const nextIndex = new Map(bones.map((name, i) => [name, i]));
    if (this.animNodes && this.animBones) {
      for (let i = 0; i < this.animNodes.length; i++) {
        const nodes = this.animNodes[i];
        if (!nodes || nextIndex.has(this.animBones[i])) continue;
        for (const node of nodes) {
          if (node.userData.__restQ) node.quaternion.copy(node.userData.__restQ);
          if (node.userData.__restP) node.position.copy(node.userData.__restP);
        }
      }
    }
    this.animBones = bones;
    this._animIndex = nextIndex;
    this._bipIndex = this._animIndex.has('bip001') ? this._animIndex.get('bip001') : -1;
    this._rebuildAnimNodes();
  }

  _rebuildAnimNodes() {
    if (!this.animBones || !this._animIndex) return;
    const lists = new Array(this.animBones.length).fill(null);
    for (const part of this.parts.values()) {
      // Rigid attachments (face, hair, accessories) already follow their
      // anchor bone through `_updateAnchoredRoots()`.  Animating their own
      // copy of the skeleton as well would apply the head/hip motion twice.
      if (this._anchored && this._anchored.has(part)) continue;
      part.root.traverse((obj) => {
        if (obj.isMesh || !obj.name) return;
        const index = this._animIndex.get(obj.name.toLowerCase());
        if (index === undefined) return;
        if (!obj.userData.__restQ) {
          obj.userData.__restQ = obj.quaternion.clone();
          obj.userData.__restP = obj.position.clone();
        }
        (lists[index] || (lists[index] = [])).push(obj);
      });
    }
    this.animNodes = lists;
  }

  /** Snapshot of the current local pose, used for cross-fading clips. */
  capturePose() {
    const pose = new Map();
    if (!this.animNodes) return pose;
    for (const nodes of this.animNodes) {
      if (!nodes) continue;
      for (const node of nodes) {
        pose.set(node, { q: node.quaternion.clone(), p: node.position.clone() });
      }
    }
    return pose;
  }

  /**
   * Apply a baked pose.  `quats` is an array of THREE.Quaternion in
   * `animBones` order (or null for the bind pose); `posIndex` is the bone
   * that carries root translation (`Bip001`) and `rootPosition` its local
   * position.  If `fadeFrom` is given, node transforms are blended from that
   * snapshot by `fadeT` (0..1).
   */
  /** Pose used when no clip is active; null restores bind. */
  setBasePose(pose) {
    this._basePose = pose?.quats || null;
    this._baseRoot = pose?.rootPos || null;
  }

  /**
   * Apply a baked pose.  `quats` is an array of THREE.Quaternion in
   * `animBones` order (or null for the bind/base pose); `posMap` maps bone
   * indices to local positions (root `Bip001` plus any animated weapon /
   * attachment-point bones).  If `fadeFrom` is given, node transforms are
   * blended from that snapshot by `fadeT` (0..1).
   */
  applyAnimationPose(quats, posMap, fadeFrom, fadeT = 1) {
    const lists = this.animNodes;
    if (!lists) return;
    const blend = !!fadeFrom && fadeFrom.size > 0 && fadeT < 1;
    // with no clip, fall back to the current base pose (if any), then bind
    const base = quats ? null : this._basePose;
    const baseRoot = quats ? null : this._baseRoot;
    for (let i = 0; i < lists.length; i++) {
      const nodes = lists[i];
      if (!nodes) continue;
      const targetQ = quats ? quats[i] : base ? base[i] : null;
      const targetP = posMap ? posMap.get(i) : (i === this._bipIndex ? baseRoot : null);
      for (const node of nodes) {
        const rest = node.userData;
        let q = targetQ || rest.__restQ;
        let p = targetP || rest.__restP;
        if (blend) {
          const from = fadeFrom.get(node);
          if (from) {
            q = _poseQuat.slerpQuaternions(from.q, q, fadeT);
            p = _posePos.copy(from.p).lerp(p, fadeT);
          }
        }
        node.quaternion.copy(q);
        node.position.copy(p);
      }
    }
    this._updateAnchoredRoots();
  }

  /** Keep rigid attachments (hair, accessories) glued to their bone. */
  _updateAnchoredRoots() {
    const anchored = this._anchored;
    if (!anchored || !anchored.size) return;
    if (!this._anchorNodes || !this._restInverse) return;
    this.root.updateMatrixWorld(true);
    _anchorRootInv.copy(this.root.matrixWorld).invert();
    for (const [part, name] of anchored) {
      const node = this._anchorNodes.get(name);
      const restInv = this._restInverse.get(name);
      if (!node || !restInv) continue;
      _anchorDelta.multiplyMatrices(_anchorRootInv, node.matrixWorld).multiply(restInv);
      part.root.matrix.copy(_anchorDelta);
      part.root.matrixWorldNeedsUpdate = true;
    }
  }

  /**
   * Apply the game's per-character `ScaleSettings` (SCL_* in human.bdl):
   * uniform root scale (height), per-bone scale (neck / head proportions) and
   * the breast blend shape weights.
   *
   * In the game every part shares one skeleton, but each exported GLB carries
   * its own snapshot and some snapshots are truncated:
   *   - the face part starts at `Bip001_Head` (no `Bip001_Neck`),
   *   - some hair parts start at `Head_End` (no head / neck bones),
   *   - attach parts (ribbons, glasses, ...) bring a private root such as
   *     `headacc_ROOT` that is authored in model space.
   * Scaling bones by name therefore only works for parts that contain the
   * whole chain.  For the others the part is treated as a rigid attachment:
   * it gets the world-space delta of its anchor bone (head / head end / the
   * `m_Dummy` bone), computed from the reference skeleton, so hair and
   * accessories follow the head exactly.
   */
  applyBodyType(scale, enabled = true) {
    const active = enabled && scale ? scale : null;
    this.root.scale.setScalar(active?.ratio ? active.ratio : 1.0);

    const scl = new Map(
      ((active && active.bones) || []).map((b) => [b.name.toLowerCase(), b.scale])
    );
    const breast = (active && active.breast) || null;

    // -- reset every part (bones to their bind scale, part roots to identity)
    for (const part of this.parts.values()) {
      part.root.matrixAutoUpdate = true;
      part.root.position.set(0, 0, 0);
      part.root.quaternion.identity();
      part.root.scale.set(1, 1, 1);
      part.root.updateMatrix();
      part.root.traverse((obj) => {
        if (!obj.isBone) return;
        if (!obj.userData.__baseScale) obj.userData.__baseScale = obj.scale.toArray();
        const base = obj.userData.__baseScale;
        obj.scale.set(base[0], base[1], base[2]);
      });
    }

    // -- canonical ancestry merged from every part (prefer the parent that is
    //    actually known: a bone is a root in some snapshots and a child in
    //    others, e.g. `Head_End`)
    const parentOf = new Map();
    for (const part of this.parts.values()) {
      const walk = (obj, parentBone) => {
        let parent = parentBone;
        if (obj.isBone) {
          const name = obj.name.toLowerCase();
          if (!parentOf.has(name) || (parentOf.get(name) === null && parent !== null)) {
            parentOf.set(name, parent);
          }
          parent = name;
        }
        for (const child of obj.children) walk(child, parent);
      };
      walk(part.root, null);
    }

    const factors = new Map();
    const factor = (name, depth = 0) => {
      if (!name || depth > 64) return [1, 1, 1];
      const cached = factors.get(name);
      if (cached) return cached;
      const own = scl.get(name) || [1, 1, 1];
      const up = factor(parentOf.get(name), depth + 1);
      const value = [own[0] * up[0], own[1] * up[1], own[2] * up[2]];
      factors.set(name, value);
      return value;
    };

    // -- reference part: the most complete skeleton (normally the body)
    let refPart = this.parts.get('Body') || null;
    if (!refPart) {
      let count = -1;
      for (const part of this.parts.values()) {
        let n = 0;
        part.root.traverse((o) => { if (o.isBone) n += 1; });
        if (n > count) { count = n; refPart = part; }
      }
    }
    const refBones = new Set();
    if (refPart) refPart.root.traverse((o) => { if (o.isBone) refBones.add(o.name.toLowerCase()); });

    // -- classify parts: truncated skeletons / attach parts need a rigid delta
    const resolveAnchor = (name) => {
      let n = name;
      while (n && !refBones.has(n)) n = parentOf.get(n);
      if (n) return n;
      // private roots such as `Head_End` / `headacc_ROOT` are rigidly attached
      // to the head; the reference skeleton has no such bone, so fall back to
      // the head bone itself.
      if (/head/.test(name)) return 'bip001_head';
      return null;
    };
    const anchored = new Map();
    for (const part of this.parts.values()) {
      const bones = new Set();
      let rootBone = null;
      part.root.traverse((o) => {
        if (!o.isBone) return;
        bones.add(o.name.toLowerCase());
        if (!rootBone) rootBone = o.name.toLowerCase();
      });
      const attach = (part.descriptor?.parts?.[0]?.type === 'attach');
      const dummy = String(part.descriptor?.parts?.[0]?.dummy || '').split('/').pop().toLowerCase();
      let truncated = false;
      for (const name of bones) {
        let up = parentOf.get(name);
        while (up) {
          if (scl.has(up) && !bones.has(up)) { truncated = true; break; }
          up = parentOf.get(up);
        }
        if (truncated) break;
      }
      if (!truncated && rootBone && ![...bones].some((b) => scl.has(b)) && /head/.test(rootBone)) {
        // e.g. hair part rooted at `Head_End` (no head / neck bones at all)
        truncated = true;
      }
      let anchor = null;
      if (attach && dummy) anchor = resolveAnchor(dummy);
      else if (truncated && rootBone) anchor = resolveAnchor(rootBone);
      if (anchor && part !== refPart) anchored.set(part, anchor);
    }
    this._anchored = anchored;

    // -- rest transforms (model space) of the reference bones.  Captured
    //    once while the skeleton is still in its bind pose; later calls
    //    (slot / body-type changes) may run while a clip is playing.
    let restMatrices = this._restMatrices;
    if (!restMatrices) {
      this.root.updateMatrixWorld(true);
      const bindInv = new THREE.Matrix4().copy(this.root.matrixWorld).invert();
      restMatrices = new Map();
      if (refPart) {
        refPart.root.traverse((obj) => {
          if (!obj.isBone) return;
          const m = new THREE.Matrix4().multiplyMatrices(bindInv, obj.matrixWorld);
          restMatrices.set(obj.name.toLowerCase(), m);
        });
      }
      this._restMatrices = restMatrices;
      this._restInverse = new Map();
      for (const [name, matrix] of restMatrices) {
        this._restInverse.set(name, matrix.clone().invert());
      }
    }

    // -- internal bone scaling for parts that carry the complete chain
    for (const part of this.parts.values()) {
      if (anchored.has(part)) continue;
      const apply = (obj, parentBone) => {
        let parent = parentBone;
        if (obj.isBone) {
          const base = obj.userData.__baseScale || obj.scale.toArray();
          const name = obj.name.toLowerCase();
          const f = factor(name);
          const p = parent ? factor(parent) : [1, 1, 1];
          obj.scale.set(
            (base[0] * f[0]) / p[0],
            (base[1] * f[1]) / p[1],
            (base[2] * f[2]) / p[2]
          );
          parent = name;
        }
        for (const child of obj.children) apply(child, parent);
      };
      apply(part.root, null);
    }

    // -- rigid delta for anchored parts, taken from the reference skeleton
    if (anchored.size && refPart) {
      this.root.updateMatrixWorld(true);
      const scaledInv = new THREE.Matrix4().copy(this.root.matrixWorld).invert();
      const scaledMatrices = new Map();
      const anchorNodes = new Map();
      refPart.root.traverse((obj) => {
        if (!obj.name) return;
        const name = obj.name.toLowerCase();
        if (obj.isBone) {
          scaledMatrices.set(
            name,
            new THREE.Matrix4().multiplyMatrices(scaledInv, obj.matrixWorld)
          );
        }
        if (!anchorNodes.has(name)) anchorNodes.set(name, obj);
      });
      this._anchorNodes = anchorNodes;
      for (const [part, anchorName] of anchored) {
        const rest = restMatrices.get(anchorName);
        const scaled = scaledMatrices.get(anchorName);
        if (!rest || !scaled) continue;
        const delta = new THREE.Matrix4().multiplyMatrices(
          scaled,
          new THREE.Matrix4().copy(rest).invert()
        );
        part.root.matrixAutoUpdate = false;
        part.root.matrix.copy(delta);
        part.root.matrixWorldNeedsUpdate = true;
      }
    } else if (refPart && !this._anchorNodes) {
      const nodes = new Map();
      refPart.root.traverse((obj) => {
        if (obj.name) nodes.set(obj.name.toLowerCase(), obj);
      });
      this._anchorNodes = nodes;
    }

    // -- breast blend shapes
    for (const part of this.parts.values()) {
      for (const mesh of part.meshes) {
        const dict = mesh.morphTargetDictionary;
        if (!dict || !mesh.morphTargetInfluences) continue;
        for (const [name, index] of Object.entries(dict)) {
          const key = name.toLowerCase();
          if (!key.includes('breast')) continue;
          let value = 0;
          if (breast) {
            if (key.includes('larger')) value = breast.larger;
            else if (key.includes('smaller')) value = breast.smaller;
            else if (key.includes('down')) value = breast.down;
            else if (key.includes('up')) value = breast.up;
          }
          this.setMorphInfluence(mesh, index, Math.max(0, Math.min(100, value)) / 100);
        }
      }
    }

    this._rebuildAnimNodes();
    this._updateAnchoredRoots();
  }

  stats() {
    const total = { parts: this.parts.size, bones: 0, vertices: 0, triangles: 0, bytes: 0 };
    for (const part of this.parts.values()) {
      const s = part.descriptor.stats || {};
      total.bones += s.bones || 0;
      total.vertices += s.vertices || 0;
      total.triangles += s.triangles || 0;
      total.bytes += s.bytes || 0;
    }
    return total;
  }

  materials() {
    const out = {};
    for (const part of this.parts.values()) {
      Object.assign(out, part.descriptor.materials || {});
    }
    return out;
  }

  dispose() {
    for (const part of this.parts.values()) part.dispose();
    this.parts.clear();
    this.root.removeFromParent();
  }
}
