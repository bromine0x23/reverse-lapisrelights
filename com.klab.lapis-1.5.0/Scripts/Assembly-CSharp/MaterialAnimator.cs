// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MaterialAnimator
//  按 MaterialStateController 的状态切换渲染器材质，并以 MaterialPropertyBlock
//  插值应用 MaterialClip 的属性/颜色/向量。
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class MaterialAnimator : MonoBehaviour
{
    public MaterialStateController controller;
    [System.NonSerialized] private MaterialState _currentState;
    public bool Playing;
    public float time
    {
        // RVA: 0x1F854D0
        get;
        // RVA: 0x1F854D8
        private set;
    }
    private Renderer renderer;

    public MaterialState Current
    {
        // RVA: 0x1F8549C
        get
        {
            if (_currentState == null)
            {
                _currentState = controller.Default;
            }
            return _currentState;
        }
        // RVA: 0x1F854C8
        set
        {
            _currentState = value;
        }
    }


    public Renderer Renderer
    {
        // RVA: 0x1F854E0
        get
        {
            if (renderer == null)
            {
                renderer = GetComponent<Renderer>();
            }
            return renderer;
        }
    }

    // RVA: 0x1F85540
    public void ChangeMatTo(MaterialState state)
    {
        if (state.materials == null)
        {
            return;
        }
        List<string> keywords = new List<string>();
        foreach (MaterialClip clip in state.Clips)
        {
            if (clip.from.type == PropertyType.keyword)
            {
                keywords.Add(clip.from.key);
            }
        }
        Material[] materials = new Material[state.materials.Length];
        for (int i = 0; i < state.materials.Length; i++)
        {
            Material mat = state.materials[i];
            if (mat == null)
            {
                mat = Renderer.materials[i];
            }
            materials[i] = mat;
            mat.shaderKeywords = keywords.ToArray();
        }
        Renderer.materials = materials;
    }

    // RVA: 0x1F85820
    public void ApplyProperties(float weight)
    {
        MaterialPropertyBlock block = MaterialPropertyBlockHelper.GetPropertyBlock(Renderer);
        MaterialState state = _currentState;
        if (state == null)
        {
            state = controller.Default;
            _currentState = state;
        }
        foreach (MaterialClip clip in state.Clips)
        {
            if (clip.from.type == PropertyType.value)
            {
                block.SetFloat(clip.from.propertyName,
                    clip.from.value + (clip.to.value - clip.from.value) * weight);
            }
            else if (clip.from.type == PropertyType.color)
            {
                Color color = Color.LerpUnclamped(clip.from.color, clip.to.color, weight);
                block.SetColor(clip.from.propertyName, color);
            }
            else if (clip.from.type == PropertyType.vector)
            {
                Vector4 vector = Vector4.LerpUnclamped(clip.from.vector, clip.to.vector, weight);
                block.SetVector(clip.from.propertyName, vector);
            }
        }
        Renderer.SetPropertyBlock(block);
    }

    // RVA: 0x1F85C58
    private void Update()
    {
        if (!Playing)
        {
            return;
        }
        MaterialState state = _currentState;
        if (state == null)
        {
            state = controller.Default;
            _currentState = state;
        }
        float weight = 1f;
        if (state.Duration > 0f)
        {
            time += Time.deltaTime;
            if (time > state.Duration)
            {
                time = state.Duration;
            }
            weight = state.Curve.Evaluate(time / state.Duration);
        }
        ApplyProperties(weight);
        MaterialState checkState = _currentState;
        if (checkState == null)
        {
            checkState = controller.Default;
            _currentState = checkState;
        }
        if (time >= checkState.Duration)
        {
            Playing = false;
        }
    }

    // RVA: 0x1F85D4C
    public void Play(string stateName = null)
    {
        if (!controller)
        {
            return;
        }
        MaterialState state = controller.GetState(stateName);
        if (state == null)
        {
            return;
        }
        if (Current == state)
        {
            return;
        }
        Playing = true;
        if (controller.OnStateEnter != null)
        {
            controller.OnStateEnter(Current, state);
        }
        _currentState = state;
        time = 0f;
        ChangeMatTo(state);
    }

    // RVA: 0x1F85FFC
    public void TestPlay()
    {
        MaterialState current = Current;
        int index = controller.States.IndexOf(current);
        int next = (index + 1) % controller.States.Count;
        Play(controller.States[next].StateName);
    }

    // RVA: 0x1F860C0
    public void Default()
    {
        Play("");
    }

    // RVA: 0x1F86110
    public MaterialAnimator()
    {
    }
}
