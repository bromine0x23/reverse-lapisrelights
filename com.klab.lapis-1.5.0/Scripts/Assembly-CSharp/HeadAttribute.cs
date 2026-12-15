// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  HeadAttribute
//  头顶 UI 跟随组件：将角色世界坐标转换为 RootCanvas 坐标并叠加偏移。
// =============================================================================

using Oz.Framework.UIModule;
using Oz.Utility;
using UnityEngine;

public class HeadAttribute : MonoBehaviour
{
    private Camera sceneCamera;
    private Canvas canvas;
    private Transform actorTransform;
    private Vector2 offsetPos;

    // RVA: 0x1805FC8
    private void Start()
    {
    }

    // RVA: 0x1805FCC
    public void Init(Camera camera, Transform actorTransform)
    {
        sceneCamera = camera;
        canvas = UIManager.RootCanvas;
        this.actorTransform = actorTransform;
        offsetPos = new Vector2();
    }

    // RVA: 0x1806000
    public void SetOffset(float x, float y)
    {
        offsetPos.x = x;
        offsetPos.y = y;
    }

    // RVA: 0x1806008
    private void LateUpdate()
    {
        FollowActor();
    }

    // RVA: 0x180600C
    private void FollowActor()
    {
        if (canvas == null || actorTransform == null)
        {
            return;
        }

        Vector2 uiPos = GameObjectUtil.GetUIPosForCameraMode(
            sceneCamera,
            canvas,
            actorTransform.position);
        GameObjectUtil.SetRectTransformAnchoredPosition(
            gameObject,
            uiPos.x + offsetPos.x,
            uiPos.y + offsetPos.y);
    }

    // RVA: 0x1806168
    public HeadAttribute()
    {
    }
}
