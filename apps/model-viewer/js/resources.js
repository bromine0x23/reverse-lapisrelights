// Each GLB owns its resources, but meshes and extra render passes share them.
export function disposeAsset(root, extraTextures = []) {
  root.removeFromParent();
  const resources = new Set(extraTextures);
  const images = new Set();
  function collect(material) {
    if (!material || resources.has(material)) return;
    if (Array.isArray(material)) {
      material.forEach(collect);
      return;
    }
    resources.add(material);
    for (const value of Object.values(material)) {
      if (value?.isTexture) resources.add(value);
    }
    for (const uniform of Object.values(material.uniforms ?? {})) {
      if (uniform.value?.isTexture) resources.add(uniform.value);
    }
  }
  if (root.background?.isTexture) resources.add(root.background);
  root.traverse(node => {
    if (node.geometry) resources.add(node.geometry);
    if (node.skeleton) resources.add(node.skeleton);
    collect(node.material);
    collect(node.userData.gltfMaterial);
  });
  for (const resource of resources) {
    if (resource.isCubeTexture) resource.images.forEach(image => images.add(image));
    else if (resource.isTexture) images.add(resource.image);
    resource.dispose();
  }
  for (const image of images) image?.close?.();
}
