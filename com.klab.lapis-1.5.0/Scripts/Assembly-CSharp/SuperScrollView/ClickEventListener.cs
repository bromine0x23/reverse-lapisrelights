// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SuperScrollView
{
public class ClickEventListener : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
{
	private Action<GameObject> mClickedHandler;
	private Action<GameObject> mDoubleClickedHandler;
	private Action<GameObject> mOnPointerDownHandler;
	private Action<GameObject> mOnPointerUpHandler;
	private bool mIsPressed;
	public bool IsPressd
	{
// RVA: 0x1D76FDC
		get
		{
			return mIsPressed;
		}
	}
// RVA: 0x1D76F24
	public static ClickEventListener Get(GameObject obj)
	{
		ClickEventListener listener = obj.GetComponent<ClickEventListener>();
		if (listener == null) listener = obj.AddComponent<ClickEventListener>();
		return listener;
	}
// RVA: 0x1D76FE4
	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.clickCount == 2) mDoubleClickedHandler?.Invoke(gameObject);
		else mClickedHandler?.Invoke(gameObject);
	}
// RVA: 0x1D77084
	public void SetClickEventHandler(Action<GameObject> handler)
	{
		mClickedHandler = handler;
	}
// RVA: 0x1D7708C
	public void SetDoubleClickEventHandler(Action<GameObject> handler)
	{
		mDoubleClickedHandler = handler;
	}
// RVA: 0x1D77094
	public void SetPointerDownHandler(Action<GameObject> handler)
	{
		mOnPointerDownHandler = handler;
	}
// RVA: 0x1D7709C
	public void SetPointerUpHandler(Action<GameObject> handler)
	{
		mOnPointerUpHandler = handler;
	}
// RVA: 0x1D770A4
	public void OnPointerDown(PointerEventData eventData)
	{
		mIsPressed = true;
		mOnPointerDownHandler?.Invoke(gameObject);
	}
// RVA: 0x1D77120
	public void OnPointerUp(PointerEventData eventData)
	{
		mIsPressed = false;
		mOnPointerUpHandler?.Invoke(gameObject);
	}
// RVA: 0x1D77198
	public ClickEventListener()
	{
	}
}

}
