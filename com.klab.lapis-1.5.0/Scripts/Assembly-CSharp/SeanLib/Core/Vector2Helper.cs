// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

namespace SeanLib.Core
{
public static class Vector2Helper
{
// RVA: 0x1953130
	public static Vector2 DeltaX(this Vector2 vector2, float deltaX)
	{
		vector2.x += deltaX;
		return vector2;
	}
// RVA: 0x1953138
	public static Vector2 DeltaY(this Vector2 vector2, float deltaY)
	{
		vector2.y += deltaY;
		return vector2;
	}
// RVA: 0x19517E4
	public static Vector2 DeltaXNew(this Vector2 vector2, float deltaX)
	{
		return new Vector2(vector2.x + deltaX, vector2.y);
	}
// RVA: 0x1951878
	public static Vector2 DeltaYNew(this Vector2 vector2, float deltaY)
	{
		return new Vector2(vector2.x, vector2.y + deltaY);
	}
}

}
