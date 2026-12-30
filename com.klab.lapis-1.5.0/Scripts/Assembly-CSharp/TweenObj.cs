// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TweenObj（DOTween + Lua 回调包装）
//  来源：dump_model.json + IDA ARM64（smalltypes.json）
// =============================================================================

using DG.Tweening;
using LuaInterface;

public class TweenObj
{
    public Tween tween;          // 0x10
    public LuaFunction fun;      // 0x18
    public LuaTable caller;      // 0x20

    // RVA: 0x1456C90
    public TweenObj(Tween tween, LuaFunction fun = null, LuaTable caller = null)
    {
        this.tween = tween;
        this.fun = fun;
        this.caller = caller;
    }
}
