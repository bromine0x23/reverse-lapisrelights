// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  OverdrawMonitor
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using UnityEngine;

public class OverdrawMonitor : MonoBehaviour
{
    private Camera _overdrawCamera;
    private RenderTexture _overdrawTexture;
    private Shader _replacementShader;
    private Material _overdrawDisplayMaterial;
    private ComputeBuffer _resultBuffer;
    private ComputeShader _computeShader;
    private const int _dataSize = 16384;
    private int[] _inputData;
    private int[] _resultData;
    private float OverdrawRatio;
    private CameraClearFlags previourClearFlags;
    private Color previousBackgroundColor;
    private RenderTexture previourRenderTarget;
    private GUIStyle fontStyle;

    public float AverageOverdraw
    {
        // RVA: 0x16AD2D8
        get;
        // RVA: 0x16AD2E0
        private set;
    }

    private float accumulatedIntervalOverdraw;
    private long intervalFrames;
    private float intervalTime;
    public float SampleTime;

    // RVA: 0x16AD2E8
    private void Awake()
    {
        _overdrawCamera = GetComponent<Camera>();
        RecreateTexture();
        RecreateComputeBuffer();
        for (int i = 0; i < _inputData.Length; i++)
        {
            _inputData[i] = 0;
        }
        _replacementShader = Resources.Load<Shader>("Shaders/DebugOverdraw");
        _computeShader = Resources.Load<ComputeShader>("Shaders/OverdrawParallelReduction");
        Shader displayShader = Resources.Load<Shader>("Shaders/DebugOverdrawDisplay");
        _overdrawDisplayMaterial = new Material(displayShader);
    }

    // RVA: 0x16AD638
    private void OnDestroy()
    {
        RenderTexture.ReleaseTemporary(_overdrawTexture);
        _resultBuffer.Release();
    }

    // RVA: 0x16AD670
    private void OnEnable()
    {
        previourClearFlags = _overdrawCamera.clearFlags;
        previousBackgroundColor = _overdrawCamera.backgroundColor;
        previourRenderTarget = _overdrawCamera.targetTexture;
        _overdrawCamera.clearFlags = CameraClearFlags.SolidColor;
        _overdrawCamera.backgroundColor = Color.black;
        _overdrawCamera.SetTargetBuffers(_overdrawTexture.colorBuffer, _overdrawTexture.depthBuffer);
        _overdrawCamera.SetReplacementShader(_replacementShader, "RenderType");
    }

    // RVA: 0x16AD79C
    private void OnDisable()
    {
        _overdrawCamera.clearFlags = previourClearFlags;
        _overdrawCamera.backgroundColor = previousBackgroundColor;
        _overdrawCamera.targetTexture = previourRenderTarget;
        _overdrawCamera.ResetReplacementShader();
    }

    // RVA: 0x16AD808
    private void OnGUI()
    {
        intervalTime += Time.deltaTime;
        if (intervalTime > SampleTime)
        {
            intervalTime -= SampleTime;
            float frames = (float)intervalFrames;
            float average = accumulatedIntervalOverdraw / frames;
            accumulatedIntervalOverdraw = 0f;
            AverageOverdraw = average;
            intervalFrames = 0;
        }

        fontStyle.fontSize = 40;
        fontStyle.normal.background = null;
        if (AverageOverdraw <= 1.5f)
        {
            fontStyle.normal.textColor = new Color(0f, 1f, 0f);
        }
        else if (AverageOverdraw > 2.5f)
        {
            fontStyle.normal.textColor = new Color(1f, 0f, 1f);
        }
        else
        {
            fontStyle.normal.textColor = new Color(1f, 1f, 0f);
        }
        GUILayoutOption[] options = new GUILayoutOption[]
        {
            GUILayout.Height(50f),
            GUILayout.Width(300f)
        };
        GUILayout.TextArea("Average Overdraw:" + AverageOverdraw, fontStyle, options);
    }

    // RVA: 0x16ADA98
    private void OnPreRender()
    {
        RenderBuffer colorBuffer = _overdrawTexture.colorBuffer;
        RenderBuffer depthBuffer = _overdrawTexture.depthBuffer;
        _overdrawCamera.SetTargetBuffers(colorBuffer, depthBuffer);
    }

    // RVA: 0x16ADB08
    private void OnPostRender()
    {
        RecreateTexture();
        RecreateComputeBuffer();
        int kernel = _computeShader.FindKernel("CSMain");
        _resultBuffer.SetData(_inputData);
        _computeShader.SetTexture(kernel, "Overdraw", _overdrawTexture);
        _computeShader.SetBuffer(kernel, "Output", _resultBuffer);
        int width = _overdrawTexture.width;
        int height = _overdrawTexture.height;
        int threadGroupsX = width / 32;
        int threadGroupsY = height / 32;
        _computeShader.Dispatch(kernel, threadGroupsX, threadGroupsY, 1);
        _resultBuffer.GetData(_resultData);
        float sum = 0f;
        for (int i = 0; i < _resultData.Length; i++)
        {
            sum += (float)_resultData[i];
        }
        int denominator = (threadGroupsX * threadGroupsY) << 10;
        float overdrawRatio = sum / (float)denominator;
        OverdrawRatio = overdrawRatio;
        accumulatedIntervalOverdraw += overdrawRatio;
        intervalFrames++;
    }

    // RVA: 0x16ADCF0
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(_overdrawTexture, destination, _overdrawDisplayMaterial);
    }

    // RVA: 0x16AD41C
    private void RecreateTexture()
    {
        if (_overdrawTexture == null)
        {
            _overdrawTexture = RenderTexture.GetTemporary(_overdrawCamera.pixelWidth, _overdrawCamera.pixelHeight, 24, (RenderTextureFormat)14);
            _overdrawTexture.enableRandomWrite = true;
        }
        if (_overdrawCamera.pixelWidth != _overdrawTexture.width || _overdrawCamera.pixelHeight != _overdrawTexture.height)
        {
            RenderTexture.ReleaseTemporary(_overdrawTexture);
            _overdrawTexture = RenderTexture.GetTemporary(_overdrawCamera.pixelWidth, _overdrawCamera.pixelHeight, 24, (RenderTextureFormat)14);
            _overdrawTexture.enableRandomWrite = true;
        }
    }

    // RVA: 0x16AD5BC
    private void RecreateComputeBuffer()
    {
        if (_resultBuffer == null)
        {
            _resultBuffer = new ComputeBuffer(_resultData.Length, 4);
        }
    }

    // RVA: 0x16ADD74
    public OverdrawMonitor()
    {
        _inputData = new int[_dataSize];
        _resultData = new int[_dataSize];
        fontStyle = new GUIStyle();
        SampleTime = 1f;
    }
}
