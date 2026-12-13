import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { CharacterModel, lightState, syncLightUniforms, setFrameUniforms } from './model.js';
import { AnimationLibrary, AnimationPlayer, CATEGORY_LABELS } from './animation.js';
import { SpringSystem } from './spring.js';

const canvas = document.getElementById('view');
const renderer = new THREE.WebGLRenderer({ canvas, antialias: true, alpha: true, powerPreference: 'high-performance' });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFSoftShadowMap;
renderer.toneMapping = THREE.NeutralToneMapping;
renderer.toneMappingExposure = 1.0;
renderer.outputColorSpace = THREE.SRGBColorSpace;

const scene = new THREE.Scene();

const camera = new THREE.PerspectiveCamera(32, 1, 0.05, 100);
camera.position.set(0.42, 1.3, 3.35);

const controls = new OrbitControls(camera, canvas);
controls.target.set(0, 0.88, 0);
controls.enableDamping = true;
controls.dampingFactor = 0.08;
controls.minDistance = 0.35;
controls.maxDistance = 7;
controls.maxPolarAngle = Math.PI * 0.52;
controls.update();

// ---------------------------------------------------------------- lighting
const keyLight = new THREE.DirectionalLight(0xfff6ec, 2.2);
keyLight.castShadow = true;
keyLight.shadow.mapSize.set(2048, 2048);
keyLight.shadow.camera.left = -1.6;
keyLight.shadow.camera.right = 1.6;
keyLight.shadow.camera.top = 2.6;
keyLight.shadow.camera.bottom = -0.4;
keyLight.shadow.camera.near = 0.1;
keyLight.shadow.camera.far = 8;
keyLight.shadow.bias = -0.0006;
keyLight.shadow.normalBias = 0.012;
scene.add(keyLight);
scene.add(keyLight.target);

const fillLight = new THREE.DirectionalLight(0x8fa4ff, 0.55);
fillLight.position.set(-2, 1.4, -2.2);
scene.add(fillLight);

const rimLight = new THREE.DirectionalLight(0xffd6ec, 0.5);
rimLight.position.set(1.8, 2.2, -2.4);
scene.add(rimLight);

scene.add(new THREE.HemisphereLight(0x93a2ff, 0x1a1420, 0.35));
scene.add(new THREE.AmbientLight(0xffffff, 0.12));

// ---------------------------------------------------------------- ground
const groundMaterial = new THREE.MeshStandardMaterial({
  color: 0x141625,
  roughness: 0.92,
  metalness: 0.0,
});
const ground = new THREE.Mesh(new THREE.CircleGeometry(3.0, 72), groundMaterial);
ground.rotation.x = -Math.PI / 2;
ground.receiveShadow = true;
scene.add(ground);

const ring = new THREE.Mesh(
  new THREE.RingGeometry(0.495, 0.5, 96),
  new THREE.MeshBasicMaterial({ color: 0x8c9dff, transparent: true, opacity: 0.28, side: THREE.DoubleSide })
);
ring.rotation.x = -Math.PI / 2;
ring.position.y = 0.001;
scene.add(ring);

// GeometricShadowCast fallback (ground-projected radial blob shadow used when
// real-time ShadowMap is disabled, matching Oz.Graphics.SceneEnvironment)
function createBlobShadowTexture() {
  const size = 128;
  const c = document.createElement('canvas');
  c.width = size;
  c.height = size;
  const ctx = c.getContext('2d');
  const g = ctx.createRadialGradient(size / 2, size / 2, 0, size / 2, size / 2, size / 2);
  g.addColorStop(0.0, 'rgba(8, 8, 18, 0.58)');
  g.addColorStop(0.55, 'rgba(8, 8, 18, 0.32)');
  g.addColorStop(1.0, 'rgba(8, 8, 18, 0.0)');
  ctx.fillStyle = g;
  ctx.fillRect(0, 0, size, size);
  const tex = new THREE.CanvasTexture(c);
  tex.needsUpdate = true;
  return tex;
}

const geoShadow = new THREE.Mesh(
  new THREE.PlaneGeometry(0.75, 0.75),
  new THREE.MeshBasicMaterial({
    map: createBlobShadowTexture(),
    transparent: true,
    depthWrite: false,
  })
);
geoShadow.rotation.x = -Math.PI / 2;
geoShadow.position.y = 0.004;
geoShadow.visible = false;
scene.add(geoShadow);

function applyShadowMode(mode) {
  const isRealtime = mode === 'realtime';
  const isGeometric = mode === 'geometric';
  renderer.shadowMap.enabled = isRealtime;
  keyLight.castShadow = isRealtime;
  ground.receiveShadow = isRealtime;
  geoShadow.visible = isGeometric;
  // force shadow map clear when toggling off
  renderer.shadowMap.needsUpdate = true;
}

// ---------------------------------------------------------------- state
const pivot = new THREE.Group();
scene.add(pivot);

const SLOT_LABELS = {
  Head: '头部 / 素顔',
  Hair: '发型',
  Body: '服装',
  Weapon: '武器',
  Ornament: '头饰',
  FaceUp: '面部·上',
  FaceDown: '面部·下',
  Waist: '腰部',
  Back: '背部',
};
const REQUIRED_SLOTS = new Set(['Head', 'Hair', 'Body']);

let manifest = null;
let currentCharacter = null;
let currentModel = null;
let skeletonHelper = null;
let turntable = true;
let bodyScale = null;
let currentExpressionId = '';
let morphGroups = [];
let loadToken = 0;

const animLibrary = new AnimationLibrary();
const animPlayer = new AnimationPlayer();
const springSystem = new SpringSystem();
let animLoading = null;
let animCategory = 'other';
let animQuery = '';
let animUiTime = 0;
let autoWeaponAnim = null;

const loading = document.getElementById('loading');
const loadingText = loading.querySelector('.loading-text');
const modelNameEl = document.getElementById('modelName');
const modelSubEl = document.getElementById('modelSub');
const fpsEl = document.getElementById('fps');
const partStatusEl = document.getElementById('partStatus');
const slotListEl = document.getElementById('slotList');
const animListEl = document.getElementById('animList');
const animCategoryEl = document.getElementById('animCategory');
const animSearchEl = document.getElementById('animSearch');
const animPlayingEl = document.getElementById('animPlaying');
const animLoopEl = document.getElementById('animLoop');
const animSeekEl = document.getElementById('animSeek');
const animSpeedEl = document.getElementById('animSpeed');
const animSpeedOut = document.getElementById('animSpeedOut');
const animTimeOut = document.getElementById('animTimeOut');

// ---------------------------------------------------------------- helpers
function setLoading(visible, text = '正在载入模型…') {
  loadingText.textContent = text;
  loading.classList.toggle('hidden', !visible);
}

function setStatus(text) {
  partStatusEl.textContent = text;
}

function updateLight() {
  const dir = lightState.direction;
  keyLight.position.copy(dir).multiplyScalar(4.0);
  keyLight.position.y += 1.0;
  keyLight.target.position.set(0, 0.9, 0);
  keyLight.color.copy(lightState.color);
  keyLight.intensity = 2.2 * lightState.intensity;
  fillLight.intensity = 0.55 * (0.4 + lightState.ambient.r);
  ring.material.opacity = 0.2 + 0.12 * lightState.intensity;
}

function setDirectionFromAngles(azimuthDeg, elevationDeg) {
  const az = THREE.MathUtils.degToRad(azimuthDeg);
  const el = THREE.MathUtils.degToRad(elevationDeg);
  lightState.direction.set(
    Math.sin(az) * Math.cos(el),
    Math.sin(el),
    Math.cos(az) * Math.cos(el)
  ).normalize();
  updateLight();
}

function resetView() {
  pivot.rotation.y = 0;
  camera.position.set(0.42, 1.3, 3.35);
  controls.target.set(0, 0.88, 0);
  controls.update();
}

// Frame the face for expression browsing. The head bones give both the centre
// and the head height, so the distance follows the character's scale and body
// type instead of hard-coded coordinates.
function focusFaceView() {
  if (!currentModel) return;
  const root = currentModel.root;
  const head = root.getObjectByName('Bip001_Head');
  const headEnd = root.getObjectByName('Head_End');
  if (!head && !headEnd) return;

  const center = new THREE.Vector3();
  let headHeight = 0.19;
  if (head && headEnd) {
    head.getWorldPosition(center);
    const top = new THREE.Vector3();
    headEnd.getWorldPosition(top);
    headHeight = Math.max(0.08, top.y - center.y);
    center.y += headHeight * 0.5;
  } else if (head) {
    head.getWorldPosition(center);
    center.y += headHeight * 0.5;
  } else {
    headEnd.getWorldPosition(center);
    center.y -= headHeight * 0.5;
  }

  // keep the model's current orientation and stay in front of the face
  const forward = new THREE.Vector3(Math.sin(pivot.rotation.y), 0, Math.cos(pivot.rotation.y));
  const halfFov = THREE.MathUtils.degToRad(camera.fov * 0.5);
  const distance = (headHeight * 2.1) / (2 * Math.tan(halfFov));
  camera.position.copy(center).addScaledVector(forward, distance);
  controls.target.copy(center);
  controls.update();

  // the turntable would rotate the face away right after focusing
  if (turntable) {
    turntable = false;
    const toggle = document.getElementById('turntableToggle');
    if (toggle) toggle.checked = false;
  }
}

function clearModel() {
  if (
    (autoWeaponAnim && animPlayer.entry?.file === autoWeaponAnim) ||
    animPlayer.entry?.category === 'weapon'
  ) {
    animPlayer.stop(true);
    markActiveAnim();
    syncAnimControls();
  }
  animPlayer.attach(null);
  springSystem.attach(null);
  autoWeaponAnim = null;
  if (skeletonHelper) {
    skeletonHelper.removeFromParent();
    skeletonHelper.dispose?.();
    skeletonHelper = null;
  }
  if (currentModel) {
    currentModel.dispose();
    currentModel = null;
  }
  morphGroups = [];
  faceEntries = [];
  faceTransition = null;
  blinkState = null;
  blinkEnabled = false;
  blinkTimer = 0;
  slotListEl.innerHTML = '';
}

// slot lists store part keys; merge the metadata table for display / loading
function slotEntries(character, slot) {
  const list = character?.slots?.[slot] || [];
  return list.map((entry) => {
    const key = typeof entry === 'string' ? entry : entry.key;
    return { key, ...(character.parts?.[key] || {}) };
  });
}

function partEntryFor(slot, key) {
  if (!currentCharacter) return null;
  const list = currentCharacter.slots?.[slot] || [];
  const found = list.some((entry) => (typeof entry === 'string' ? entry : entry.key) === key);
  if (!found) return null;
  return { key, ...(currentCharacter.parts?.[key] || {}) };
}

// ---------------------------------------------------------------- load
async function loadCharacter(indexEntry) {
  const token = ++loadToken;
  setLoading(true, `载入 ${indexEntry.label}…`);
  let character = indexEntry;
  if (!character.slots) {
    try {
      const response = await fetch(`models/${indexEntry.file}`);
      if (!response.ok) throw new Error(`character: ${response.status}`);
      character = { ...indexEntry, ...(await response.json()) };
    } catch (error) {
      console.error(error);
      setLoading(false);
      modelNameEl.textContent = '载入失败';
      modelSubEl.textContent = String(error?.message || error);
      return;
    }
    if (token !== loadToken) return;
  }
  currentCharacter = character;
  try {
    clearModel();
    currentModel = new CharacterModel();
    pivot.add(currentModel.root);
    resetView();

    const order = manifest.slotOrder || Object.keys(SLOT_LABELS);
    const isAvailable = (entry) => !!entry && entry.available !== false;
    const selections = [];
    for (const slot of order) {
      const items = slotEntries(character, slot);
      if (!items.length) continue;
      const defKey = character.defaults?.[slot];
      let entry = defKey ? items.find((i) => i.key === defKey) : null;
      if (!isAvailable(entry) && REQUIRED_SLOTS.has(slot)) entry = items.find(isAvailable) || null;
      if (!isAvailable(entry)) entry = null;
      if (entry) selections.push({ slot, entry });
    }

    const results = await Promise.allSettled(
      selections.map(({ slot, entry }) => currentModel.setPart(slot, entry))
    );
    if (token !== loadToken) return;
    results.forEach((res, i) => {
      if (res.status === 'rejected') {
        console.warn('part failed', selections[i].slot, res.reason);
      }
    });

    modelNameEl.textContent = character.label;
    modelSubEl.textContent = `${character.short} · ${selections.length} 部件`;
    buildBodyUI(character);
    applyBodyType();
    animPlayer.attach(currentModel);
    springSystem.attach(currentModel);
    buildSlotUI(character);
    buildExpressionUI(character);
    currentExpressionId = '';
    refreshFace();
    buildInfoUI(character);
    refreshSkeleton();
    document.querySelectorAll('.char-item').forEach((el) => {
      el.classList.toggle('active', el.dataset.short === character.short);
    });
    setStatus('');
  } catch (error) {
    if (token !== loadToken) return;
    console.error(error);
    modelNameEl.textContent = '载入失败';
    modelSubEl.textContent = String(error?.message || error);
    setStatus(String(error?.message || error));
  } finally {
    if (token === loadToken) setLoading(false);
  }
}

async function selectPart(slot, entry) {
  const model = currentModel;
  if (!model) return;
  setStatus(`载入${SLOT_LABELS[slot] || slot}…`);
  try {
    const part = await model.setPart(slot, entry);
    if (model !== currentModel) return;
    applyBodyType();
    if (animLibrary.bones) {
      model.setAnimationBones(animPlayer._bones || animLibrary.bones);
    }
    springSystem.rebuild();
    setStatus('');
    refreshFace();
    buildInfoUI(currentCharacter);
    if (slot === 'Weapon') {
      await applyWeaponPose(entry);
    }
  } catch (error) {
    console.error(error);
    setStatus(`加载失败：${error?.message || error}`);
  } finally {
  }
}

// ---------------------------------------------------------------- UI: slots
function buildSlotUI(character) {
  slotListEl.innerHTML = '';
  const order = manifest.slotOrder || Object.keys(SLOT_LABELS);
  for (const slot of order) {
    const items = slotEntries(character, slot);
    if (!items.length) continue;
    const row = document.createElement('div');
    row.className = 'slot-row';

    const head = document.createElement('div');
    head.className = 'slot-head';
    const title = document.createElement('b');
    title.textContent = SLOT_LABELS[slot] || slot;
    const count = document.createElement('span');
    count.textContent = `${items.length} 件`;
    head.append(title, count);

    const select = document.createElement('select');
    if (!REQUIRED_SLOTS.has(slot)) {
      const none = document.createElement('option');
      none.value = '';
      none.textContent = '— 无 —';
      select.append(none);
    }
    for (const item of items) {
      const option = document.createElement('option');
      option.value = item.key;
      // display: `<AssetBundle name>[ - AvatarData name] (通用|专用)`
      // Weapons share a bundle across multiple skins (e.g. wea_sword_001 & 002),
      // so display the weapon key directly.
      const scope = item.specific ? '专用' : '通用';
      const baseName = slot === 'Weapon' ? item.key : (item.bundle || item.key).replace(/\.bdl$/i, '');
      const givenName = item.name ?? '';
      option.textContent = `${baseName}${givenName ? ` - ${givenName}` : ''} (${scope})`;
      option.disabled = item.available === false;
      select.append(option);
    }
    const loaded = currentModel?.getPart(slot);
    select.value = loaded?.key || '';
    select.addEventListener('change', () => {
      const key = select.value;
      selectPart(slot, key ? partEntryFor(slot, key) : null);
    });

    row.append(head, select);
    slotListEl.append(row);
  }
}

// ---------------------------------------------------------------- UI: morphs
function prettyMorphName(name) {
  return name
    .replace(/^face_blendshape\./, '')
    .replace(/^brow_blendshape\./, 'brow.')
    .replace(/_GEO$/, '');
}

function rebuildMorphUI() {
  const host = document.getElementById('morphList');
  host.innerHTML = '';
  // only the head (face) morphs belong to the expression panel; body shapes
  // such as Breast_* are driven by the body-type panel
  morphGroups = currentModel
    ? headMeshes()
        .filter((mesh) => mesh.morphTargetDictionary && Object.keys(mesh.morphTargetDictionary).length)
        .map((mesh) => ({ mesh, names: Object.keys(mesh.morphTargetDictionary) }))
    : [];
  if (!morphGroups.length) {
    host.innerHTML = '<div class="info">当前头部部件没有 Blend Shape。</div>';
    return;
  }
  for (const group of morphGroups) {
    for (const name of group.names) {
      const index = group.mesh.morphTargetDictionary[name];
      const current = group.mesh.morphTargetInfluences?.[index] ?? 0;
      const row = document.createElement('div');
      row.className = 'morph-row';
      const head = document.createElement('div');
      head.className = 'morph-head';
      const label = document.createElement('span');
      label.className = 'morph-name';
      label.textContent = prettyMorphName(name);
      const value = document.createElement('span');
      value.textContent = `${Math.round(current * 100)}%`;
      head.append(label, value);

      const input = document.createElement('input');
      input.type = 'range';
      input.min = '0';
      input.max = '1';
      input.step = '0.01';
      input.value = String(current);
      input.addEventListener('input', () => {
        const v = Number(input.value);
        value.textContent = `${Math.round(v * 100)}%`;
        // manual edits win over a running cross-fade / blink
        faceTransition = null;
        blinkState = null;
        currentModel.setMorphInfluence(group.mesh, index, v);
      });
      row.append(head, input);
      host.append(row);
    }
  }
}

// ---------------------------------------------------------------- UI: expressions
const SHAPE_IDS = 'ABCDEFGHIJ';
const MOUTH_PARTS = { open: 4, half: 5, close: 6 };
const FACE_TRANSITION_DEFAULT = 0.2;

// Face animation state. `faceTransition` cross-fades every blend shape plus the
// cheek / forehead parameters over the expression's `transition` time, and
// `blinkState` runs the auto-blink curve on top of the eye shapes.
let faceEntries = [];
let faceTransition = null;
let blinkState = null;
let blinkTimer = 0;
let blinkEnabled = false;
let autoBlink = true;

function expressionName(id) {
  const hit = (manifest.expressions || []).find((e) => String(e.id) === String(id));
  return hit ? hit.name : `#${id}`;
}

function expressionSummary(character = currentCharacter) {
  const count = (character?.expressions || []).length;
  return count
    ? `${count} 个表情`
    : '该角色没有表情数据。';
}

function headMeshes() {
  const head = currentModel?.parts.get('Head');
  return head ? head.meshes : [];
}

function refreshFaceEntries() {
  faceEntries = [];
  for (const mesh of headMeshes()) {
    const dict = mesh.morphTargetDictionary;
    if (!dict) continue;
    for (const [name, index] of Object.entries(dict)) {
      const lower = name.toLowerCase();
      faceEntries.push({
        mesh,
        index,
        lower,
        key: `${name}:${index}`,
        eye: lower.includes('.eye'),
        // eyeA / eyeB close the left / right eye, i.e. the pair used for blinking
        blink: lower.includes('.eyea') || lower.includes('.eyeb'),
      });
    }
  }
  return faceEntries;
}

let currentEyeHighlight = 0;
let currentEyeScale = 0;

function setFaceUniforms(cheek, forehead, eyeHighlight, eyeScale) {
  for (const mesh of headMeshes()) {
    const toon = mesh.userData.toonMaterial;
    if (!toon || toon.userData?.lapis?.kind !== 'face') continue;
    const floats = toon.userData?.lapis?.floats || {};
    toon.uniforms.uCheekPower.value = cheek ?? (floats._CheekPower || 0);
    toon.uniforms.uForeheadShade.value = forehead ?? (floats._ForeheadShade || 0);
  }
  if (eyeHighlight !== undefined) {
    currentEyeHighlight = eyeHighlight;
    currentModel?.setEyeHighlight(eyeHighlight);
  }
  if (eyeScale !== undefined) {
    currentEyeScale = eyeScale;
    currentModel?.setEyeScale(eyeScale);
  }
}

function getFaceUniforms() {
  for (const mesh of headMeshes()) {
    const toon = mesh.userData.toonMaterial;
    if (!toon || toon.userData?.lapis?.kind !== 'face') continue;
    return {
      cheek: toon.uniforms.uCheekPower.value,
      forehead: toon.uniforms.uForeheadShade.value,
      eyeHighlight: currentEyeHighlight,
      eyeScale: currentEyeScale,
    };
  }
  return { cheek: 0, forehead: 0, eyeHighlight: currentEyeHighlight, eyeScale: currentEyeScale };
}

function mouthStateValue() {
  return document.getElementById('mouthState').value || 'close';
}

function mouthPartValue() {
  return MOUTH_PARTS[mouthStateValue()] ?? 6;
}

// the game keeps the mouth state independent of the facial expression: it
// picks one of the three mouth sets of the active expression, and the neutral
// expression otherwise
function neutralExpression() {
  const list = currentCharacter?.expressions || [];
  return list.find((e) => String(e.id) === '1')
    || list.find((e) => e.blends.some((b) => b[0] >= 4 && b[0] <= 6))
    || null;
}

function expressionBlinkFlag() {
  const entry = (currentCharacter?.expressions || []).find((e) => String(e.id) === String(currentExpressionId));
  return !!((entry || neutralExpression()) || {}).blink;
}

// write `blends` (eFacialParts id + shape letter + 0-100 weight) into a target
// map keyed by the face morph entries
function blendTargets(target, blends, mouthPart) {
  for (const [parts, shape, value] of blends) {
    let prefix = null;
    if (parts === 1) prefix = 'brow';
    else if (parts === 2) prefix = 'eye';
    else if (parts === 3 || parts === mouthPart) prefix = 'mouth';
    if (!prefix) continue;
    const letter = SHAPE_IDS[shape];
    if (!letter) continue;
    const want = `${prefix}${letter}`.toLowerCase();
    for (const entry of faceEntries) {
      if (entry.lower.includes(want)) target.set(entry.key, Math.min(1, value / 100));
    }
  }
}

function startFaceTransition(target, cheek, forehead, eyeHighlight, eyeScale, duration) {
  refreshFaceEntries();
  const from = new Map();
  const to = new Map();
  for (const entry of faceEntries) {
    const current = entry.mesh.morphTargetInfluences?.[entry.index] || 0;
    from.set(entry.key, current);
    // an expression fully describes the face: any morph it does not mention
    // fades back to 0
    const value = target.has(entry.key) ? target.get(entry.key) : 0;
    to.set(entry.key, Math.max(0, Math.min(1, value)));
  }
  const current = getFaceUniforms();
  const cheekTo = cheek === undefined ? current.cheek : cheek;
  const foreheadTo = forehead === undefined ? current.forehead : forehead;
  const eyeHighlightTo = eyeHighlight === undefined ? 0 : eyeHighlight;
  const eyeScaleTo = eyeScale === undefined ? 0 : eyeScale;
  if (duration <= 0) {
    for (const entry of faceEntries) currentModel.setMorphInfluence(entry.mesh, entry.index, to.get(entry.key));
    setFaceUniforms(cheekTo, foreheadTo, eyeHighlightTo, eyeScaleTo);
    faceTransition = null;
    return;
  }
  faceTransition = {
    entries: faceEntries.slice(),
    from,
    to,
    cheekFrom: current.cheek,
    cheekTo,
    foreheadFrom: current.forehead,
    foreheadTo,
    eyeHighlightFrom: current.eyeHighlight,
    eyeHighlightTo,
    eyeScaleFrom: current.eyeScale,
    eyeScaleTo,
    start: performance.now(),
    durationMs: Math.max(16, duration * 1000),
  };
}

function sampleCurve(curve, u) {
  const keys = curve && curve.length >= 2 ? curve : [[0, 1], [0.5, 0], [1, 1]];
  if (u <= keys[0][0]) return keys[0][1];
  for (let i = 1; i < keys.length; i++) {
    const [t1, v1] = keys[i];
    const [t0, v0] = keys[i - 1];
    if (u <= t1) {
      const k = t1 > t0 ? (u - t0) / (t1 - t0) : 0;
      return v0 + (v1 - v0) * k;
    }
  }
  return keys[keys.length - 1][1];
}

function nextBlinkDelay() {
  const settings = currentCharacter?.blink || {};
  const interval = settings.interval > 0 ? settings.interval : 3;
  const threshold = Math.min(Math.max(settings.threshold ?? 0.5, 0), 0.9);
  const jitter = 1 + (Math.random() * 2 - 1) * threshold;
  return Math.max(0.4, interval * jitter);
}

function restoreBlinkWeights() {
  if (!blinkState || !currentModel) return;
  for (const entry of faceEntries) {
    if (!entry.eye) continue;
    const base = blinkState.base.get(entry.key);
    if (base !== undefined) currentModel.setMorphInfluence(entry.mesh, entry.index, base);
  }
}

function updateBlink(dt) {
  if (!blinkEnabled || !currentModel) {
    restoreBlinkWeights();
    blinkState = null;
    return;
  }
  const settings = currentCharacter?.blink || {};
  if (blinkState) {
    blinkState.elapsed += dt;
    const u = Math.min(1, blinkState.elapsed / blinkState.duration);
    const closed = 1 - sampleCurve(settings.curve, u);
    for (const entry of faceEntries) {
      if (!entry.eye) continue;
      const base = blinkState.base.get(entry.key) ?? 0;
      const target = entry.blink ? 1 : 0;
      currentModel.setMorphInfluence(entry.mesh, entry.index, base + (target - base) * closed);
    }
    if (u >= 1) {
      blinkState = null;
      blinkTimer = nextBlinkDelay();
    }
    return;
  }
  if (blinkTimer <= 0) return;
  blinkTimer -= dt;
  if (blinkTimer > 0) return;
  blinkState = {
    elapsed: 0,
    duration: Math.max(0.05, settings.duration || 0.3),
    base: new Map(),
  };
  for (const entry of faceEntries) {
    if (entry.eye) blinkState.base.set(entry.key, entry.mesh.morphTargetInfluences?.[entry.index] || 0);
  }
}

function updateFaceAnimation(now, dt) {
  if (!currentModel) return;
  if (faceTransition) {
    const t = Math.min(1, (now - faceTransition.start) / faceTransition.durationMs);
    for (const entry of faceTransition.entries) {
      const a = faceTransition.from.get(entry.key) ?? 0;
      const b = faceTransition.to.get(entry.key) ?? 0;
      currentModel.setMorphInfluence(entry.mesh, entry.index, a + (b - a) * t);
    }
    setFaceUniforms(
      faceTransition.cheekFrom + (faceTransition.cheekTo - faceTransition.cheekFrom) * t,
      faceTransition.foreheadFrom + (faceTransition.foreheadTo - faceTransition.foreheadFrom) * t,
      faceTransition.eyeHighlightFrom + (faceTransition.eyeHighlightTo - faceTransition.eyeHighlightFrom) * t,
      faceTransition.eyeScaleFrom + (faceTransition.eyeScaleTo - faceTransition.eyeScaleFrom) * t,
    );
    if (t >= 1) {
      faceTransition = null;
      blinkTimer = blinkEnabled ? nextBlinkDelay() : 0;
      rebuildMorphUI();
    }
    return;
  }
  updateBlink(dt);
}

function expressionInfo(entry) {
  const parts = [`#${entry.id} ${expressionName(entry.id)}`];
  if (entry.cheek) parts.push(`腮红 ${entry.cheek}`);
  if (entry.forehead) parts.push(`额头阴影 ${entry.forehead}`);
  if (entry.eyeHighlight) parts.push(`眼部高光 ${entry.eyeHighlight}`);
  if (entry.eyeScale) parts.push(`眼缩放 ${entry.eyeScale}`);
  parts.push(entry.blink && autoBlink ? '自动眨眼' : '不眨眼');
  return parts.join(' · ');
}

function applyExpression(id, { animate = true } = {}) {
  if (!currentModel) return;
  const entry = (currentCharacter?.expressions || []).find((e) => String(e.id) === String(id));
  refreshFaceEntries();

  const mouthPart = mouthPartValue();
  const target = new Map();
  if (entry) {
    blendTargets(target, entry.blends, mouthPart);
  } else {
    // no preset: rest face, but keep the mouth control working with the
    // neutral expression's mouth shapes
    const neutral = neutralExpression();
    if (neutral) {
      blendTargets(
        target,
        neutral.blends.filter(([parts]) => parts === 3 || parts === mouthPart),
        mouthPart,
      );
    }
  }

  const duration = animate ? (entry?.transition ?? FACE_TRANSITION_DEFAULT) : 0;
  startFaceTransition(
    target,
    entry ? entry.cheek || 0 : 0,
    entry ? entry.forehead || 0 : 0,
    entry ? entry.eyeHighlight || 0 : 0,
    entry ? entry.eyeScale || 0 : 0,
    duration,
  );

  blinkEnabled = autoBlink && !!((entry || neutralExpression()) || {}).blink;
  blinkState = null;
  blinkTimer = faceTransition || !blinkEnabled ? 0 : nextBlinkDelay();

  document.getElementById('expressionInfo').textContent = entry
    ? expressionInfo(entry)
    : expressionSummary();

  if (!faceTransition) rebuildMorphUI();
}

// re-apply the current face state after the model or one of its parts changed
function refreshFace() {
  if (!currentModel) return;
  applyExpression(currentExpressionId, { animate: false });
  if (!currentExpressionId) {
    // a freshly loaded face starts at rest; keep the panel summary visible
    document.getElementById('expressionInfo').textContent = expressionSummary();
  }
}

function buildExpressionUI(character) {
  const select = document.getElementById('expressionSelect');
  const reset = document.getElementById('resetExpression');
  select.innerHTML = '';
  const none = document.createElement('option');
  none.value = '';
  none.textContent = '— 无（默认表情）—';
  select.append(none);
  const list = character?.expressions || [];
  for (const entry of list) {
    const option = document.createElement('option');
    option.value = String(entry.id);
    option.textContent = `${expressionName(entry.id)} (#${entry.id})`;
    select.append(option);
  }
  select.disabled = !list.length;
  reset.disabled = !list.length;
  select.value = '';
  document.getElementById('expressionInfo').textContent = expressionSummary(character);
}

// ---------------------------------------------------------------- UI: body type
function cloneScale(scale) {
  if (!scale) return null;
  return {
    name: scale.name || '',
    ratio: scale.ratio || 1,
    isLoli: !!scale.isLoli,
    bones: (scale.bones || []).map((b) => ({ name: b.name, scale: [...b.scale] })),
    breast: { ...(scale.breast || { up: 0, down: 0, larger: 0, smaller: 0 }) },
  };
}

function applyBodyType() {
  if (!currentModel) return;
  currentModel.applyBodyType(bodyScale);
}

function bodySlider(host, label, { min, max, step, value, format, onInput }) {
  const row = document.createElement('label');
  row.className = 'slider-row';
  const caption = document.createElement('span');
  caption.textContent = label;
  const input = document.createElement('input');
  input.type = 'range';
  input.min = String(min);
  input.max = String(max);
  input.step = String(step);
  input.value = String(value);
  const out = document.createElement('output');
  const show = (v) => { out.textContent = format(v); };
  show(value);
  input.addEventListener('input', () => {
    const v = Number(input.value);
    show(v);
    onInput(v);
    applyBodyType();
  });
  row.append(caption, input, out);
  host.append(row);
  return { input, show };
}

function buildBodyUI(character) {
  const host = document.getElementById('bodyControls');
  const reset = document.getElementById('resetBodyType');
  if (!host) return;
  host.innerHTML = '';
  bodyScale = cloneScale(character?.scale);
  const hasData = !!bodyScale;

  reset.disabled = !hasData;
  for (const el of host.querySelectorAll('input')) el.disabled = !hasData;
  if (!hasData) return;

  const inputs = [];
  inputs.push(bodySlider(host, '身高比例', {
    min: 0.7, max: 1.3, step: 0.001,
    value: bodyScale.ratio,
    format: (v) => `×${v.toFixed(3)}`,
    onInput: (v) => { bodyScale.ratio = v; },
  }));

  for (const bone of bodyScale.bones) {
    inputs.push(bodySlider(host, bone.name.replace(/^Bip001_/, ''), {
      min: 0.6, max: 1.4, step: 0.001,
      value: bone.scale[0],
      format: (v) => `×${v.toFixed(3)}`,
      onInput: (v) => { bone.scale = [v, v, v]; },
    }));
  }

  const breastRows = [
    ['up', '胸部 Up'],
    ['down', '胸部 Down'],
    ['larger', '胸部 Larger'],
    ['smaller', '胸部 Smaller'],
  ];
  for (const [key, label] of breastRows) {
    inputs.push(bodySlider(host, label, {
      min: 0, max: 100, step: 1,
      value: bodyScale.breast[key] ?? 0,
      format: (v) => `${Math.round(v)}`,
      onInput: (v) => { bodyScale.breast[key] = v; },
    }));
  }
}

// ---------------------------------------------------------------- UI: info
function buildInfoUI(character) {
  const stats = currentModel ? currentModel.stats() : {};
  const materials = currentModel ? currentModel.materials() : {};
  const host = document.getElementById('modelInfo');
  const loaded = currentModel ? [...currentModel.parts.entries()] : [];
  const rows = [
    ['角色', `${character.short} / ${character.label}`],
    ['已载入部件', loaded.map(([slot, p]) => `${SLOT_LABELS[slot] || slot}: ${p.key}`).join('<br>')],
  ];
  const scale = character.scale;
  if (scale) {
    const breast = scale.breast || {};
    const breastText = ['up', 'down', 'larger', 'smaller']
      .map((k) => `${k} ${breast[k] ?? 0}`)
      .join(' / ');
    rows.push([
      '体型（ScaleSettings）',
      `${scale.name || '-'} · ×${(scale.ratio || 1).toFixed(3)}${scale.isLoli ? ' · loli' : ''}<br>` +
        `${(scale.bones || []).map((b) => `${b.name.replace('Bip001_', '')} ×${b.scale[0].toFixed(3)}`).join('<br>') || '—'}<br>` +
        `breast ${breastText}`,
    ]);
  }
  rows.push(
    ['骨骼节点（合计）', stats.bones ?? '-'],
    ['顶点', (stats.vertices ?? 0).toLocaleString()],
    ['三角面', (stats.triangles ?? 0).toLocaleString()],
    ['文件大小', `${((stats.bytes ?? 0) / 1024 / 1024).toFixed(2)} MB`],
  );
  host.innerHTML = rows
    .map(([k, v]) => `<div class="info-row"><span>${k}</span><b>${v}</b></div>`)
    .join('');
  const matHtml = Object.entries(materials)
    .map(([name, desc]) => `<div class="material-chip">${name}<span>${desc.shader || ''}</span></div>`)
    .join('');
  host.insertAdjacentHTML('beforeend', `<h4>材质 / MATERIALS</h4>${matHtml || '<div>—</div>'}`);
}

// ---------------------------------------------------------------- UI: catalog
function buildCharacterList() {
  const host = document.getElementById('characterList');
  host.innerHTML = '';
  const teamNames = new Map((manifest.teams || []).map((team) => [team.id, team.name]));

  let section = null;
  let list = null;
  let teamId;
  for (const character of manifest.characters) {
    if (!section || teamId !== character.team) {
      teamId = character.team;
      const teamName = teamNames.get(teamId) || '其他';
      section = document.createElement('section');
      section.className = 'unit-group';
      section.dataset.team = teamName.toLowerCase();

      const heading = document.createElement('div');
      heading.className = 'unit-title';
      heading.textContent = teamName;
      section.append(heading);

      list = document.createElement('div');
      list.className = 'unit-chars';
      section.append(list);
      host.append(section);
    }

    const button = document.createElement('button');
    button.className = 'char-item';
    button.dataset.short = character.short;
    button.dataset.search = `${character.label} ${character.short}`.toLowerCase();
    button.innerHTML = `<b>${character.label}</b><span>${character.short}</span>`;
    button.addEventListener('click', () => loadCharacter(character));
    list.append(button);
  }
}

function filterCharacters(query) {
  const q = query.trim().toLowerCase();
  document.querySelectorAll('.unit-group').forEach((group) => {
    const unitHit = !q || (group.dataset.team || '').includes(q);
    let visible = 0;
    group.querySelectorAll('.char-item').forEach((item) => {
      const hit = unitHit || (item.dataset.search || '').includes(q);
      item.style.display = hit ? '' : 'none';
      if (hit) visible += 1;
    });
    group.style.display = visible ? '' : 'none';
  });
}

// ---------------------------------------------------------------- skeleton
function refreshSkeleton() {
  const toggle = document.getElementById('skeletonToggle');
  if (skeletonHelper) {
    skeletonHelper.removeFromParent();
    skeletonHelper.dispose?.();
    skeletonHelper = null;
  }
  if (!currentModel || !toggle.checked) return;
  // SkeletonHelper keeps `matrix = root.matrixWorld` by reference, so it must
  // live in world space (scene child) and not below the rotating pivot.
  skeletonHelper = new THREE.SkeletonHelper(currentModel.root);
  skeletonHelper.material.transparent = true;
  skeletonHelper.material.opacity = 0.9;
  skeletonHelper.material.depthTest = false;
  skeletonHelper.material.depthWrite = false;
  skeletonHelper.renderOrder = 10;
  scene.add(skeletonHelper);
}

// ---------------------------------------------------------------- animations
function animationCategoryLabel(id) {
  return CATEGORY_LABELS[id] || id;
}

function ensureAnimations() {
  if (!animLoading) {
    animLoading = (async () => {
      try {
        await animLibrary.load();
        animPlayer.setLibrary(animLibrary);
        if (currentModel) currentModel.setAnimationBones(animLibrary.bones);
        buildAnimCategories();
        renderAnimList();
        syncAnimControls();
      } catch (error) {
        console.error(error);
        animLoading = null;
        setStatus(`动作清单加载失败：${error?.message || error}`);
      }
    })();
  }
  return animLoading;
}

function buildAnimCategories() {
  const preferred = ['other', 'favor', 'favor_like'];
  const rank = (id) => {
    const index = preferred.indexOf(id);
    return index < 0 ? 99 : index;
  };
  const categories = [...animLibrary.categories].sort(
    (a, b) => rank(a) - rank(b) || a.localeCompare(b)
  );
  animCategoryEl.innerHTML = '';
  for (const id of categories) {
    const option = document.createElement('option');
    option.value = id;
    const count = animLibrary.groups.get(id)?.length || 0;
    option.textContent = `${animationCategoryLabel(id)} · ${count}`;
    animCategoryEl.appendChild(option);
  }
  if (!categories.includes(animCategory)) animCategory = categories[0] || '';
  animCategoryEl.value = animCategory;
}

function renderAnimList() {
  if (!animLibrary.index) return;
  animListEl.innerHTML = '';
  const entries = (animLibrary.groups.get(animCategory) || []).filter(
    (entry) => !animQuery || entry.name.toLowerCase().includes(animQuery)
  );
  if (!entries.length) {
    const empty = document.createElement('div');
    empty.className = 'body-note';
    empty.textContent = '没有匹配的动作';
    animListEl.appendChild(empty);
    return;
  }
  for (const entry of entries) {
    const button = document.createElement('button');
    button.type = 'button';
    button.className = 'anim-item';
    button.dataset.file = entry.file;
    if (animPlayer.entry && animPlayer.entry.file === entry.file) button.classList.add('active');
    const label = document.createElement('span');
    label.textContent = entry.name;
    const duration = document.createElement('small');
    duration.textContent = `${entry.length.toFixed(2)}s`;
    button.append(label, duration);
    button.addEventListener('click', () => playAnimation(entry));
    animListEl.appendChild(button);
  }
}

function markActiveAnim() {
  const file = animPlayer.entry?.file;
  animListEl.querySelectorAll('.anim-item').forEach((item) => {
    item.classList.toggle('active', !!file && item.dataset.file === file);
  });
}

function syncAnimControls() {
  animPlayingEl.checked = animPlayer.playing;
  animLoopEl.checked = animPlayer.loop;
  animSpeedEl.value = String(animPlayer.speed);
  animSpeedOut.textContent = animPlayer.speed.toFixed(2);
  const has = !!animPlayer.clip;
  animPlayingEl.disabled = !has;
  animSeekEl.disabled = !has;
  if (!has) {
    animSeekEl.value = '0';
    animTimeOut.textContent = '—';
  }
}

async function applyWeaponPose(entry) {
  if (!entry || !entry.pose) {
    if (autoWeaponAnim && animPlayer.entry?.file === autoWeaponAnim) {
      animPlayer.stop();
      markActiveAnim();
      syncAnimControls();
    }
    autoWeaponAnim = null;
    return;
  }
  await ensureAnimations();
  if (!animLibrary.index || !currentModel) return;
  const clip = animLibrary.index.clips.find(
    (c) => c.name.toLowerCase() === entry.pose.toLowerCase()
  );
  if (!clip) return;
  autoWeaponAnim = clip.file;
  await playAnimation(clip, { autoWeapon: true });
}

async function playAnimation(entry, { autoWeapon = false } = {}) {
  if (!currentModel) return;
  if (!autoWeapon) autoWeaponAnim = null;
  setStatus(`载入动作 ${entry.name}…`);
  try {
    await animPlayer.play(entry);
    setStatus('');
    markActiveAnim();
    syncAnimControls();
  } catch (error) {
    console.error(error);
    setStatus(`动作加载失败：${error?.message || error}`);
  }
}

animPlayer.onTime = (time, length, playing) => {
  // playing state changes (end of a one-shot) should show up immediately
  animPlayingEl.checked = playing;
  const now = performance.now();
  if (now - animUiTime < 80) return;
  animUiTime = now;
  if (length > 0) {
    animSeekEl.value = String(time / length);
    animTimeOut.textContent = `${time.toFixed(2)} / ${length.toFixed(2)}s`;
  }
};

animCategoryEl.addEventListener('change', () => {
  animCategory = animCategoryEl.value;
  renderAnimList();
});

animSearchEl.addEventListener('input', () => {
  animQuery = animSearchEl.value.trim().toLowerCase();
  renderAnimList();
});

animPlayingEl.addEventListener('change', () => {
  if (animPlayingEl.checked && animPlayer.clip && animPlayer.time >= animPlayer.clip.length - 1e-3) {
    animPlayer.time = 0;
  }
  animPlayer.playing = animPlayingEl.checked;
});

animLoopEl.addEventListener('change', () => {
  animPlayer.loop = animLoopEl.checked;
});

animSpeedEl.addEventListener('input', () => {
  animPlayer.speed = Number(animSpeedEl.value);
  animSpeedOut.textContent = animPlayer.speed.toFixed(2);
});

animSeekEl.addEventListener('input', () => {
  if (!animPlayer.clip) return;
  animPlayer.seek(Number(animSeekEl.value) * animPlayer.length);
  springSystem.reset();
});

const windStrengthEl = document.getElementById('windStrength');
const windStrengthOut = document.getElementById('windStrengthOut');
const windAzimuthEl = document.getElementById('windAzimuth');
const windAzimuthOut = document.getElementById('windAzimuthOut');

function syncWindUI() {
  const s = Number(windStrengthEl?.value || 0);
  const az = Number(windAzimuthEl?.value || 25);
  springSystem.setWind(s, az);
  if (windStrengthOut) windStrengthOut.textContent = `${Math.round(s * 100)}%`;
  if (windAzimuthOut) windAzimuthOut.textContent = `${az}°`;
}
windStrengthEl?.addEventListener('input', syncWindUI);
windAzimuthEl?.addEventListener('input', syncWindUI);
syncWindUI();

document.getElementById('resetPhysics')?.addEventListener('click', () => {
  if (windStrengthEl) windStrengthEl.value = '0';
  if (windAzimuthEl) windAzimuthEl.value = '25';
  syncWindUI();
  springSystem.reset();
});

document.getElementById('resetAnim').addEventListener('click', () => {
  autoWeaponAnim = null;
  animPlayer.stop();
  markActiveAnim();
  syncAnimControls();
});

// ---------------------------------------------------------------- controls
document.querySelectorAll('.tab').forEach((tab) => {
  tab.addEventListener('click', () => {
    document.querySelectorAll('.tab').forEach((t) => t.classList.toggle('active', t === tab));
    document.querySelectorAll('.tab-panel').forEach((panel) => {
      panel.classList.toggle('active', panel.dataset.panel === tab.dataset.tab);
    });
    if (tab.dataset.tab === 'anim') ensureAnimations();
  });
});

document.getElementById('outlineToggle').addEventListener('change', (e) => {
  lightState.outline = e.target.checked;
  currentModel?.setOutline(e.target.checked);
});

document.getElementById('physicsToggle')?.addEventListener('change', (e) => {
  springSystem.setEnabled(e.target.checked);
});

document.getElementById('wireframeToggle').addEventListener('change', (e) => {
  currentModel?.setWireframe(e.target.checked);
});

document.getElementById('resetBodyType').addEventListener('click', () => {
  if (!currentCharacter?.scale) return;
  buildBodyUI(currentCharacter);
  applyBodyType();
});

document.getElementById('skeletonToggle').addEventListener('change', refreshSkeleton);

document.getElementById('resetView').addEventListener('click', resetView);

document.querySelectorAll('[data-focus-face]').forEach((btn) => {
  btn.addEventListener('click', focusFaceView);
});

document.getElementById('search').addEventListener('input', (e) => filterCharacters(e.target.value));

document.getElementById('turntableToggle').addEventListener('change', (e) => {
  turntable = e.target.checked;
});

document.getElementById('resetMorphs').addEventListener('click', () => {
  if (!currentModel) return;
  currentExpressionId = '';
  document.getElementById('expressionSelect').value = '';
  applyExpression('');
});

document.getElementById('expressionSelect').addEventListener('change', (e) => {
  currentExpressionId = e.target.value;
  applyExpression(currentExpressionId);
});

document.getElementById('mouthState').addEventListener('change', () => {
  applyExpression(currentExpressionId);
});

document.getElementById('blinkToggle').addEventListener('change', (e) => {
  autoBlink = e.target.checked;
  blinkEnabled = autoBlink && expressionBlinkFlag();
  if (!blinkEnabled) {
    restoreBlinkWeights();
    blinkState = null;
    blinkTimer = 0;
  } else if (!blinkState && !faceTransition) {
    blinkTimer = nextBlinkDelay();
  }
  const entry = (currentCharacter?.expressions || []).find((x) => String(x.id) === String(currentExpressionId));
  if (entry) document.getElementById('expressionInfo').textContent = expressionInfo(entry);
});

document.getElementById('resetExpression').addEventListener('click', () => {
  currentExpressionId = '';
  document.getElementById('expressionSelect').value = '';
  applyExpression('');
});

const bindSlider = (id, formatter, handler) => {
  const input = document.getElementById(id);
  const out = document.getElementById(`${id}Out`);
  const update = () => {
    if (out) out.textContent = formatter(Number(input.value));
    handler(Number(input.value));
  };
  input.addEventListener('input', update);
  update();
};

bindSlider('lightAzimuth', (v) => `${v}°`, () => setDirectionFromAngles(
  Number(document.getElementById('lightAzimuth').value),
  Number(document.getElementById('lightElevation').value)
));
bindSlider('lightElevation', (v) => `${v}°`, () => setDirectionFromAngles(
  Number(document.getElementById('lightAzimuth').value),
  Number(document.getElementById('lightElevation').value)
));
bindSlider('lightIntensity', (v) => v.toFixed(2), (v) => {
  lightState.intensity = v;
  updateLight();
  syncLightUniforms();
});
bindSlider('ambient', (v) => v.toFixed(2), (v) => {
  lightState.ambient.setRGB(v, v, v * 1.04);
  updateLight();
});
bindSlider('rampSoftness', (v) => v.toFixed(2), (v) => {
  lightState.rampSoftness = v;
  syncLightUniforms();
});
bindSlider('shadeStrength', (v) => v.toFixed(2), (v) => {
  lightState.shade = v;
  syncLightUniforms();
});
bindSlider('aoStrength', (v) => v.toFixed(2), (v) => {
  lightState.ao = v;
  syncLightUniforms();
});
bindSlider('rim', (v) => v.toFixed(2), (v) => {
  lightState.rim = v;
  syncLightUniforms();
});
bindSlider('sceneRim', (v) => v.toFixed(2), (v) => {
  lightState.sceneRim = v;
  syncLightUniforms();
});
bindSlider('exposure', (v) => v.toFixed(2), (v) => {
  renderer.toneMappingExposure = v;
});
bindSlider('outlineWidth', (v) => v.toFixed(2), (v) => {
  lightState.outlineScale = v;
  currentModel?.setOutlineWidth(v);
});

const shaderLODEl = document.getElementById('shaderLOD');
if (shaderLODEl) {
  shaderLODEl.addEventListener('change', (e) => {
    const lod = Number(e.target.value) || 400;
    lightState.shaderLOD = lod;
    syncLightUniforms();
    currentModel?.setShaderLOD(lod);
  });
}

const shadowModeEl = document.getElementById('shadowMode');
if (shadowModeEl) {
  shadowModeEl.addEventListener('change', (e) => {
    applyShadowMode(e.target.value);
  });
}

const pixelLightEl = document.getElementById('pixelLightToggle');
if (pixelLightEl) {
  pixelLightEl.addEventListener('change', (e) => {
    lightState.pixelLightEnabled = e.target.checked;
    syncLightUniforms();
  });
}

// render panel defaults live in the markup (`value` attributes), so restoring
// them is just re-dispatching `input` on every slider
const RENDER_SLIDERS = [
  'lightAzimuth',
  'lightElevation',
  'lightIntensity',
  'ambient',
  'rampSoftness',
  'shadeStrength',
  'aoStrength',
  'rim',
  'sceneRim',
  'outlineWidth',
  'exposure',
];

document.getElementById('resetRender').addEventListener('click', () => {
  for (const id of RENDER_SLIDERS) {
    const input = document.getElementById(id);
    if (!input) continue;
    input.value = input.defaultValue;
    input.dispatchEvent(new Event('input', { bubbles: true }));
  }
  if (shaderLODEl) {
    shaderLODEl.value = '400';
    shaderLODEl.dispatchEvent(new Event('change', { bubbles: true }));
  }
  if (shadowModeEl) {
    shadowModeEl.value = 'realtime';
    shadowModeEl.dispatchEvent(new Event('change', { bubbles: true }));
  }
  if (pixelLightEl) {
    pixelLightEl.checked = false;
    pixelLightEl.dispatchEvent(new Event('change', { bubbles: true }));
  }
});

// ---------------------------------------------------------------- resize
function resize() {
  const width = window.innerWidth;
  const height = window.innerHeight;
  renderer.setSize(width, height, false);
  camera.aspect = width / height;
  camera.updateProjectionMatrix();
  setFrameUniforms(performance.now() / 1000, camera.aspect);
}
window.addEventListener('resize', resize);
resize();

// ---------------------------------------------------------------- loop
window.__lapis = {
  get camera() { return camera; },
  get controls() { return controls; },
  get pivot() { return pivot; },
  get model() { return currentModel; },
  get character() { return currentCharacter; },
  get manifest() { return manifest; },
  get faceTransition() { return faceTransition; },
  get blinkInfo() { return { enabled: blinkEnabled, timer: blinkTimer, active: !!blinkState, state: blinkState }; },
  get animation() { return animPlayer; },
  get animations() { return animLibrary; },
  get spring() { return springSystem; },
  updateFaceAnimation,
  lightState,
  renderer,
  scene,
  THREE,
};

let lastTime = performance.now();
let frames = 0;
let fpsAccum = 0;

function animate(now) {
  requestAnimationFrame(animate);
  const dt = Math.min((now - lastTime) / 1000, 0.1);
  lastTime = now;

  if (turntable && currentModel) {
    pivot.rotation.y += dt * 0.18;
  }

  animPlayer.update(dt);
  springSystem.update(dt);
  controls.update();
  updateFaceAnimation(now, dt);
  setFrameUniforms(now / 1000, camera.aspect);
  // SkeletonHelper refreshes its geometry from bone matrixWorld inside
  // updateMatrixWorld(); there is no update() method in this three version.
  renderer.render(scene, camera);

  frames += 1;
  fpsAccum += dt;
  if (fpsAccum >= 0.5) {
    fpsEl.textContent = `${Math.round(frames / fpsAccum)} FPS`;
    frames = 0;
    fpsAccum = 0;
  }
}

// ---------------------------------------------------------------- boot
async function boot() {
  let response;
  try {
    response = await fetch('models/manifest.json');
    if (!response.ok) throw new Error(`manifest: ${response.status}`);
  } catch (error) {
    console.error(error);
    setLoading(true, '未找到模型清单：请先运行 python tools/build_parts_catalog.py 与 export_parts.py');
    return;
  }
  manifest = await response.json();
  buildCharacterList();
  const first = manifest.characters[0];
  if (first) await loadCharacter(first);
  setLoading(false);
  updateLight();
  requestAnimationFrame(animate);
}

boot().catch((error) => {
  console.error(error);
  setLoading(true, `初始化失败：${error.message}`);
});
