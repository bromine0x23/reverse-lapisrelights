// Lapis Re:Lights 1.5.0 — dump.cs + ARM64 libil2cpp.so
// 重复的布局和闭包逻辑提取为私有辅助方法；原始入口标有 RVA。
using System.Collections.Generic;
using DG.Tweening;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public static class UITweenUtil
{
    private static Dictionary<int, List<TweenObj>> TweenDictionary;

    // RVA: 0x1E070F0
    public static Tweener DoLocalMoveX(Transform trans, float endValue, float duration)
    {
        return trans.DOLocalMoveX(endValue, duration, false);
    }

    // RVA: 0x1E070FC
    public static Tweener DoLocalMoveY(Transform trans, float endValue, float duration)
    {
        return trans.DOLocalMoveY(endValue, duration, false);
    }

    private static CanvasGroup GetCanvas(Transform item)
    {
        CanvasGroup canvas = item.GetComponent<CanvasGroup>();
        if (canvas == null) canvas = item.gameObject.AddComponent<CanvasGroup>();
        return canvas;
    }

    private static Tween Fade(CanvasGroup canvas, float end, float time)
    {
        return DOTween.To(() => canvas.alpha, a => canvas.alpha = a, end, time);
    }

    private static void Delay(Transform owner, float duration, TweenCallback callback)
    {
        float timeCount = 0f;
        Tween timer = DOTween.To(() => timeCount, t => timeCount = t, 1f, duration);
        timer.onComplete += callback;
        AddTweenDictionary(owner.GetInstanceID(), timer);
    }

    private static void DelayInt(Transform owner, float duration, TweenCallback callback)
    {
        int timeCount = 0;
        Tween timer = DOTween.To(() => timeCount, t => timeCount = t, 1, duration);
        timer.onComplete += callback;
        AddTweenDictionary(owner.GetInstanceID(), timer);
    }

    private static void FinishLayout(UnityEngine.UI.LayoutGroup group, LuaFunction callback, LuaTable caller)
    {
        if (callback != null && caller != null)
        {
            callback.Call(caller);
            callback.Dispose();
        }
        group.enabled = true;
    }

    // RVA: 0x1E07108
    public static void DoListAnimation(Transform content, float distance, float time, LuaFunction luaCallBack = null, LuaTable caller = null)
    {
        if (content.childCount == 0) return;
        GridLayoutGroup group = content.GetComponent<GridLayoutGroup>();
        content.parent.GetComponent<RectTransform>();
        content.parent.GetComponent<UIScrollView>();
        RectTransform finalTransform = content.GetChild(content.childCount - 1) as RectTransform;
        group.enabled = false;
        for (int i = 0; i < content.childCount; i++)
        {
            RectTransform item = content.GetChild(i) as RectTransform;
            item.anchorMin = new Vector2(0f, 1f);
            item.anchorMax = new Vector2(0f, 1f);
            item.sizeDelta = group.cellSize;
            float left = group.padding.left;
            float y = -group.padding.top - (group.cellSize.y * .5f + (group.cellSize.y + group.spacing.y) * i);
            item.localPosition = new Vector3(-left - distance, y, item.localPosition.z);
            CanvasGroup canvas = GetCanvas(item);
            canvas.alpha = 0f;
            Delay(content, time * .5f * i, () =>
            {
                Tween fade = Fade(canvas, 1f, time);
                AddTweenDictionary(content.GetInstanceID(), fade);
                Tween move = DoLocalMoveX(item, -left, time);
                if (item == finalTransform) move.onComplete += () => FinishLayout(group, luaCallBack, caller);
                AddTweenDictionary(content.GetInstanceID(), move);
            });
        }
    }

    // RVA: 0x1E07908
    public static void DoListAnimationUp(Transform content, float distance, float time, LuaFunction luaCallBack = null, LuaTable caller = null)
    {
        if (content == null || content.childCount == 0) return;
        GridLayoutGroup group = content.GetComponent<GridLayoutGroup>();
        if (group == null)
        {
            SpecialDoListAnimationUp(content as RectTransform, distance, time, null, null);
            return;
        }
        AnimateGrid(content, group, distance, time, luaCallBack, caller, null, true, false);
    }

    // RVA: 0x1E088DC
    public static void DoPosAnimationUp(Transform content, float distance, float time, float pos)
    {
        if (content == null || content.childCount == 0) return;
        AnimateGrid(content, content.GetComponent<GridLayoutGroup>(), distance, time, null, null, pos, true, false);
    }

    // RVA: 0x1E092A4
    public static void DoNoUpdateAnimationUp(Transform content, float distance, float time)
    {
        if (content.childCount == 0) return;
        GridLayoutGroup group = content.GetComponent<GridLayoutGroup>();
        if (group == null)
        {
            SpecialDoListAnimationUp(content as RectTransform, distance, time, null, null);
            return;
        }
        AnimateGrid(content, group, distance, time, null, null, null, false, false);
    }

    private static void AnimateGrid(Transform content, GridLayoutGroup group, float distance, float time,
        LuaFunction callback, LuaTable caller, float? pos, bool updateScroll, bool bossRaid)
    {
        RectTransform viewport = content.parent.GetComponent<RectTransform>();
        UIScrollView scrollView = content.parent.GetComponent<UIScrollView>();
        RectTransform last = updateScroll ? content.GetChild(content.childCount - 1) as RectTransform : null;
        RectTransform finalTransform = last;
        int finalIndex = content.childCount;
        float top = group.padding.top;
        float left = updateScroll ? group.padding.left : 0f;
        group.enabled = false;
        if (updateScroll)
        {
            float update = 0f;
            Tween refresh = DOTween.To(() => update, t => update = t, 1f, time + time * .5f * (content.childCount - 1));
            refresh.onUpdate = () => scrollView.SetInitVisibleEntriesData();
            AddTweenDictionary(content.GetInstanceID(), refresh);
        }
        int animated = 0;
        for (int i = 0; i < content.childCount; i++)
        {
            RectTransform item = content.GetChild(i) as RectTransform;
            item.anchorMin = new Vector2(0f, 1f);
            item.anchorMax = new Vector2(0f, 1f);
            item.sizeDelta = group.cellSize;
            float height = group.cellSize.y;
            float x = left == 0f ? 0f : (viewport.rect.width - group.cellSize.x) * .5f - left;
            float y = (bossRaid ? -height * .5f : (viewport.rect.height - height) * .5f)
                - top - (height + group.spacing.y) * i;
            if (item == last && y + height * .5f - pos.GetValueOrDefault() < -viewport.rect.height * .5f)
            {
                finalIndex = i;
                finalTransform = item;
            }
            if (i > finalIndex || (pos.HasValue && y - height > pos.Value))
            {
                item.localPosition = new Vector3(bossRaid ? -x : 0f, y, item.localPosition.z);
                continue;
            }
            item.localPosition = new Vector3(-x, y - distance, item.localPosition.z);
            CanvasGroup canvas = GetCanvas(item);
            canvas.alpha = 0f;
            Delay(content, time * .5f * animated++, () =>
            {
                Tween fade = Fade(canvas, 1f, time);
                AddTweenDictionary(content.GetInstanceID(), fade);
                Tween move = DoLocalMoveY(item, item.localPosition.y + distance, time);
                if (item == finalTransform)
                {
                    move.onComplete += () =>
                    {
                        if (updateScroll) scrollView.SetInitVisibleEntriesData();
                        FinishLayout(group, callback, caller);
                    };
                }
                AddTweenDictionary(content.GetInstanceID(), move);
            });
        }
    }

    // RVA: 0x1E08320
    private static void SpecialDoListAnimationUp(RectTransform content, float distance, float time, LuaFunction luaCallBack = null, LuaTable caller = null)
    {
        if (content.childCount == 0) return;
        VerticalLayoutGroup group = content.GetComponent<VerticalLayoutGroup>();
        RectTransform last = content.GetChild(content.childCount - 1) as RectTransform;
        float top = group.padding.top;
        group.enabled = false;
        for (int i = 0; i < content.childCount; i++)
        {
            RectTransform item = content.GetChild(i) as RectTransform;
            item.anchorMin = new Vector2(0f, 1f);
            item.anchorMax = new Vector2(0f, 1f);
            float y;
            if (i == 0) y = -(top + item.sizeDelta.y * .5f) - distance;
            else
            {
                RectTransform previous = content.GetChild(i - 1) as RectTransform;
                y = previous.localPosition.y - ((previous.sizeDelta.y + item.sizeDelta.y) * .5f + group.spacing);
            }
            item.localPosition = new Vector3(0f, y, item.localPosition.z);
            CanvasGroup canvas = GetCanvas(item);
            canvas.alpha = 0f;
            Delay(content, time * .5f * i, () =>
            {
                Tween fade = Fade(canvas, 1f, time);
                AddTweenDictionary(content.GetInstanceID(), fade);
                Tween move = DoLocalMoveY(item, item.localPosition.y + distance, time);
                if (item == last) move.onComplete += () => FinishLayout(group, luaCallBack, caller);
                AddTweenDictionary(content.GetInstanceID(), move);
            });
        }
    }

    // RVA: 0x1E09A40
    public static void BossRaidOverAnimation(Transform content, float distance, float time)
    {
        if (content == null || content.childCount == 0) return;
        AnimateGrid(content, content.GetComponent<GridLayoutGroup>(), distance, time, null, null, null, true, true);
    }

    // RVA: 0x1E0A344
    public static void FillAmountAnim(Image img, float start, float end, float time)
    {
        if (!img) return;
        img.fillAmount = start;
        Tween tween = DOTween.To(() => img.fillAmount, v => img.fillAmount = v, end, time);
        AddTweenDictionary(img.GetInstanceID(), tween);
    }

    // RVA: 0x1E0A514
    public static void CommonTweenRight(Transform parent, float distance, float time)
    {
        if (parent.childCount == 0) return;
        GridLayoutGroup grid = parent.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            SpecialCommonTweenRight(parent as RectTransform, distance, time, grid);
            return;
        }
        VerticalLayoutGroup vertical = parent.GetComponent<VerticalLayoutGroup>();
        if (vertical != null)
        {
            VerticalLayoutGroupTween(parent as RectTransform, distance, time, vertical);
            return;
        }
        int count = 0;
        for (int i = 0; i < parent.childCount; i++)
        {
            RectTransform item = parent.GetChild(i) as RectTransform;
            if (!item.gameObject.activeSelf) continue;
            item.localPosition = new Vector3(item.localPosition.x - distance, item.localPosition.y, item.localPosition.z);
            ScheduleRight(parent, item, distance, time, ++count, null, null);
        }
    }

    private static void ScheduleRight(Transform parent, RectTransform item, float distance, float time,
        int order, System.Func<bool> isLast, TweenCallback finish)
    {
        CanvasGroup canvas = GetCanvas(item);
        canvas.alpha = 0f;
        Delay(parent, time * .5f * order, () =>
        {
            Tween fade = Fade(canvas, 1f, time);
            Tween move = DoLocalMoveX(item, item.localPosition.x + distance, time);
            if (isLast != null && isLast()) move.onComplete += finish;
            AddTweenDictionary(parent.GetInstanceID(), fade);
            AddTweenDictionary(parent.GetInstanceID(), move);
        });
    }

    // RVA: 0x1E0AF9C
    public static void VerticalLayoutGroupTween(RectTransform parent, float distance, float time, VerticalLayoutGroup group)
    {
        group.enabled = false;
        float top = group.padding.top;
        float x = (group.padding.left + parent.rect.width) * .5f;
        RectTransform last = null;
        int count = 0;
        for (int i = 0; i < parent.childCount; i++)
        {
            RectTransform item = parent.GetChild(i) as RectTransform;
            if (!item.gameObject.activeSelf) continue;
            last = item;
            float height = item.rect.height;
            item.anchorMax = new Vector2(0f, 1f);
            item.anchorMin = new Vector2(0f, 1f);
            float y = parent.rect.height * .5f - (top + height * .5f) - (item.rect.height + group.spacing) * count;
            item.localPosition = new Vector3(x - distance, y, item.localPosition.z);
            ScheduleRight(parent, item, distance, time, count++, () => last == item, () => group.enabled = true);
        }
    }

    // RVA: 0x1E0AAB8
    public static void SpecialCommonTweenRight(Transform parent, float distance, float time, GridLayoutGroup group)
    {
        UIScrollView scroll = parent.parent.GetComponent<UIScrollView>();
        RectTransform viewport = parent.parent.GetComponent<RectTransform>();
        float top = group.padding.top;
        group.enabled = false;
        RectTransform last = parent.GetChild(parent.childCount - 1) as RectTransform;
        for (int i = 0; i < parent.childCount; i++)
        {
            RectTransform item = parent.GetChild(i) as RectTransform;
            float y = (viewport.rect.height - group.cellSize.y) * .5f - top - (group.cellSize.y + group.spacing.y) * i;
            item.localPosition = new Vector3(item.localPosition.x - distance, y, item.localPosition.z);
            ScheduleRight(parent, item, distance, time, i, () => last == item && scroll != null,
                () => scroll.ResetScrollView(parent.childCount, true));
        }
    }

    // RVA: 0x1E0B548
    public static void SingleTween(Transform transform, string direction, float distance, float time)
    {
        SingleTween(transform, direction, distance, time, false);
    }

    // RVA: 0x1E0B788
    public static void SingleTween(Transform transform, string direction, float distance, float time, bool alpha)
    {
        Tween move;
        if (direction == "x")
        {
            transform.localPosition = new Vector3(transform.localPosition.x - distance, transform.localPosition.y, transform.localPosition.z);
            move = DoLocalMoveX(transform, transform.localPosition.x + distance, time);
        }
        else if (direction == "y")
        {
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y - distance, transform.localPosition.z);
            move = DoLocalMoveY(transform, transform.localPosition.y + distance, time);
        }
        else return;
        if (alpha)
        {
            CanvasGroup canvas = GetCanvas(transform);
            canvas.alpha = 0f;
            Tween fade = Fade(canvas, 1f, time);
            AddTweenDictionary(transform.GetInstanceID(), fade);
        }
        AddTweenDictionary(transform.GetInstanceID(), move);
    }

    // RVA: 0x1E0BB6C
    public static void PageTeamTween(Transform content, float distance, float time, bool alpha)
    {
        for (int i = 0; i < content.childCount; i++)
        {
            RectTransform item = content.GetChild(i) as RectTransform;
            item.localPosition = new Vector3(item.localPosition.x, item.localPosition.y - distance, item.localPosition.z);
            CanvasGroup canvas = null;
            if (alpha)
            {
                canvas = GetCanvas(item);
                canvas.alpha = 0f;
            }
            Delay(content, time * .5f * i, () =>
            {
                if (alpha)
                {
                    Tween fade = Fade(canvas, 1f, time);
                    AddTweenDictionary(content.GetInstanceID(), fade);
                }
                Tween move = DoLocalMoveY(item, item.localPosition.y + distance, time);
                AddTweenDictionary(content.GetInstanceID(), move);
            });
        }
    }

    // RVA: 0x1E0C0D8
    public static void AlphaTween(Transform transform, float start, float end, float time, float delay)
    {
        CanvasGroup canvas = GetCanvas(transform);
        DelayInt(transform, delay, () =>
        {
            canvas.alpha = start;
            Tween fade = Fade(canvas, end, time);
            AddTweenDictionary(transform.GetInstanceID(), fade);
        });
    }

    // RVA: 0x1E0C33C
    public static void GroupAlphaAnim(Transform content, float time)
    {
        for (int i = 0; i < content.childCount; i++)
        {
            RectTransform item = content.GetChild(i) as RectTransform;
            if (item.name.IndexOf("Path") != -1) continue;
            CanvasGroup canvas = GetCanvas(item);
            canvas.alpha = 0f;
            Tween fade = Fade(canvas, 1f, time);
            GameObject effect = item.Find("Panel/Effect")?.gameObject;
            GameObject enableEffect = item.Find("Panel/EnableEffect")?.gameObject;
            if (effect != null)
            {
                effect.SetActive(false);
                enableEffect.SetActive(false);
            }
            fade.onComplete += () =>
            {
                if (effect == null) return;
                if (!item.Find("Panel/Lock").gameObject.activeSelf) effect.SetActive(true);
                enableEffect.SetActive(false);
            };
            AddTweenDictionary(content.GetInstanceID(), fade);
        }
    }

    // RVA: 0x1E0C7A4
    public static void OrderAlphaAnim(Transform content, float time)
    {
        int count = 0;
        for (int i = 0; i < content.childCount; i++)
        {
            RectTransform item = content.GetChild(i) as RectTransform;
            if (item.name.IndexOf("Path") != -1) continue;
            CanvasGroup canvas = GetCanvas(item);
            canvas.alpha = 0f;
            DelayInt(content, time * .5f * count++, () =>
            {
                Tween fade = Fade(canvas, 1f, time);
                AddTweenDictionary(content.GetInstanceID(), fade);
            });
        }
    }

    // RVA: 0x1E0CAEC
    public static void SetGroupAlpha(Transform content, float alpha)
    {
        for (int i = 0; i < content.childCount; i++)
        {
            RectTransform item = content.GetChild(i) as RectTransform;
            if (item.name.IndexOf("Path") == -1) GetCanvas(item).alpha = alpha;
        }
    }

    // RVA: 0x1E076EC
    private static void AddTweenDictionary(int key, Tween tween)
    {
        TweenObj tweenObj = new TweenObj(tween, null, null);
        List<TweenObj> list = TweenDictionary.ContainsKey(key) ? TweenDictionary[key] : null;
        if (list == null)
        {
            list = new List<TweenObj>();
            TweenDictionary.Add(key, list);
        }
        list.Add(tweenObj);
        tween.onComplete += () =>
        {
            DisPoseTween(tweenObj);
            list.Remove(tweenObj);
            if (list.Count == 0) TweenDictionary.Remove(key);
        };
    }

    // RVA: 0x1E0CC74
    private static void DisPoseTween(TweenObj tweenObj)
    {
        tweenObj.tween.Kill(false);
        tweenObj.tween = null;
        if (tweenObj.fun != null) tweenObj.fun.Dispose();
        if (tweenObj.caller != null) tweenObj.caller.Dispose();
    }

    // RVA: 0x1E0CD04
    public static void RemoveTween(Transform transform)
    {
        if (!transform) return;
        int key = transform.GetInstanceID();
        if (!TweenDictionary.ContainsKey(key)) return;
        List<TweenObj> list = TweenDictionary[key];
        for (int i = 0; i < list.Count; i++) DisPoseTween(list[i]);
    }

    // RVA: 0x1E0CE80
    public static void RemoveAllTween()
    {
        foreach (int key in TweenDictionary.Keys)
        {
            List<TweenObj> list = TweenDictionary[key];
            for (int i = 0; i < list.Count; i++) DisPoseTween(list[i]);
        }
        TweenDictionary.Clear();
    }

    // RVA: 0x1E0D0AC
    static UITweenUtil()
    {
        TweenDictionary = new Dictionary<int, List<TweenObj>>();
    }
}
