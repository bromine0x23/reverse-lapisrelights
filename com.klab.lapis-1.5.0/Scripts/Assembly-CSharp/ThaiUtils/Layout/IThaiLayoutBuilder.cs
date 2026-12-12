// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ThaiUtils.Layout.IThaiLayoutBuilder
//  来源：Il2CppDumper 元数据（接口，无实现体）
// =============================================================================

using System.Collections.Generic;
using ThaiUtils.UnitParser;

namespace ThaiUtils.Layout
{
    public interface IThaiLayoutBuilder
    {
        // RVA: -1 (接口)
        TextUnit Build(string text, int textIndex, ThaiUnit unit, List<CharacterType> characterTypes, int characterTypeIndex);
    }
}
