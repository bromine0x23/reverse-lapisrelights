// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MirrorReflection
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
public class MirrorReflection : MonoBehaviour
{
    private Hashtable _reflectionCameras;
    public LayerMask _reflectLayers;
    public RenderTexture _reflectionTexture;
    public int _reflectionTextureSize;
    public int _oldReflectionTextureSize;
    public float _clipPlaneOffset;

    // RVA: 0x1698160
    private void OnDisable()
    {
        if (_reflectionTexture)
        {
            RenderTexture.ReleaseTemporary(_reflectionTexture);
            _reflectionTexture = null;
        }

        if (_reflectionCameras != null)
        {
            foreach (DictionaryEntry entry in _reflectionCameras)
            {
                UnityEngine.Object.Destroy(((Camera)entry.Value).gameObject);
            }

            _reflectionCameras.Clear();
        }
    }

    // RVA: 0x1698454
    public void OnWillRenderObject()
    {
        Camera currentCamera = Camera.current;
        if (!currentCamera)
        {
            return;
        }

        CreateMirrorObjects(currentCamera, out Camera reflectionCamera);
        UpdateCamera(currentCamera, reflectionCamera);

        Vector3 pos = transform.position;
        Vector3 normal = transform.up;
        Vector4 plane = new Vector4(
            normal.x,
            normal.y,
            normal.z,
            -Vector3.Dot(normal, pos) - _clipPlaneOffset);

        Matrix4x4 reflectionMat = Matrix4x4.zero;
        CalculateReflectionMatrix(ref reflectionMat, plane);

        Vector3 camPos = currentCamera.transform.position;
        Vector3 reflectedCamPos = reflectionMat.MultiplyPoint(camPos);

        reflectionCamera.worldToCameraMatrix = currentCamera.worldToCameraMatrix * reflectionMat;

        Vector4 clipPlane = CameraSpacePlane(reflectionCamera, pos, normal, 1f);
        Matrix4x4 projection = currentCamera.projectionMatrix;
        CalculateObliqueMatrix(ref projection, clipPlane);
        reflectionCamera.projectionMatrix = projection;

        reflectionCamera.cullingMask = _reflectLayers.value & ~(1 << 4);
        reflectionCamera.targetTexture = _reflectionTexture;
        GL.invertCulling = true;

        reflectionCamera.transform.position = reflectedCamPos;
        reflectionCamera.transform.eulerAngles = new Vector3(
            0f,
            currentCamera.transform.eulerAngles.y,
            currentCamera.transform.eulerAngles.z);
        reflectionCamera.depthTextureMode = DepthTextureMode.Depth;
        reflectionCamera.Render();
        reflectionCamera.transform.position = currentCamera.transform.position;
        GL.invertCulling = false;

        Renderer renderer = GetComponent<Renderer>();
        Material[] materials = renderer.sharedMaterials;
        for (int i = 0; i < materials.Length; i++)
        {
            materials[i].SetTexture("_ReflectionTex", _reflectionTexture);
        }

        Matrix4x4 scale = Matrix4x4.Scale(new Vector3(
            1f / transform.lossyScale.x,
            1f / transform.lossyScale.y,
            1f / transform.lossyScale.z));
        Matrix4x4 localToWorld = transform.localToWorldMatrix * scale;
        Matrix4x4 projectionMatrix = Matrix4x4.TRS(
            new Vector3(0.5f, 0.5f, 0.5f),
            Quaternion.identity,
            new Vector3(0.5f, 0.5f, 0.5f)) * currentCamera.projectionMatrix;
        projectionMatrix = projectionMatrix * currentCamera.worldToCameraMatrix;
        projectionMatrix = projectionMatrix * localToWorld;

        for (int j = 0; j < materials.Length; j++)
        {
            materials[j].SetMatrix("_ProjMatrix", projectionMatrix);
        }
    }

    // RVA: 0x1698C84
    private void CreateMirrorObjects(Camera currentCamera, out Camera reflectionCamera)
    {
        if (!_reflectionTexture || _oldReflectionTextureSize != _reflectionTextureSize)
        {
            if (_reflectionTexture)
            {
                RenderTexture.ReleaseTemporary(_reflectionTexture);
            }

            _reflectionTexture = RenderTexture.GetTemporary(
                _reflectionTextureSize,
                _reflectionTextureSize,
                16);
            _reflectionTexture.name = "__MirrorReflection" + GetInstanceID();
            _reflectionTexture.isPowerOfTwo = true;
            _reflectionTexture.hideFlags = HideFlags.DontSave;
            _reflectionTexture.filterMode = FilterMode.Bilinear;
            _oldReflectionTextureSize = _reflectionTextureSize;
        }

        reflectionCamera = _reflectionCameras[currentCamera] as Camera;
        if (reflectionCamera)
        {
            return;
        }

        string name = string.Concat(
            "Mirror Refl Camera id",
            GetInstanceID(),
            " for ",
            currentCamera.GetInstanceID());
        GameObject go = new GameObject(name, new Type[]
        {
            typeof(Camera)
        });
        reflectionCamera = go.GetComponent<Camera>();
        reflectionCamera.enabled = false;
        reflectionCamera.transform.position = transform.position;
        reflectionCamera.transform.rotation = transform.rotation;
        go.hideFlags = HideFlags.HideAndDontSave;
        _reflectionCameras[currentCamera] = reflectionCamera;
    }

    // RVA: 0x1699150
    private void UpdateCamera(Camera currentCamera, Camera reflectionCamera)
    {
        reflectionCamera.clearFlags = currentCamera.clearFlags;
        reflectionCamera.backgroundColor = currentCamera.backgroundColor;
        reflectionCamera.farClipPlane = currentCamera.farClipPlane;
        reflectionCamera.nearClipPlane = currentCamera.nearClipPlane;
        reflectionCamera.orthographic = currentCamera.orthographic;
        reflectionCamera.fieldOfView = currentCamera.fieldOfView;
        reflectionCamera.aspect = currentCamera.aspect;
        reflectionCamera.orthographicSize = currentCamera.orthographicSize;
    }

    // RVA: 0x16994E4
    private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
    {
        Vector3 cpos = pos + normal * _clipPlaneOffset;
        Matrix4x4 m = cam.worldToCameraMatrix;
        Vector3 cposCam = m.MultiplyPoint(cpos);
        Vector3 normalCam = m.MultiplyVector(normal).normalized;
        Vector3 n = normalCam * sideSign;
        return new Vector4(n.x, n.y, n.z, -Vector3.Dot(cposCam, n));
    }

    // RVA: 0x16998E4
    private static float sgn(float a)
    {
        if (a > 0f)
        {
            return 1f;
        }
        if (a < 0f)
        {
            return -1f;
        }
        return 0f;
    }

    // RVA: 0x16996C8
    private static void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane)
    {
        Vector4 q = projection.inverse * new Vector4(
            sgn(clipPlane.x),
            sgn(clipPlane.y),
            1f,
            1f);
        Vector4 c = clipPlane * (2f / Vector4.Dot(clipPlane, q));
        projection[2] = c.x - projection[3];
        projection[6] = c.y - projection[7];
        projection[10] = c.z - projection[11];
        projection[14] = c.w - projection[15];
    }

    // RVA: 0x1699240
    private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
    {
        reflectionMat.m00 = 1f - 2f * plane[0] * plane[0];
        reflectionMat.m01 = -2f * plane[0] * plane[1];
        reflectionMat.m02 = -2f * plane[0] * plane[2];
        reflectionMat.m03 = -2f * plane[3] * plane[0];

        reflectionMat.m10 = -2f * plane[1] * plane[0];
        reflectionMat.m11 = 1f - 2f * plane[1] * plane[1];
        reflectionMat.m12 = -2f * plane[1] * plane[2];
        reflectionMat.m13 = -2f * plane[3] * plane[1];

        reflectionMat.m20 = -2f * plane[2] * plane[0];
        reflectionMat.m21 = -2f * plane[2] * plane[1];
        reflectionMat.m22 = 1f - 2f * plane[2] * plane[2];
        reflectionMat.m23 = -2f * plane[3] * plane[2];

        reflectionMat.m30 = 0f;
        reflectionMat.m31 = 0f;
        reflectionMat.m32 = 0f;
        reflectionMat.m33 = 1f;
    }

    // RVA: 0x1699904
    public MirrorReflection()
    {
        _reflectionCameras = new Hashtable();
        _reflectionTextureSize = 1024;
        _clipPlaneOffset = 0.07f;
    }
}
