import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { createShow, selectShow } from './stage-show.js';
import { disposeAsset } from './resources.js';

const base = 'models/scenes';
const loader = new GLTFLoader();
const presets = {
  bg105: { label: '接待室', sceneYaw: -30, sceneY: 0.02 },
  bg106: { label: '餐厅', sceneX: 3, sceneZ: 6, sceneYaw: 10 },
  bg107: { label: '书房', sceneY: 0.01 },
  bg108: { label: '棋盘', sceneZ: -1.5 },
  bg200: { label: '街道 · 日', sceneY: 0.01 },
  bg200b: { label: '街道 · 夜', sceneY: 0.03 },
  bg402: { sceneZ: -1.5 },
  bg412: { sceneX: -3, sceneY: 0.08 },
  bg423_02: { sceneX: -2, sceneZ: 3, sceneY: -0.02, sceneYaw: 180 },
  bg424: { sceneYaw: -90 },
  bg434: { sceneX: 3, sceneY: 0.05 },
  bg436: { sceneZ: -4 },
  bg445a: { sceneZ: -4 },
  bg449c: { sceneY: -2 },
  // Match MUSIC_#### to SongSubtitleData.Bank (MUSIC_CD_####) → Team → CharacterTeam.
  bg301: { label: 'supernova' },
  bg302_mix: { label: 'IV KLORE' },
  bg303: { label: '白模（无贴图）', sceneY: -0.01 },
  bg304: { label: 'この花は乙女' },
  bg305: { label: 'シュガーポケッツ', sceneY: 0.01 },
  bg306: { label: 'Sadistic★Candy' },
  bg307: { label: 'Ray', sceneY: 0.02 },
  bg2004: { label: 'LiGHTs' },
};

async function loadScene(id) {
  const { scene, parser, userData } = await loader.loadAsync(`${base}/${id}.glb`);
  const materials = new Set();
  scene.traverse((node) => {
    if (!node.isMesh) return;
    materials.add(node.material);
    const attrs = node.geometry.attributes;
    if (!attrs.uv1 && attrs.uv) node.geometry.setAttribute('uv1', attrs.uv);
  });
  try {
    for (const mat of materials) {
      const { lightMap, additive, scroll, mask, maskTransform } = mat.userData;
      mat.userData.tint = mat.color.clone();
      if (scroll && mat.map) mat.map = mat.map.clone();
      if (mask != null) {
        mat.alphaMap = (await parser.getDependency('texture', mask)).clone();
        mat.alphaMap.repeat.fromArray(maskTransform);
        mat.alphaMap.offset.fromArray(maskTransform, 2);
      }
      if (lightMap != null) {
        mat.lightMap = await parser.getDependency('texture', lightMap);
        mat.lightMap.channel = 1;
        // MeshBasicMaterial includes 1/pi. Unity's baked maps use mid-grey as neutral.
        mat.lightMapIntensity = 2 * Math.PI;
      }
      if (additive) mat.blending = THREE.AdditiveBlending;
    }
    if (userData.skyFaces) {
      const faces = await Promise.all(userData.skyFaces.map(i => parser.getDependency('texture', i)));
      scene.background = new THREE.CubeTexture(faces.map(face => face.image));
      scene.background.colorSpace = THREE.SRGBColorSpace;
      scene.background.needsUpdate = true;
    }
    const show = userData.show ? await createShow(scene, parser, userData.show, materials) : null;
    return { scene, materials, id, show };
  } catch (error) {
    disposeAsset(scene);
    throw error;
  }
}

export async function initScenes(world, ground, ring, bindSlider) {
  const select = document.getElementById('sceneSelect');
  const status = document.getElementById('sceneStatus');
  const controls = document.getElementById('sceneControls');
  const sceneOnly = document.getElementById('sceneOnly');
  const stage = new THREE.Group();
  world.add(stage);
  const studio = ground.material;
  const shadow = new THREE.ShadowMaterial({ opacity: 0.38, depthWrite: false });
  let current = null;
  let token = 0;

  // Offset the prefab before rotating it so the selected floor point stays under the feet.
  const inputs = ['Yaw', 'X', 'Z', 'Y', 'Brightness'].map((key) => {
    const id = `scene${key}`;
    bindSlider(id, (v) => key === 'Yaw' ? `${v}°` : v.toFixed(2), (v) => {
      if (!current) return;
      if (key === 'Yaw') {
        stage.rotation.y = THREE.MathUtils.degToRad(v);
        world.backgroundRotation.y = stage.rotation.y;
      } else if (key === 'Brightness') {
        world.backgroundIntensity = v;
        for (const mat of current.materials) mat.color.copy(mat.userData.tint).multiplyScalar(v);
      } else current.scene.position[key.toLowerCase()] = v;
    });
    return document.getElementById(id);
  });
  function reset() {
    for (const input of inputs) {
      input.value = presets[current?.id]?.[input.id] ?? input.defaultValue;
      input.dispatchEvent(new Event('input'));
    }
  }
  document.getElementById('resetScene').addEventListener('click', reset);
  select.addEventListener('change', async () => {
    const request = ++token;
    const id = select.value;
    status.textContent = id ? '正在载入场景…' : '';
    try {
      const next = id ? await loadScene(id) : null;
      if (request !== token) {
        if (next) disposeAsset(next.scene);
        return;
      }
      if (current) disposeAsset(current.scene);
      current = next;
      selectShow(current?.show);
      world.background = current?.scene.background ?? null;
      controls.hidden = !current;
      ring.visible = !current;
      ground.material = current ? shadow : studio;
      ground.position.y = current ? 0.003 : 0;
      if (current) {
        stage.add(current.scene);
        reset();
      } else if (sceneOnly.checked) {
        sceneOnly.checked = false;
        sceneOnly.dispatchEvent(new Event('change'));
      }
      status.textContent = '';
    } catch (error) {
      if (request !== token) return;
      console.error(error);
      select.value = current?.id ?? '';
      status.textContent = `${id.toUpperCase()} 载入失败，请检查场景文件。`;
    }
  });

  try {
    const response = await fetch(`${base}.index.json`);
    if (!response.ok) throw new Error(response.statusText);
    const catalog = await response.json();
    const order = new Map([['主界面', 0], ['舞台', 1], ['战斗', 2]]);
    const byId = new Intl.Collator('en', { numeric: true });
    const entries = Object.entries(catalog).sort(([a, groupA], [b, groupB]) =>
      (order.get(groupA) ?? 3) - (order.get(groupB) ?? 3) || byId.compare(a, b));
    for (const [id, group] of entries) {
      const label = presets[id]?.label;
      select.add(new Option(`${group} · ${label ? label + ' ' : ''}${id.toUpperCase()}`, id));
    }
  } catch {
    status.textContent = '未找到场景清单，请先运行 python tools/export_scenes.py。';
  }
}
