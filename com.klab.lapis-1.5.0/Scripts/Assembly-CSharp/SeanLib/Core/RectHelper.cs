// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

namespace SeanLib.Core
{
public static class RectHelper
{
	// RVA: 0x1951C1C
	public static Rect Rect100 = new Rect(0f, 0f, 100f, 100f);
	public static Rect Rect20 = new Rect(0f, 0f, 20f, 20f);
	public static Rect Rect0 = new Rect(0f, 0f, 0f, 0f);
// RVA: 0x1951674
	public static Vector2 Center(this Rect rect)
	{
		return rect.position + new Vector2(rect.width * 0.5f, rect.height * 0.5f);
	}
// RVA: 0x1951754
	public static Vector2 TopLeft(this Rect rect)
	{
		return rect.position;
	}
// RVA: 0x1951780
	public static Vector2 TopRight(this Rect rect)
	{
		Vector2 p = rect.position;
		return new Vector2(p.x + rect.width, p.y);
	}
// RVA: 0x1951814
	public static Vector2 BottomLeft(this Rect rect)
	{
		Vector2 p = rect.position;
		return new Vector2(p.x, p.y + rect.height);
	}
// RVA: 0x19518A8
	public static Vector2 BottomRight(this Rect rect)
	{
		return rect.position + new Vector2(rect.width, rect.height);
	}
// RVA: 0x1951980
	public static Rect ToPostion(this Rect rect, Vector2 pos)
	{
		return new Rect(rect) { position = pos };
	}
// RVA: 0x19519D4
	public static Rect SizeNew(this Rect rect, float sizeDelta)
	{
		return new Rect(rect.position.x - sizeDelta, rect.position.y - sizeDelta,
			sizeDelta * 2f + rect.width, sizeDelta * 2f + rect.height);
	}
// RVA: 0x1951A74
	public static Rect WidthNew(this Rect rect, float NewWidth)
	{
		return new Rect(rect) { width = NewWidth };
	}
// RVA: 0x1951AC0
	public static Rect HeightNew(this Rect rect, float NewHeight)
	{
		return new Rect(rect) { height = NewHeight };
	}
// RVA: 0x1951B0C
	public static Rect Delta(this Rect rect, Vector2 delta)
	{
		return new Rect(rect.position + delta, new Vector2(rect.width, rect.height));
	}
}

}
