// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GooglePlayGames.OurUtils
{
public class PlayGamesHelperObject : MonoBehaviour
{
	private static PlayGamesHelperObject instance;
	private static bool sIsDummy;
	private static List<Action> sQueue;
	private List<Action> localQueue;
	private static bool sQueueEmpty;
	private static List<Action<bool>> sPauseCallbackList;
	private static List<Action<bool>> sFocusCallbackList;
// RVA: 0x17FCDB4
	public static void CreateObject()
	{
	}
// RVA: 0x17FCFB4
	public void Awake()
	{
	}
// RVA: 0x17FD030
	public void OnDisable()
	{
	}
// RVA: 0x17FD100
	public static void RunCoroutine(IEnumerator action)
	{
	}
// RVA: 0x17FC33C
	public static void RunOnGameThread(Action action)
	{
	}
// RVA: 0x17FD234
	public void Update()
	{
	}
// RVA: 0x17FD444
	public void OnApplicationFocus(bool focused)
	{
	}
// RVA: 0x17FD6CC
	public void OnApplicationPause(bool paused)
	{
	}
// RVA: 0x17FD954
	public static void AddFocusCallback(Action<bool> callback)
	{
	}
// RVA: 0x17FDA24
	public static bool RemoveFocusCallback(Action<bool> callback)
	{
		return default(bool);
	}
// RVA: 0x17FDAA8
	public static void AddPauseCallback(Action<bool> callback)
	{
	}
// RVA: 0x17FDB78
	public static bool RemovePauseCallback(Action<bool> callback)
	{
		return default(bool);
	}
// RVA: 0x17FCF44
	public PlayGamesHelperObject()
	{
	}
}

}
