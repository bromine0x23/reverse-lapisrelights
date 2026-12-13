// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ToJ.Mask
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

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

        private MappingAxis _maskMappingWorldAxis; // 0x18
        private bool _invertAxis;                  // 0x1C
        private bool _clampAlphaHorizontally;      // 0x1D
        private bool _clampAlphaVertically;        // 0x1E
        private float _clampingBorder;             // 0x20
        private bool _useMaskAlphaChannel;         // 0x24
        private Shader _maskedSpriteWorldCoordsShader;     // 0x28
        private Shader _maskedUnlitWorldCoordsShader;      // 0x30

        private MeshRenderer maskRenderer;
        private MeshFilter maskFilter;
        private Vector3 lastPosition;
        private Quaternion lastRotation;
        private Vector3 lastScale;

        // RVA: 0x144F650 / 0x144F658
        public MappingAxis maskMappingWorldAxis
        {
            get => _maskMappingWorldAxis;
            set
            {
                if (_maskMappingWorldAxis == value) return;
                MappingAxis previous = _maskMappingWorldAxis;
                _maskMappingWorldAxis = value;
                ChangeMappingAxis(value, previous, _invertAxis);
            }
        }

        // RVA: 0x144F838 / 0x144F840
        public bool invertAxis
        {
            get => _invertAxis;
            set
            {
                if (_invertAxis == value) return;
                _invertAxis = value;
                SetMaskBoolValueInMaterials("_Invert", value);
            }
        }

        // RVA: 0x144F874 / 0x144F87C
        public bool clampAlphaHorizontally
        {
            get => _clampAlphaHorizontally;
            set
            {
                if (_clampAlphaHorizontally == value) return;
                _clampAlphaHorizontally = value;
                SetMaskBoolValueInMaterials("_ClampHoriz", value);
            }
        }

        // RVA: 0x144FCA0 / 0x144FCA8
        public bool clampAlphaVertically
        {
            get => _clampAlphaVertically;
            set
            {
                if (_clampAlphaVertically == value) return;
                _clampAlphaVertically = value;
                SetMaskBoolValueInMaterials("_ClampVert", value);
            }
        }

        // RVA: 0x144FD14 / 0x144FD1C
        public float clampingBorder
        {
            get => _clampingBorder;
            set
            {
                if (Mathf.Approximately(_clampingBorder, value)) return;
                _clampingBorder = value;
                SetMaskFloatValueInMaterials("_ClampBorder", value);
            }
        }

        // RVA: 0x1450150 / 0x1450158
        public bool useMaskAlphaChannel
        {
            get => _useMaskAlphaChannel;
            set
            {
                if (_useMaskAlphaChannel == value) return;
                _useMaskAlphaChannel = value;
                SetMaskBoolValueInMaterials("_UseAlphaChannel", value);
            }
        }

        // RVA: 0x14501C4
        private void Start()
        {
            if (_maskedSpriteWorldCoordsShader == null)
                _maskedSpriteWorldCoordsShader = Shader.Find("Alpha Masked/Sprites Alpha Masked - World Coords");
            if (_maskedUnlitWorldCoordsShader == null)
                _maskedUnlitWorldCoordsShader = Shader.Find("Alpha Masked/Unlit Alpha Masked - World Coords");

            maskRenderer = GetComponent<MeshRenderer>();
            maskFilter = GetComponent<MeshFilter>();
            if (maskFilter != null)
            {
                if (maskFilter.sharedMesh == null) maskFilter.sharedMesh = new Mesh();
                CreateAndAssignQuad(maskFilter.sharedMesh);
            }

            SetMaskMappingAxisInMaterials(_maskMappingWorldAxis);
            SetMaskBoolValueInMaterials("_Invert", _invertAxis);
            SetMaskBoolValueInMaterials("_ClampHoriz", _clampAlphaHorizontally);
            SetMaskBoolValueInMaterials("_ClampVert", _clampAlphaVertically);
            SetMaskFloatValueInMaterials("_ClampBorder", _clampingBorder);
            SetMaskBoolValueInMaterials("_UseAlphaChannel", _useMaskAlphaChannel);
            SetMaskRendererActive(false);

            lastPosition = transform.position;
            lastRotation = transform.rotation;
            lastScale = transform.localScale;
        }

        // RVA: 0x14502C0
        private void Update()
        {
            if (transform.position == lastPosition && transform.rotation == lastRotation
                && transform.localScale == lastScale)
                return;

            lastPosition = transform.position;
            lastRotation = transform.rotation;
            lastScale = transform.localScale;

            SetMaskMappingAxisInMaterials(_maskMappingWorldAxis);
            SetMaskFloatValueInMaterials("_MaskRotation", transform.eulerAngles.z);
        }

        // RVA: 0x1451B44
        private Vector3 RotateVector(Vector3 point, Vector3 angles)
        {
            return Quaternion.Euler(angles) * point;
        }

        // RVA: 0x1451BF4
        private void SetMaskMappingAxisInMaterials(MappingAxis mappingAxis)
        {
            if (maskRenderer == null) return;
            foreach (Material material in maskRenderer.materials)
                SetMaskMappingAxisInMaterial(mappingAxis, material);
        }

        // RVA: 0x1451FA0
        public void SetMaskMappingAxisInMaterial(MappingAxis mappingAxis, Material material)
        {
            if (material == null) return;
            material.SetFloat("_Axis", (float)mappingAxis);
        }

        // RVA: 0x144FD84
        private void SetMaskFloatValueInMaterials(string variable, float value)
        {
            if (maskRenderer == null) return;
            foreach (Material material in maskRenderer.materials)
            {
                if (material != null && material.HasProperty(variable))
                    material.SetFloat(variable, value);
            }
        }

        // RVA: 0x144F8E8
        private void SetMaskBoolValueInMaterials(string variable, bool value)
        {
            if (maskRenderer == null) return;
            foreach (Material material in maskRenderer.materials)
                SetMaskBoolValueInMaterial(variable, value, material);
        }

        // RVA: 0x14521DC
        public void SetMaskBoolValueInMaterial(string variable, bool value, Material material)
        {
            if (material != null && material.HasProperty(variable))
                material.SetFloat(variable, value ? 1f : 0f);
        }

        // RVA: 0x145235C
        private void CreateAndAssignQuad(Mesh mesh, float minX = -0.5f, float maxX = 0.5f,
            float minY = -0.5f, float maxY = 0.5f)
        {
            mesh.Clear();
            mesh.vertices = new[]
            {
                new Vector3(minX, minY, 0f),
                new Vector3(minX, maxY, 0f),
                new Vector3(maxX, maxY, 0f),
                new Vector3(maxX, minY, 0f),
            };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(1f, 1f), new Vector2(1f, 0f),
            };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
        }

        // RVA: 0x1452728
        public void SetMaskRendererActive(bool value)
        {
            if (maskRenderer != null) maskRenderer.enabled = value;
        }

        // RVA: 0x144F688
        private void ChangeMappingAxis(MappingAxis currMaskMappingWorldAxis,
            MappingAxis prevMaskMappingWorldAxis, bool currInvertAxis)
        {
            SetMaskMappingAxisInMaterials(currMaskMappingWorldAxis);
            SetMaskBoolValueInMaterials("_Invert", currInvertAxis);
        }

        // RVA: 0x14527FC
        public Mask() { }
    }
}
