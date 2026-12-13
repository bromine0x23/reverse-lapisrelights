using UnityEngine;

namespace Oz.Framework
{
    // [推断] 仅为 SeanLib.GameObjectUtilities 提供 Launcher.Instance 引用。
    public class Launcher : MonoBehaviour
    {
        public static Launcher Instance { get; internal set; }
    }
}
