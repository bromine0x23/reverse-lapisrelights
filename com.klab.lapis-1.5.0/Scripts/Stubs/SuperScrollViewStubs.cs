// =============================================================================
//  Lapis Re:Lights 1.5.0 — Stubs
//  SuperScrollView 最小桩（HistoryDisplay 引用）
//  仅保留反汇编中实际调用的成员。
// =============================================================================

using System;
using UnityEngine;

namespace SuperScrollView
{
    public class LoopListViewInitParam
    {
    }

    public class LoopListView2 : MonoBehaviour
    {
        public bool mListViewInited;

        public void InitListView(
            int itemTotalCount,
            Func<LoopListView2, int, LoopListViewItem2> onGetItemByIndex,
            LoopListViewInitParam initParam)
        {
        }

        public void SetListItemCount(int itemCount, bool resetPos = true)
        {
        }

        public LoopListViewItem2 NewListViewItem(string itemPrefabName)
        {
            return null;
        }

        public void MovePanelToItemIndex(int itemIndex, float offset)
        {
        }
    }

    public class LoopListViewItem2 : MonoBehaviour
    {
        public bool IsInitHandlerCalled { get; set; }
    }
}
