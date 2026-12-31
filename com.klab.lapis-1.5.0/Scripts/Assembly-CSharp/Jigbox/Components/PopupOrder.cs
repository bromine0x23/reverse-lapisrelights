using System;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class PopupOrder : IInstanceProvider<PopupBase>
    {

        // RVA: 0x1C18BAC / 0x1C18BB4
        public Action<PopupBase> OnInit { get; set; }
        // RVA: 0x1C18BBC / 0x1C18BC4
        public Action<PopupBase> OnBeginOpen { get; set; }
        // RVA: 0x1C18BCC / 0x1C18BD4
        public Action<PopupBase> OnCompleteOpen { get; set; }
        // RVA: 0x1C18BDC / 0x1C18BE4
        public Action<PopupBase> OnBeginClose { get; set; }
        // RVA: 0x1C18BEC / 0x1C18BF4
        public Action<PopupBase> OnCompleteClose { get; set; }
        // RVA: 0x1C18BFC / 0x1C18C04
        public Action<PopupBase> OnEscape { get; set; }

        // RVA: 0x1C18C0C
        protected virtual PopupBase LoadFromPath(string path)
        {
            var original = Resources.Load(path);
            var instance = UnityEngine.Object.Instantiate(original) as GameObject;
            return instance != null ? instance.GetComponent<PopupBase>() : null;
        }

        // RVA: 0x1C18CB8
        protected PopupOrder() { }

        public abstract PopupBase Generate();
    }
}
