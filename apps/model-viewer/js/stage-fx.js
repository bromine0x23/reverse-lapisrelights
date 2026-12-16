import * as THREE from 'three';

const additive = {
  transparent: true, depthWrite: false, blending: THREE.AdditiveBlending,
};

// VolumetricLightBeam points along the prefab's local +Z. Fade the cone toward
// both its silhouette and its far end, without adding a real light per fixture.
export function createBeam(node, scene) {
  const data = node.userData.beam;
  const length = Math.max(0.01, data.fadeEnd);
  const radius = data.coneRadiusStart + length * Math.tan(THREE.MathUtils.degToRad(data.spotAngle / 2));
  const geometry = new THREE.CylinderGeometry(radius, data.coneRadiusStart, length, 24, 1, true);
  geometry.translate(0, length / 2, 0).rotateX(Math.PI / 2);
  const color = new THREE.Color();
  const material = new THREE.ShaderMaterial({
    ...additive, side: THREE.DoubleSide, forceSinglePass: true,
    uniforms: {
      tint: { value: color }, strength: { value: 0 }, time: { value: 0 },
      fade: { value: Math.min(0.98, data.fadeStart / length) },
      noise: { value: data.noiseEnabled ? data.noiseIntensity : 0 },
    },
    vertexShader: `
      varying vec3 vNormal, vEye;
      varying vec2 vUv;
      void main(){
        vec4 p = modelViewMatrix * vec4(position, 1.);
        vEye = -p.xyz;
        vNormal = normalMatrix * normal;
        vUv = uv;
        gl_Position = projectionMatrix * p;
      }`,
    fragmentShader: `
      varying vec3 vNormal, vEye;
      varying vec2 vUv;
      uniform vec3 tint;
      uniform float strength, fade, time, noise;
      void main(){
        float edge = abs(dot(normalize(vNormal), normalize(vEye)));
        float mist = 1. - noise * 0.22 * (1. + sin(62.832 * vUv.x + 7. * vUv.y + time));
        float alpha = strength * smoothstep(0., .48, edge) * mist;
        alpha *= (1. - smoothstep(fade, 1., vUv.y)) * (1. - .65 * vUv.y);
        gl_FragColor = vec4(tint, alpha);
        #include <colorspace_fragment>
      }`,
  });
  const cone = new THREE.Mesh(geometry, material);
  node.add(cone);
  let spot;
  if (node.userData.projector != null) {
    spot = new THREE.Mesh(new THREE.PlaneGeometry(2, 2), new THREE.ShaderMaterial({
      ...additive,
      uniforms: { tint: { value: color }, strength: { value: 0 } },
      vertexShader: `varying vec2 vUv;
        void main(){vUv=uv;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}`,
      fragmentShader: `varying vec2 vUv; uniform vec3 tint; uniform float strength;
        void main(){
          gl_FragColor=vec4(tint, strength * (1. - smoothstep(.15,.5,length(vUv-.5))));
          #include <colorspace_fragment>
        }`,
    }));
    spot.rotation.x = -Math.PI / 2;
    scene.add(spot);
  }
  const matrix = new THREE.Matrix4();
  const origin = new THREE.Vector3(), dir = new THREE.Vector3();
  return (time, enabled, inverse) => {
    const b = node.userData.beam;
    const intensity = Math.max(0, b.Intensity * b.color.a);
    cone.visible = enabled && b.m_Enabled >= 0.5 && intensity > 0;
    if (spot) spot.visible = false;
    if (!cone.visible) return;
    const width = (data.coneRadiusStart + length * Math.tan(THREE.MathUtils.degToRad(b.spotAngle / 2))) / radius;
    cone.scale.set(width, width, 1);
    color.setRGB(b.color.r, b.color.g, b.color.b);
    material.uniforms.strength.value = Math.min(.2, intensity * .09) * (b.alphaInside + b.alphaOutside);
    material.uniforms.time.value = time;
    if (!spot || b.projectorEnabled < .5) return;
    for (let p = node; p; p = p.parent) if (!p.visible) return;
    matrix.multiplyMatrices(inverse, node.matrixWorld);
    origin.setFromMatrixPosition(matrix);
    dir.set(0, 0, 1).transformDirection(matrix);
    if (dir.y >= -0.01) return;
    const distance = -origin.y / dir.y;
    if (distance <= 0 || distance > length * 1.25) return;
    spot.position.copy(origin).addScaledVector(dir, distance);
    spot.position.y = .008 - scene.position.y;
    spot.scale.setScalar(b.Scale ?? node.userData.projector);
    spot.material.uniforms.strength.value = Math.min(.23, intensity * .12);
    spot.visible = true;
  };
}

function alphaAt(keys, t) {
  if (!keys.length) return Math.sin(Math.PI * t);
  for (let i = 1; i < keys.length; i++) {
    const [x, y] = keys[i];
    if (t > x) continue;
    const [prev, value] = keys[i - 1];
    return THREE.MathUtils.lerp(value, y, THREE.MathUtils.clamp((t - prev) / (x - prev || 1), 0, 1));
  }
  return keys.at(-1)[1];
}

export async function createEmitter(node, parser) {
  const e = node.userData.emitter;
  const sprite = e.texture == null ? null : await parser.getDependency('texture', e.texture);
  // A deterministic pool makes seeking, pausing and looping independent of frame rate.
  let seed = node.userData.stageNode + 1;
  const random = () => ((seed = Math.imul(seed, 1664525) + 1013904223 >>> 0) / 4294967296);
  const range = ([lo, hi]) => THREE.MathUtils.lerp(lo, hi, random());
  const maxLife = Math.max(...e.life);
  const continuous = Math.ceil(Math.min(maxLife, e.loop ? maxLife : e.duration) * e.rate);
  const particles = [];
  function add(start, period) {
    const angle = random() * Math.PI * 2;
    const radius = Math.sqrt(random()) * e.radius;
    const sin = Math.sin(angle), cos = Math.cos(angle);
    const pos = new THREE.Vector3();
    const dir = new THREE.Vector3(0, 0, 1);
    if ([0, 1, 2, 3].includes(e.shape)) {
      const z = random() * 2 - 1, r = Math.sqrt(1 - z * z);
      dir.set(cos * r, sin * r, e.shape >= 2 ? Math.abs(z) : z);
      pos.copy(dir).multiplyScalar(radius);
    } else if (e.shape === 5) {
      pos.set(...e.box.map(v => (random() - .5) * v));
    } else if (e.shape >= 0) {
      pos.set(cos * radius, sin * radius, 0);
      const spread = Math.tan(THREE.MathUtils.degToRad(e.angle)) * random();
      dir.set(cos * spread, sin * spread, 1).normalize();
    }
    pos.x += e.offset[0]; pos.y += e.offset[1]; pos.z += e.offset[2];
    const color = new THREE.Vector4().fromArray(e.colors[0]);
    if (e.colors.length > 1) color.lerp(new THREE.Vector4().fromArray(e.colors[1]), random());
    particles.push({ pos, velocity: dir.multiplyScalar(range(e.velocity)), start, period,
      life: Math.max(.01, range(e.life)), color, size: range(e.size) });
  }
  const limit = Math.min(e.limit, 512);
  for (let i = 0; i < Math.min(limit, continuous); i++) {
    add(i / e.rate, e.loop ? continuous / e.rate : 0);
  }
  for (const [start, count] of e.bursts) {
    for (let i = 0; i < count && particles.length < limit; i++) add(start, e.loop ? e.duration : 0);
  }
  const geometry = new THREE.BufferGeometry();
  const attr = (name, size) => {
    const buffer = new THREE.Float32BufferAttribute(new Float32Array(particles.length * size), size);
    geometry.setAttribute(name, buffer);
    return buffer;
  };
  const positions = attr('position', 3), colors = attr('tint', 4), sizes = attr('size', 1);
  const material = new THREE.ShaderMaterial({
    ...additive, uniforms: { sprite: { value: sprite }, pixels: { value: 1 } },
    vertexShader: `attribute vec4 tint; attribute float size; varying vec4 shade; uniform float pixels;
      void main(){
        vec4 p = modelViewMatrix * vec4(position,1.);
        gl_Position = projectionMatrix * p;
        gl_PointSize = clamp(size * pixels * projectionMatrix[1][1] / max(.01,-p.z), 1., 96.);
        shade = tint;
      }`,
    fragmentShader: `varying vec4 shade; uniform sampler2D sprite;
      void main(){
        vec2 uv = gl_PointCoord;
        gl_FragColor = shade * ${sprite ? 'texture2D(sprite, uv)' : 'vec4(1.,1.,1.,1.-smoothstep(.05,.5,length(uv-.5)))'};
        #include <colorspace_fragment>
      }`,
  });
  const points = new THREE.Points(geometry, material);
  points.frustumCulled = false;
  points.onBeforeRender = renderer => { material.uniforms.pixels.value = renderer.domElement.height / 2; };
  node.add(points);
  const pos = new THREE.Vector3();
  return (time, enabled) => {
    points.visible = enabled;
    if (!enabled) return;
    let start = 0;
    for (let p = node; p; p = p.parent) {
      if (!p.visible) return;
      start = Math.max(start, p.userData.start || 0);
    }
    let i = 0;
    for (const p of particles) {
      let age = (time - start) * e.speed - p.start;
      if (p.period) age = THREE.MathUtils.euclideanModulo(age, p.period);
      if (age < 0 || age >= p.life) continue;
      pos.copy(p.pos).addScaledVector(p.velocity, age);
      pos.y -= 4.905 * e.gravity * age * age;
      const { x, y, z, w } = p.color;
      positions.setXYZ(i, pos.x, pos.y, pos.z);
      colors.setXYZW(i, x, y, z, w * alphaAt(e.alpha, age / p.life) * .75);
      sizes.setX(i++, p.size);
    }
    geometry.setDrawRange(0, i);
    positions.needsUpdate = colors.needsUpdate = sizes.needsUpdate = true;
  };
}
