import { AnimationLibrary, AnimationPlayer, CATEGORY_LABELS } from './animation.js';

export function initAnimationPanel(springSystem, setStatus) {
  const animLibrary = new AnimationLibrary();
  const animPlayer = new AnimationPlayer();
  let animLoading = null;
  let animCategory = 'other';
  let animQuery = '';
  let animUiTime = 0;
  let autoWeaponAnim = null;
  let pendingPose = null;
  const animListEl = document.getElementById('animList');
  const animCategoryEl = document.getElementById('animCategory');
  const animSearchEl = document.getElementById('animSearch');
  const animPlayingEl = document.getElementById('animPlaying');
  const animLoopEl = document.getElementById('animLoop');
  const animSeekEl = document.getElementById('animSeek');
  const animSpeedEl = document.getElementById('animSpeed');
  const animSpeedOut = document.getElementById('animSpeedOut');
  const animTimeOut = document.getElementById('animTimeOut');

  function resetAnimation(immediate = false) {
    pendingPose = autoWeaponAnim = null;
    animPlayer.stop(immediate);
    markActiveAnim();
    syncAnimControls();
  }

  function attach(model) {
    pendingPose = null;
    if (!model && (autoWeaponAnim || animPlayer.entry?.category === 'weapon')) resetAnimation(true);
    animPlayer.attach(model);
  }

  function animationCategoryLabel(id) {
    return CATEGORY_LABELS[id] || id;
  }

  function ensureAnimations() {
    if (!animLoading) {
      animLoading = (async () => {
        try {
          await animLibrary.load();
          animPlayer.setLibrary(animLibrary);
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
    if (pendingPose) animPlayer.cancelPending();
    pendingPose = null;
    if (autoWeaponAnim) resetAnimation();
    if (!entry?.pose) return;
    const request = pendingPose = Symbol();
    await ensureAnimations();
    if (pendingPose !== request) return;
    const clip = animLibrary.index?.clips.find(
      (c) => c.name.toLowerCase() === entry.pose.toLowerCase()
    );
    if (clip) await playAnimation(clip, { autoWeapon: true });
    if (pendingPose === request) pendingPose = null;
  }

  async function playAnimation(entry, { autoWeapon = false } = {}) {
    if (!animPlayer.model) return;
    if (!autoWeapon) pendingPose = null;
    const finish = setStatus(`载入动作 ${entry.name}…`);
    try {
      const played = await animPlayer.play(entry);
      finish();
      if (!played) return;
      autoWeaponAnim = autoWeapon ? entry.file : null;
      markActiveAnim();
      syncAnimControls();
    } catch (error) {
      console.error(error);
      finish(`动作加载失败：${error?.message || error}`);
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

  document.getElementById('resetAnim').addEventListener('click', () => resetAnimation());

  return { player: animPlayer, library: animLibrary, attach, ensureAnimations, applyWeaponPose };
}
