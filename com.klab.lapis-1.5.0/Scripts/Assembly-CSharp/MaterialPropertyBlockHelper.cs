// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MaterialPropertyBlockHelper
//  来源：dump_model.json + IDA ARM64（0x1F88364 / 0x1F88464 / 0x1F85B44 / 0x1F88500）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MaterialPropertyBlockHelper
{
    public static Dictionary<Renderer, MaterialPropertyBlock> RenderBlocks;
    public static Dictionary<Renderer, Dictionary<int, MaterialPropertyBlock>> MatBlocks;

    // RVA: 0x1F88364
    static MaterialPropertyBlockHelper()
    {
        RenderBlocks = new Dictionary<Renderer, MaterialPropertyBlock>();
        MatBlocks = new Dictionary<Renderer, Dictionary<int, MaterialPropertyBlock>>();
        SceneManager.activeSceneChanged += SceneChanged;
    }

    // RVA: 0x1F88464
    private static void SceneChanged(Scene arg0, Scene arg1)
    {
        RenderBlocks.Clear();
        MatBlocks.Clear();
    }

    // RVA: 0x1F85B44
    public static MaterialPropertyBlock GetPropertyBlock(this Renderer renderer)
    {
        MaterialPropertyBlock block;
        if (RenderBlocks.TryGetValue(renderer, out block))
        {
            return block;
        }

        block = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(block);
        RenderBlocks[renderer] = block;
        return block;
    }

    // RVA: 0x1F88500
    public static MaterialPropertyBlock GetPropertyBlock(this Renderer renderer, int matIndex)
    {
        Dictionary<int, MaterialPropertyBlock> blocks;
        if (!MatBlocks.TryGetValue(renderer, out blocks))
        {
            blocks = new Dictionary<int, MaterialPropertyBlock>();
            MatBlocks[renderer] = blocks;
        }

        MaterialPropertyBlock block;
        if (blocks.TryGetValue(matIndex, out block))
        {
            return block;
        }

        block = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(block, matIndex);
        blocks[matIndex] = block;
        return block;
    }
}
