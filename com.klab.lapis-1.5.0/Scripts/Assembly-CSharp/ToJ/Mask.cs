// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ToJ.Mask
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ToJ
{
    public class Mask : MonoBehaviour
    {
        public enum MappingAxis
        {
            X = 0,
            Y = 1,
            Z = 2,
        }

        [UnityEngine.SerializeField] private MappingAxis _maskMappingWorldAxis; // 0x18
        [UnityEngine.SerializeField] private bool _invertAxis;                  // 0x1C
        [UnityEngine.SerializeField] private bool _clampAlphaHorizontally;      // 0x1D
        [UnityEngine.SerializeField] private bool _clampAlphaVertically;        // 0x1E
        [UnityEngine.SerializeField] private float _clampingBorder;             // 0x20
        [UnityEngine.SerializeField] private bool _useMaskAlphaChannel;         // 0x24
        private Shader _maskedSpriteWorldCoordsShader;     // 0x28
        private Shader _maskedUnlitWorldCoordsShader;      // 0x30

        // RVA: 0x144F650 / 0x144F658
        public MappingAxis maskMappingWorldAxis
        {
            get => _maskMappingWorldAxis;
            set
            {
                ChangeMappingAxis(value, _maskMappingWorldAxis, _invertAxis);
                _maskMappingWorldAxis = value;
            }
        }

        // RVA: 0x144F838 / 0x144F840
        public bool invertAxis
        {
            get => _invertAxis;
            set
            {
                ChangeMappingAxis(_maskMappingWorldAxis, _maskMappingWorldAxis, value);
                _invertAxis = value;
            }
        }

        // RVA: 0x144F874 / 0x144F87C
        public bool clampAlphaHorizontally
        {
            get => _clampAlphaHorizontally;
            set
            {
                SetMaskBoolValueInMaterials("_ClampHoriz", value);
                _clampAlphaHorizontally = value;
            }
        }

        // RVA: 0x144FCA0 / 0x144FCA8
        public bool clampAlphaVertically
        {
            get => _clampAlphaVertically;
            set
            {
                SetMaskBoolValueInMaterials("_ClampVert", value);
                _clampAlphaVertically = value;
            }
        }

        // RVA: 0x144FD14 / 0x144FD1C
        public float clampingBorder
        {
            get => _clampingBorder;
            set
            {
                SetMaskFloatValueInMaterials("_ClampBorder", value);
                _clampingBorder = value;
            }
        }

        // RVA: 0x1450150 / 0x1450158
        public bool useMaskAlphaChannel
        {
            get => _useMaskAlphaChannel;
            set
            {
                SetMaskBoolValueInMaterials("_UseAlphaChannel", value);
                _useMaskAlphaChannel = value;
            }
        }

        // RVA: 0x14501C4
        private void Start()
        {
            _maskedSpriteWorldCoordsShader = Shader.Find("Alpha Masked/Sprites Alpha Masked - World Coords");
            _maskedUnlitWorldCoordsShader = Shader.Find("Alpha Masked/Unlit Alpha Masked - World Coords");
            MeshRenderer renderer = GetComponent<MeshRenderer>();
            GetComponent<MeshFilter>();
            if (Application.isPlaying && renderer != null) renderer.enabled = false;
        }

        // RVA: 0x14502C0
        private void Update()
        {
            if (_maskedSpriteWorldCoordsShader == null)
                _maskedSpriteWorldCoordsShader = Shader.Find("Alpha Masked/Sprites Alpha Masked - World Coords");
            if (_maskedUnlitWorldCoordsShader == null)
                _maskedUnlitWorldCoordsShader = Shader.Find("Alpha Masked/Unlit Alpha Masked - World Coords");
            if (_maskedSpriteWorldCoordsShader == null || _maskedUnlitWorldCoordsShader == null ||
                !transform.hasChanged) return;

            float angle = _invertAxis ? -90f : 90f;
            Vector3 euler = transform.eulerAngles;
            switch (_maskMappingWorldAxis)
            {
                case MappingAxis.X:
                    if (Mathf.Abs(Mathf.DeltaAngle(euler.x, 0f)) > .01f ||
                        Mathf.Abs(Mathf.DeltaAngle(euler.y, angle)) > .01f)
                        transform.eulerAngles = new Vector3(0f, _invertAxis ? 270f : 90f, euler.z);
                    break;
                case MappingAxis.Y:
                    if (Mathf.Abs(Mathf.DeltaAngle(euler.x, angle)) > .01f ||
                        Mathf.Abs(Mathf.DeltaAngle(euler.z, 0f)) > .01f)
                        transform.eulerAngles = new Vector3(angle, euler.y, 0f);
                    break;
                case MappingAxis.Z:
                    angle = _invertAxis ? -180f : 0f;
                    if (Mathf.Abs(Mathf.DeltaAngle(euler.x, 0f)) > .01f ||
                        Mathf.Abs(Mathf.DeltaAngle(euler.y, angle)) > .01f)
                        transform.eulerAngles = new Vector3(0f, angle, euler.z);
                    break;
            }

            if (transform.parent == null) return;
            var renderers = transform.parent.gameObject.GetComponentsInChildren<Renderer>();
            var graphics = transform.parent.gameObject.GetComponentsInChildren<Graphic>();
            var materials = new List<Material>();
            var screenSpace = new Dictionary<Material, Graphic>();
            foreach (var renderer in renderers)
            {
                if (renderer.gameObject == gameObject) continue;
                foreach (Material material in renderer.sharedMaterials)
                    if (!materials.Contains(material)) materials.Add(material);
            }
            foreach (var graphic in graphics)
            {
                if (graphic.gameObject == gameObject || materials.Contains(graphic.material)) continue;
                materials.Add(graphic.material);
                Canvas canvas = graphic.canvas;
                if (canvas.renderMode == RenderMode.ScreenSpaceOverlay ||
                    (canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == null))
                    screenSpace.Add(materials[materials.Count - 1], graphic);
            }

            foreach (Material material in materials)
            {
                if (material.shader.ToString() == _maskedSpriteWorldCoordsShader.ToString() &&
                    material.shader.GetInstanceID() != _maskedSpriteWorldCoordsShader.GetInstanceID())
                    _maskedSpriteWorldCoordsShader = null;
                if (material.shader.ToString() == _maskedUnlitWorldCoordsShader.ToString() &&
                    material.shader.GetInstanceID() != _maskedUnlitWorldCoordsShader.GetInstanceID())
                    _maskedUnlitWorldCoordsShader = null;
                if (material.shader != _maskedSpriteWorldCoordsShader && material.shader != _maskedUnlitWorldCoordsShader)
                    continue;

                material.DisableKeyword("_SCREEN_SPACE_UI");
                Vector2 scale = new Vector2(1f / transform.lossyScale.x, 1f / transform.lossyScale.y);
                Vector2 offset = Vector2.zero;
                int sign = 1;
                float rotation = 0f;
                switch (_maskMappingWorldAxis)
                {
                    case MappingAxis.X:
                        sign = _invertAxis ? 1 : -1;
                        offset = new Vector2(-transform.position.z, -transform.position.y);
                        rotation = transform.eulerAngles.z * sign;
                        break;
                    case MappingAxis.Y:
                        offset = new Vector2(-transform.position.x, -transform.position.z);
                        rotation = -transform.eulerAngles.y;
                        break;
                    case MappingAxis.Z:
                        sign = _invertAxis ? -1 : 1;
                        offset = new Vector2(-transform.position.x, -transform.position.y);
                        rotation = transform.eulerAngles.z * sign;
                        break;
                }

                RectTransform rt = GetComponent<RectTransform>();
                if (rt != null)
                {
                    Rect rect = rt.rect;
                    offset += (Vector2)(transform.right * (rt.pivot.x - .5f) * rect.width * transform.lossyScale.x
                        + transform.up * (rt.pivot.y - .5f) * rect.height * transform.lossyScale.y);
                    scale.x /= rect.width;
                    scale.y /= rect.height;
                }

                if (screenSpace.ContainsKey(material))
                {
                    Graphic graphic = screenSpace[material];
                    Transform target = graphic.transform;
                    offset = target.InverseTransformVector(offset);
                    switch (_maskMappingWorldAxis)
                    {
                        case MappingAxis.X: offset.x *= target.lossyScale.z; offset.y *= target.lossyScale.y; break;
                        case MappingAxis.Y: offset.x *= target.lossyScale.x; offset.y *= target.lossyScale.z; break;
                        case MappingAxis.Z: offset.x *= target.lossyScale.x; offset.y *= target.lossyScale.y; break;
                    }
                    Canvas canvas = graphic.canvas;
                    offset /= canvas.scaleFactor;
                    offset = RotateVector(offset, target.eulerAngles);
                    offset += canvas.GetComponent<RectTransform>().sizeDelta * .5f;
                    scale *= canvas.scaleFactor;
                    material.EnableKeyword("_SCREEN_SPACE_UI");
                }

                Vector2 tiling = gameObject.GetComponent<Renderer>().sharedMaterial.mainTextureScale;
                scale.x = tiling.x * scale.x * sign;
                scale.y *= tiling.y;
                const float deg2Rad = 0.0174532924f;
                float sin = Mathf.Sin(-rotation * deg2Rad);
                float cos = Mathf.Cos(-rotation * deg2Rad);
                offset = new Vector2(tiling.x * .5f + scale.x * (cos * offset.x - sin * offset.y),
                                     tiling.y * .5f + scale.y * (sin * offset.x + cos * offset.y));
                offset += gameObject.GetComponent<Renderer>().sharedMaterial.mainTextureOffset;
                material.SetTextureOffset("_AlphaTex", offset);
                material.SetTextureScale("_AlphaTex", scale);
                material.SetFloat("_MaskRotation", rotation * deg2Rad);
            }
        }

        // RVA: 0x1451B44
        private Vector3 RotateVector(Vector3 point, Vector3 angles)
        {
            return Quaternion.Euler(angles) * point;
        }

        // RVA: 0x1451BF4
        private void SetMaskMappingAxisInMaterials(MappingAxis mappingAxis)
        {
            if (transform.parent == null) return;
            var renderers = transform.parent.gameObject.GetComponentsInChildren<Renderer>();
            var graphics = transform.parent.gameObject.GetComponentsInChildren<Graphic>();
            var seen = new List<Material>();
            foreach (var renderer in renderers)
            {
                if (renderer.gameObject == gameObject) continue;
                foreach (var material in renderer.sharedMaterials)
                {
                    if (seen.Contains(material)) continue;
                    seen.Add(material);
                    SetMaskMappingAxisInMaterial(mappingAxis, material);
                }
            }
            foreach (var graphic in graphics)
            {
                if (graphic.gameObject == gameObject || seen.Contains(graphic.material)) continue;
                seen.Add(graphic.material);
                SetMaskMappingAxisInMaterial(mappingAxis, graphic.material);
            }
        }

        // RVA: 0x1451FA0
        public void SetMaskMappingAxisInMaterial(MappingAxis mappingAxis, Material material)
        {
            if (material.shader != _maskedSpriteWorldCoordsShader && material.shader != _maskedUnlitWorldCoordsShader)
                return;
            if ((uint)mappingAxis > (uint)MappingAxis.Z) return;
            material.SetFloat("_Axis", (float)mappingAxis);
            if (mappingAxis == MappingAxis.X) material.EnableKeyword("_AXIS_X");
            else material.DisableKeyword("_AXIS_X");
            if (mappingAxis == MappingAxis.Y) material.EnableKeyword("_AXIS_Y");
            else material.DisableKeyword("_AXIS_Y");
            if (mappingAxis == MappingAxis.Z) material.EnableKeyword("_AXIS_Z");
            else material.DisableKeyword("_AXIS_Z");
        }

        // RVA: 0x144FD84
        private void SetMaskFloatValueInMaterials(string variable, float value)
        {
            if (transform.parent == null) return;
            var renderers = transform.parent.gameObject.GetComponentsInChildren<Renderer>();
            var graphics = transform.parent.gameObject.GetComponentsInChildren<Graphic>();
            var seen = new List<Material>();
            foreach (var renderer in renderers)
            {
                if (renderer.gameObject == gameObject) continue;
                foreach (var material in renderer.sharedMaterials)
                {
                    if (seen.Contains(material)) continue;
                    seen.Add(material);
                    material.SetFloat(variable, value);
                }
            }
            foreach (var graphic in graphics)
            {
                if (graphic.gameObject == gameObject || seen.Contains(graphic.material)) continue;
                seen.Add(graphic.material);
                graphic.material.SetFloat(variable, value);
            }
        }

        // RVA: 0x144F8E8
        private void SetMaskBoolValueInMaterials(string variable, bool value)
        {
            if (transform.parent == null) return;
            var renderers = transform.parent.gameObject.GetComponentsInChildren<Renderer>();
            var graphics = transform.parent.gameObject.GetComponentsInChildren<Graphic>();
            var seen = new List<Material>();
            foreach (var renderer in renderers)
            {
                if (renderer.gameObject == gameObject) continue;
                foreach (var material in renderer.sharedMaterials)
                {
                    if (seen.Contains(material)) continue;
                    seen.Add(material);
                    SetMaskBoolValueInMaterial(variable, value, material);
                }
            }
            foreach (var graphic in graphics)
            {
                if (graphic.gameObject == gameObject || seen.Contains(graphic.material)) continue;
                seen.Add(graphic.material);
                SetMaskBoolValueInMaterial(variable, value, graphic.material);
            }
        }

        // RVA: 0x14521DC
        public void SetMaskBoolValueInMaterial(string variable, bool value, Material material)
        {
            if (material.shader != _maskedSpriteWorldCoordsShader && material.shader != _maskedUnlitWorldCoordsShader)
                return;
            material.SetFloat(variable, value ? 1f : 0f);
            string keyword = variable.ToUpper() + "_ON";
            if (value) material.EnableKeyword(keyword);
            else material.DisableKeyword(keyword);
        }

        // RVA: 0x145235C
        private void CreateAndAssignQuad(Mesh mesh, float minX = -0.5f, float maxX = 0.5f,
            float minY = -0.5f, float maxY = 0.5f)
        {
            mesh.vertices = new[]
            {
                new Vector3(minX, minY, 0f),
                new Vector3(maxX, minY, 0f),
                new Vector3(minX, maxY, 0f),
                new Vector3(maxX, maxY, 0f),
            };
            mesh.triangles = new[] { 0, 2, 1, 2, 3, 1 };
            mesh.normals = new[] { -Vector3.forward, -Vector3.forward, -Vector3.forward, -Vector3.forward };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(0f, 1f), new Vector2(1f, 1f),
            };
        }

        // RVA: 0x1452728
        public void SetMaskRendererActive(bool value)
        {
            if (GetComponent<Renderer>() != null) GetComponent<Renderer>().enabled = value;
        }

        // RVA: 0x144F688
        private void ChangeMappingAxis(MappingAxis currMaskMappingWorldAxis,
            MappingAxis prevMaskMappingWorldAxis, bool currInvertAxis)
        {
            if ((uint)currMaskMappingWorldAxis <= (uint)MappingAxis.Z)
            {
                Vector3 angles = transform.eulerAngles;
                float retained = prevMaskMappingWorldAxis == MappingAxis.Y ? angles.y : angles.z;
                float angle = currInvertAxis ? -90f : 90f;
                switch (currMaskMappingWorldAxis)
                {
                    case MappingAxis.X: transform.eulerAngles = new Vector3(0f, angle, retained); break;
                    case MappingAxis.Y: transform.eulerAngles = new Vector3(angle, retained, 0f); break;
                    case MappingAxis.Z: transform.eulerAngles = new Vector3(0f, currInvertAxis ? -180f : 0f, retained); break;
                }
            }
            SetMaskMappingAxisInMaterials(currMaskMappingWorldAxis);
        }

        // RVA: 0x14527FC
        public Mask()
        {
            _maskMappingWorldAxis = MappingAxis.Z;
            _clampingBorder = 0.01f;
        }
    }
}
