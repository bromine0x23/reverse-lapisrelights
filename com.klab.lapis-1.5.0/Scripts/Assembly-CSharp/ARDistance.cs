// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ARDistance
//  来源：dump_model.json + IDA ARM64
//        0x162BDFC / 0x162BE8C / 0x162C040 / 0x162C24C
// =============================================================================

using UnityEngine;

public class ARDistance : MonoBehaviour
{
    public GameObject Actor;            // 0x18
    private CapsuleCollider _collider;  // 0x20
    private Transform _model;           // 0x28
    private float _lastScale;           // 0x30
    private float _oriScale;            // 0x34
    private float _oriRadius;           // 0x38
    private float _oriHeight;           // 0x3C

    // RVA: 0x162BDFC
    private void Start()
    {
        _collider = Actor.transform.GetComponent<CapsuleCollider>();
        _oriRadius = _collider.radius;
        _oriHeight = _collider.height;
    }

    // RVA: 0x162BE8C
    private void Update()
    {
        if (_model == null)
        {
            if (Actor.transform.childCount < 3)
            {
                return;
            }

            Transform child = Actor.transform.GetChild(2);
            if (child != null)
            {
                _model = child;
                float scale = _model.localScale.x;
                _lastScale = scale;
                _oriScale = scale;
            }

            return;
        }

        float currentScale = _model.localScale.x;
        if (_lastScale != currentScale)
        {
            _collider.height = _oriHeight * currentScale / _oriScale;
            _collider.radius = _oriRadius * currentScale / _oriScale;
            _lastScale = _model.localScale.x;
        }
    }

    // RVA: 0x162C040
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.name != "ActorPostion")
        {
            return;
        }

        LuaInterface.LuaTable table = Oz.Framework.Launcher.Instance.LuaMgr.luaState
            .GetTable("UIMgr", true);
        table.GetLuaFunction("ShowMessage").Call("AR_Distance_TooClose");
        table.GetLuaFunction("FireEvent").Call("ARDisappearReset");

        for (int i = 0; i < collider.transform.childCount; i++)
        {
            collider.transform.GetChild(i).gameObject.SetActive(false);
        }
    }

    // RVA: 0x162C24C
    private void OnTriggerExit(Collider collider)
    {
        if (collider.name != "ActorPostion")
        {
            return;
        }

        print("结束接触");

        for (int i = 0; i < collider.transform.childCount; i++)
        {
            collider.transform.GetChild(i).gameObject.SetActive(true);
        }
    }

    // RVA: 0x162C33C
    public ARDistance() : base() { }
}
