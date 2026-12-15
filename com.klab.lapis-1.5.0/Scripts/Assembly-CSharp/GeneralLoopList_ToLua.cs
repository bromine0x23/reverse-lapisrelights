// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GeneralLoopList_ToLua
//  将通用循环列表接入 Lua：首次 RefreshView 初始化 LoopListView2 并预建条目，
//  通过 LuaTable + LuaFunction(table, index, item.gameObject) 驱动条目刷新。
// =============================================================================

using System.Collections.Generic;
using LuaInterface;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public class GeneralLoopList_ToLua : MonoBehaviour
{
    public LoopListView2 scrollView;
    public string ItemPrefabName;
    private int count;
    private LuaTable table;
    private LuaFunction RefreshCallBack;
    private List<LoopListViewItem2> caches;

    // RVA: 0x192CF1C
    public void RefreshView(int itemCount, LuaTable table, LuaFunction callback)
    {
        count = itemCount;
        this.table = table;
        RefreshCallBack = callback;
        if (!scrollView.mListViewInited)
        {
            caches.Clear();
            scrollView.mScrollRect = GetComponent<ScrollRect>();
            scrollView.mContainerTrans = scrollView.mScrollRect.content;
            scrollView.InitItemPool();
            for (int i = 0; i < itemCount; i++)
            {
                LoopListViewItem2 item = scrollView.NewListViewItem(ItemPrefabName);
                if (table != null && RefreshCallBack != null)
                {
                    RefreshCallBack.Call(table, i, item.gameObject);
                }
                caches.Add(item);
            }
            scrollView.mListViewInited = true;
        }
        scrollView.enabled = false;
    }

    // RVA: 0x192D0D8
    public void RefreshView()
    {
        for (int i = 0; i < caches.Count; i++)
        {
            if (table != null && RefreshCallBack != null)
            {
                RefreshCallBack.Call(table, i, caches[i].gameObject);
            }
        }
    }

    // RVA: 0x192D1D4
    private LoopListViewItem2 onGetItemByIndex(LoopListView2 Listview, int index)
    {
        if (index < 0 || count <= index)
        {
            return null;
        }
        LoopListViewItem2 item = Listview.NewListViewItem(ItemPrefabName);
        if (!item.IsInitHandlerCalled)
        {
            item.IsInitHandlerCalled = true;
        }
        if (table != null && RefreshCallBack != null)
        {
            RefreshCallBack.Call(table, index, item.gameObject);
        }
        return item;
    }

    // RVA: 0x192D2CC
    public GeneralLoopList_ToLua()
    {
        caches = new List<LoopListViewItem2>();
    }
}
