let currentModel = null;
let currentCharacter = null;
let expressionNames = new Map();
let currentExpressionId = '';

export function attachFace(model, character, expressions) {
  currentModel = model;
  currentCharacter = character;
  expressionNames = new Map((expressions || []).map(e => [String(e.id), e]));
  currentExpressionId = '';
  faceEntries = [];
  faceTransition = null;
  blinkState = null;
  blinkEnabled = false;
  blinkTimer = 0;
  currentEyeHighlight = currentEyeScale = 0;
  buildExpressionUI(character);
  refreshFace();
}

export function faceState() {
  return {
    transition: faceTransition,
    blink: { enabled: blinkEnabled, timer: blinkTimer, active: !!blinkState, state: blinkState },
  };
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
  const morphGroups = currentModel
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
  const hit = expressionNames.get(String(id));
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

export function updateFaceAnimation(now, dt) {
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
export function refreshFace() {
  if (!currentModel) return;
  applyExpression(currentExpressionId, { animate: false });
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
}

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

function resetExpression() {
  if (!currentModel) return;
  currentExpressionId = '';
  document.getElementById('expressionSelect').value = '';
  applyExpression('');
}
document.getElementById('resetMorphs').addEventListener('click', resetExpression);
document.getElementById('resetExpression').addEventListener('click', resetExpression);
