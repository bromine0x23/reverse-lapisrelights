using System;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class PopupOrder : IInstanceProvider<PopupBase>
    {
        private Action<PopupBase> onInit;            // 0x10
        private Action<PopupBase> onBeginOpen;       // 0x18
        private Action<PopupBase> onCompleteOpen;    // 0x20
        private Action<PopupBase> onBeginClose;      // 0x28
        private Action<PopupBase> onCompleteClose;   // 0x30
        private Action<PopupBase> onEscape;          // 0x38

        // RVA: 0x1C18BAC / 0x1C18BB4
        public Action<PopupBase> OnInit { get => onInit; set => onInit = value; }
        // RVA: 0x1C18BBC / 0x1C18BC4
        public Action<PopupBase> OnBeginOpen { get => onBeginOpen; set => onBeginOpen = value; }
        // RVA: 0x1C18BCC / 0x1C18BD4
        public Action<PopupBase> OnCompleteOpen { get => onCompleteOpen; set => onCompleteOpen = value; }
        // RVA: 0x1C18BDC / 0x1C18BE4
        public Action<PopupBase> OnBeginClose { get => onBeginClose; set => onBeginClose = value; }
        // RVA: 0x1C18BEC / 0x1C18BF4
        public Action<PopupBase> OnCompleteClose { get => onCompleteClose; set => onCompleteClose = value; }
        // RVA: 0x1C18BFC / 0x1C18C04
        public Action<PopupBase> OnEscape { get => onEscape; set => onEscape = value; }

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
