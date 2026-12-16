import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { CharacterModel, lightState, syncLightUniforms, setFrameUniforms } from './model.js';
import { initAnimationPanel } from './animation-panel.js';
import { attachFace, refreshFace, updateFaceAnimation, faceState } from './face.js';
import { SpringSystem } from './spring.js';
import { initScenes } from './scenes.js';
import { updateShow } from './stage-show.js';

const canvas = document.getElementById('view');
const renderer = new THREE.WebGLRenderer({ canvas, antialias: true, alpha: true, powerPreference: 'high-performance' });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFShadowMap;
renderer.toneMapping = THREE.NeutralToneMapping;
renderer.toneMappingExposure = 1.0;
renderer.outputColorSpace = THREE.SRGBColorSpace;

const scene = new THREE.Scene();

// Battle sky domes extend several hundred units beyond the character.
const camera = new THREE.PerspectiveCamera(32, 1, 0.05, 1000);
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
// The shadow camera targets the torso, so it also needs room below the target.
keyLight.shadow.camera.top = 1.5;
keyLight.shadow.camera.bottom = -1.5;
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
  geoShadow.visible = isGeometric && pivot.visible;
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
let loadToken = 0;

const springSystem = new SpringSystem();

const loading = document.getElementById('loading');
const loadingText = loading.querySelector('.loading-text');
const modelNameEl = document.getElementById('modelName');
const modelSubEl = document.getElementById('modelSub');
const fpsEl = document.getElementById('fps');
const partStatusEl = document.getElementById('partStatus');
const slotListEl = document.getElementById('slotList');
const animations = initAnimationPanel(springSystem, setStatus);

// ---------------------------------------------------------------- helpers
function setLoading(visible, text = '正在载入模型…') {
  loadingText.textContent = text;
  loading.classList.toggle('hidden', !visible);
}

let statusVersion = 0;
function setStatus(text) {
  const version = ++statusVersion;
  partStatusEl.textContent = text;
  // A slower request must not overwrite a newer operation's message.
  return (message = '') => {
    if (version === statusVersion) partStatusEl.textContent = message;
  };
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
  animations.attach(null);
  springSystem.attach(null);
  if (currentModel) {
    currentModel.dispose();
    currentModel = null;
  }
}

function refreshModelView() {
  currentModel.setWireframe(document.getElementById('wireframeToggle').checked);
  refreshSkeleton();
  buildInfoUI(currentCharacter);
}

// slot lists store part keys; merge the metadata table for display / loading
function slotEntries(character, slot) {
  const list = character?.slots?.[slot] || [];
  return list.map((entry) => {
    const key = typeof entry === 'string' ? entry : entry.key;
    return { key, ...(character.parts?.[key] || {}) };
  });
}

// ---------------------------------------------------------------- load
async function loadCharacter(indexEntry) {
  const token = ++loadToken;
  setLoading(true, `载入 ${indexEntry.label}…`);
  const model = new CharacterModel();
  try {
    let character = indexEntry;
    if (!character.slots) {
      const response = await fetch(`models/${indexEntry.file}`);
      if (!response.ok) throw new Error(`character: ${response.status}`);
      character = { ...indexEntry, ...(await response.json()) };
      if (token !== loadToken) return;
    }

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
      selections.map(({ slot, entry }) => model.setPart(slot, entry))
    );
    if (token !== loadToken) return;
    const failed = [];
    results.forEach((res, i) => {
      if (res.status === 'rejected') {
        failed.push(SLOT_LABELS[selections[i].slot] || selections[i].slot);
        console.warn('part failed', selections[i].slot, res.reason);
      }
    });

    if (!model.parts.size) throw new Error(`${character.label} 没有可显示的部件`);

    // Keep the visible model and its controls together until the replacement is ready.
    clearModel();
    currentCharacter = character;
    currentModel = model;
    pivot.add(model.root);
    resetView();
    modelNameEl.textContent = character.label;
    buildBodyUI(character);
    applyBodyType();
    animations.attach(currentModel);
    springSystem.attach(currentModel);
    buildSlotUI(character);
    attachFace(currentModel, character, manifest.expressions);
    refreshModelView();
    document.querySelectorAll('.char-item').forEach((el) => {
      el.classList.toggle('active', el.dataset.short === character.short);
    });
    setStatus(failed.length ? `部件载入失败：${failed.join('、')}` : '');
  } catch (error) {
    if (token !== loadToken) return;
    console.error(error);
    if (!currentModel) modelNameEl.textContent = '载入失败';
    setStatus(String(error?.message || error));
  } finally {
    if (model !== currentModel) model.dispose();
    if (token === loadToken) setLoading(false);
  }
}

async function selectPart(slot, entry, select) {
  const model = currentModel;
  if (!model) return;
  const finish = setStatus(`载入${SLOT_LABELS[slot] || slot}…`);
  try {
    const changed = await model.setPart(slot, entry);
    if (!changed || model !== currentModel) return;
    applyBodyType();
    springSystem.rebuild();
    if (slot === 'Head') refreshFace();
    refreshModelView();
    finish();
    if (slot === 'Weapon') {
      await animations.applyWeaponPose(entry);
    }
  } catch (error) {
    if (model !== currentModel) return;
    select.value = model.getPart(slot)?.key ?? '';
    console.error(error);
    finish(`加载失败：${error?.message || error}`);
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
      selectPart(slot, items.find(item => item.key === key) ?? null, select);
    });

    row.append(head, select);
    slotListEl.append(row);
  }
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
  modelSubEl.textContent = `${character.short} · ${currentModel.parts.size} 部件`;
  const stats = currentModel.stats();
  const materials = currentModel.materials();
  const host = document.getElementById('modelInfo');
  const loaded = [...currentModel.parts];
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
  skeletonHelper.visible = pivot.visible;
}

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

// ---------------------------------------------------------------- controls
document.querySelectorAll('.tab').forEach((tab) => {
  tab.addEventListener('click', () => {
    document.querySelectorAll('.tab').forEach((t) => t.classList.toggle('active', t === tab));
    document.querySelectorAll('.tab-panel').forEach((panel) => {
      panel.classList.toggle('active', panel.dataset.panel === tab.dataset.tab);
    });
    if (tab.dataset.tab === 'anim') animations.ensureAnimations();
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

document.querySelector('[data-tab="scene"]').addEventListener('click', () => {
  initScenes(scene, ground, ring, bindSlider);
}, { once: true });

document.getElementById('sceneOnly').addEventListener('change', (e) => {
  pivot.visible = !e.target.checked;
  if (skeletonHelper) skeletonHelper.visible = pivot.visible;
  geoShadow.visible = pivot.visible && shadowModeEl.value === 'geometric';
  controls.maxDistance = pivot.visible ? 7 : 35;
});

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
  get faceTransition() { return faceState().transition; },
  get blinkInfo() { return faceState().blink; },
  animation: animations.player,
  animations: animations.library,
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
  const elapsed = Math.max(0, (now - lastTime) / 1000);
  const dt = Math.min(elapsed, 0.1);
  lastTime = now;

  if (turntable && currentModel) {
    pivot.rotation.y += dt * 0.18;
  }

  animations.player.update(dt);
  springSystem.update(dt);
  updateShow(dt);
  controls.update();
  updateFaceAnimation(now, dt);
  setFrameUniforms(now / 1000, camera.aspect);
  // SkeletonHelper refreshes its geometry from bone matrixWorld inside
  // updateMatrixWorld(); there is no update() method in this three version.
  renderer.render(scene, camera);

  frames += 1;
  fpsAccum += elapsed;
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
  else setLoading(false);
  updateLight();
  requestAnimationFrame(animate);
}

boot().catch((error) => {
  console.error(error);
  setLoading(true, `初始化失败：${error.message}`);
});
