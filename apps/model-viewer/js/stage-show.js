import * as THREE from 'three';
import { stageTint } from './model.js';
import { createBeam, createEmitter } from './stage-fx.js';

const ui = Object.fromEntries(['Controls', 'Song', 'Play', 'Restart', 'Time', 'TimeOut',
  'Lights', 'Particles', 'Props', 'Info'].map(key => [key, document.getElementById(`show${key}`)]));
const brightness = document.getElementById('sceneBrightness');
let current = null;
let time = 0;

function keyIndex(keys, t) {
  let lo = 0, hi = keys.length;
  while (hi - lo > 1) {
    const mid = (lo + hi) >> 1;
    if (keys[mid][0] <= t) lo = mid;
    else hi = mid;
  }
  return lo;
}

function sample(keys, t) {
  const index = keyIndex(keys, t);
  const [start, a, b, c, d] = keys[index];
  if (index === keys.length - 1) return d;
  const dt = Math.max(0, t - start);
  return ((a * dt + b) * dt + c) * dt + d;
}

function animate(tracks, t, nodes, lights) {
  for (const [id, key, curves] of tracks) {
    const x = sample(curves[0], t);
    if (typeof id === 'string') {
      const light = lights[id] ??= { r: 1, g: 1, b: 1, m_Intensity: 1, m_Enabled: 1 };
      light[key.startsWith('m_Color.') ? key.at(-1) : key] = x;
      continue;
    }
    const node = nodes.get(id);
    const beam = node.userData.beam;
    if (node.userData.prop && !ui.Props.checked) continue;
    if (curves.length > 1) {
      const y = sample(curves[1], t), z = sample(curves[2], t);
      if (key === 'position') node.position.set(-x, y, z);
      if (key === 'scale') node.scale.set(x, y, z);
      if (key === 'quaternion') node.quaternion.set(x, -y, -z, sample(curves[3], t)).normalize();
      if (key === 'euler') {
        const rad = Math.PI / 180;
        node.rotation.set(x * rad, -y * rad, -z * rad, 'ZXY');
      }
    } else if (key === 'm_IsActive') {
      node.visible = x >= .5;
      node.userData.start = curves[0][keyIndex(curves[0], t)][0];
    } else if (key === 'rendererEnabled' && node.isMesh) node.visible = x >= .5;
    else if (key.startsWith('tint.') && node.isMesh) {
      if (key === 'tint.a') node.material.opacity = THREE.MathUtils.clamp(x, 0, 1);
      else node.material.userData.tint[key.at(-1)] = x;
    }
    else if (beam && key.startsWith('color.')) beam.color[key.at(-1)] = x;
    else if (beam) beam[key] = x;
  }
}

export async function createShow(scene, parser, data, materials) {
  const nodes = new Map(), beams = [], emitters = [], reset = [];
  scene.traverse(node => {
    if (node.userData.stageNode != null) nodes.set(node.userData.stageNode, node);
  });
  const animatedMaterials = new Set();
  for (const song of [...data.shows, ...data.props]) {
    for (const [id, key] of song.tracks) {
      const node = nodes.get(id);
      if (!node) continue;
      if (key.startsWith('tint.') && node.isMesh && !animatedMaterials.has(node)) {
        animatedMaterials.add(node);
        const mat = node.material.clone();
        const { opacity } = mat;
        const base = mat.color.clone();
        mat.userData.tint = base.clone();
        node.material = mat;
        materials.add(mat);
        reset.push(() => { mat.userData.tint.copy(base); mat.opacity = opacity; });
      }
    }
  }
  const scrolls = new Map();
  for (const mat of materials) {
    for (const [tex, speed] of [[mat.map, mat.userData.scroll], [mat.alphaMap, mat.userData.maskScroll]]) {
      if (tex && speed) scrolls.set(tex, { base: tex.offset.clone(), speed: new THREE.Vector2(...speed) });
    }
  }
  const lift = [...nodes.values()].find(n => n.userData.lift);
  const floor = scene.children[0];
  const floorY = floor.position.y;
  for (const node of nodes.values()) {
    const { beam, emitter, inactive } = node.userData;
    // BG303 has no associated song; expose its otherwise disabled rig for inspection.
    node.visible = !inactive || (!data.shows.length && node.name === 'VFX_Light');
    const visible = node.visible;
    const transform = [node.position.clone(), node.quaternion.clone(), node.scale.clone()];
    if (beam) beams.push(createBeam(node, scene));
    if (emitter) emitters.push(await createEmitter(node, parser));
    reset.push(() => {
      node.visible = visible;
      node.userData.start = 0;
      node.position.copy(transform[0]);
      node.quaternion.copy(transform[1]);
      node.scale.copy(transform[2]);
      if (beam) node.userData.beam = { ...beam, color: { ...beam.color } };
    });
  }
  return { ...data, nodes, scene, materials, beams, emitters, scrolls, lift, floor, floorY, reset, lights: {} };
}

function rewind() {
  time = 0;
  if (!current) return;
  current.reset.forEach(fn => fn());
  current.lights = {};
  current.song = current.shows[ui.Song.selectedIndex];
  ui.Time.max = current.song?.duration || 1;
  updateShow(0);
}

export function selectShow(show) {
  current = show;
  stageTint.setScalar(1);
  ui.Controls.hidden = !show;
  if (!show) return;
  ui.Song.replaceChildren(...show.shows.map(s => new Option(s.name.toUpperCase(), s.name)));
  if (!show.shows.length) ui.Song.add(new Option('预制体灯光 · 无曲目'));
  ui.Song.disabled = !show.shows.length;
  ui.Time.disabled = ui.Play.disabled = ui.Restart.disabled = !show.shows.length;
  const animated = [...show.nodes.values()].filter(n => n.userData.prop).length;
  ui.Props.disabled = !show.props.length && !animated && !show.scrolls.size;
  ui.Particles.disabled = !show.emitters.length;
  ui.Info.textContent = `灯束 ${show.beams.length} · 粒子系统 ${show.emitters.length} · 动画 ${show.props.length + animated + show.scrolls.size}`;
  rewind();
}

ui.Song.addEventListener('change', rewind);
ui.Restart.addEventListener('click', () => { ui.Play.checked = true; rewind(); });
ui.Time.addEventListener('input', () => { time = ui.Time.valueAsNumber; updateShow(0); });
ui.Props.addEventListener('change', () => current?.reset.forEach(fn => fn()));

const inverse = new THREE.Matrix4();
const tint = new THREE.Color();
export function updateShow(dt) {
  if (!current) return;
  const { song, nodes, lights, scene, materials, props, beams, emitters, scrolls, lift, floor, floorY } = current;
  if (song) {
    if (ui.Play.checked && dt) time = (time + dt) % song.duration;
    animate(song.tracks, time, nodes, lights);
    ui.Time.value = time;
    ui.TimeOut.textContent = `${time.toFixed(1)} / ${Math.round(song.duration)}s`;
  } else ui.TimeOut.textContent = '—';
  if (ui.Props.checked) {
    for (const clip of props) animate(clip.tracks, time % clip.duration, nodes, lights);
  }
  for (const [texture, { base, speed }] of scrolls) {
    texture.offset.copy(base).addScaledVector(speed, ui.Props.checked ? time : 0);
  }
  // Keep the performer and shadow receiver on BG304's rising platform.
  if (lift) floor.position.y = floorY - lift.position.y;
  scene.updateWorldMatrix(true, true);
  inverse.copy(scene.matrixWorld).invert();
  for (const beam of beams) beam(time, ui.Lights.checked, inverse);
  for (const emitter of emitters) emitter(time, ui.Particles.checked);

  // Approximate the two recorded character lights as a fill over the baked lighting.
  stageTint.setScalar(1);
  if (ui.Lights.checked && song) {
    let power = 0;
    stageTint.setScalar(0);
    for (const light of Object.values(lights)) {
      const intensity = Math.max(0, light.m_Intensity) * light.m_Enabled;
      stageTint.add(tint.setRGB(light.r, light.g, light.b).multiplyScalar(intensity));
      power += intensity;
    }
    stageTint.multiplyScalar(.55 / Math.max(1, power)).addScalar(.45);
  }
  tint.setScalar(1).lerp(stageTint, .65).multiplyScalar(brightness.valueAsNumber);
  for (const mat of materials) mat.color.copy(mat.userData.tint).multiply(tint);
}
