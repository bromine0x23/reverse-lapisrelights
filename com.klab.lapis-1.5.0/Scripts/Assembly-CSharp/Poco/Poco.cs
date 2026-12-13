// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Poco 层级树导出
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Poco
{
    public interface IDumper
    {
        AbstractNode getRoot();
        Dictionary<string, object> dumpHierarchy();
        Dictionary<string, object> dumpHierarchy(bool onlyVisibleNode);
        List<float> getPortSize();
    }

    public class AbstractNode
    {
        private List<string> requiredAttrs; // 0x10

        private Dictionary<string, object> attrs = new Dictionary<string, object>();
        private AbstractNode parent;
        private List<AbstractNode> children = new List<AbstractNode>();

        // RVA: 0x153630C
        public virtual AbstractNode getParent() => parent;

        // RVA: 0x1536314
        public virtual List<AbstractNode> getChildren() => children;

        // RVA: 0x153631C
        public virtual object getAttr(string attrName)
        {
            if (string.IsNullOrEmpty(attrName)) return null;
            if (attrs.TryGetValue(attrName, out object value)) return value;
            Dictionary<string, object> all = enumerateAttrs();
            return all != null && all.TryGetValue(attrName, out value) ? value : null;
        }

        // RVA: 0x1536680
        public virtual void setAttr(string attrName, object val)
        {
            if (string.IsNullOrEmpty(attrName)) return;
            attrs[attrName] = val;
        }

        // RVA: 0x1536684
        public virtual Dictionary<string, object> enumerateAttrs()
        {
            return new Dictionary<string, object>(attrs);
        }

        // RVA: 0x15367DC
        public AbstractNode() { }
    }

    public class RootNode : AbstractNode
    {
        private List<AbstractNode> children; // 0x18

        // RVA: 0x1536924
        public RootNode()
        {
            children = new List<AbstractNode>();
        }

        // RVA: 0x1536DB4
        public override List<AbstractNode> getChildren() => children;
    }

    public class AbstractDumper : IDumper
    {
        // RVA: 0x1535FA4
        public virtual AbstractNode getRoot() => null;

        // RVA: 0x1535FAC
        public Dictionary<string, object> dumpHierarchy()
            => dumpHierarchy(false);

        // RVA: 0x15362C0
        public Dictionary<string, object> dumpHierarchy(bool onlyVisibleNode)
        {
            AbstractNode root = getRoot();
            return dumpHierarchyImpl(root, onlyVisibleNode);
        }

        // RVA: 0x1535FE0
        private Dictionary<string, object> dumpHierarchyImpl(AbstractNode node, bool onlyVisibleNode)
        {
            if (node == null) return null;

            Dictionary<string, object> payload = node.enumerateAttrs();
            if (payload == null) payload = new Dictionary<string, object>();

            if (onlyVisibleNode && payload.TryGetValue("visible", out object visible)
                && visible is bool b && !b)
                return null;

            List<AbstractNode> children = node.getChildren();
            if (children != null && children.Count > 0)
            {
                List<object> childrenPayload = new List<object>();
                foreach (AbstractNode child in children)
                {
                    Dictionary<string, object> childPayload = dumpHierarchyImpl(child, onlyVisibleNode);
                    if (childPayload != null) childrenPayload.Add(childPayload);
                }
                payload["children"] = childrenPayload;
            }
            return payload;
        }

        // RVA: 0x15362FC
        public virtual List<float> getPortSize()
            => new List<float> { Screen.width, Screen.height };

        // RVA: 0x1536304
        public AbstractDumper() { }
    }

    public class UnityDumper : AbstractDumper
    {
        // RVA: 0x1536DBC
        public override AbstractNode getRoot()
        {
            RootNode root = new RootNode();
            foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>())
            {
                if (go.transform.parent == null) root.getChildren().Add(new UnityNode(go));
            }
            return root;
        }

        // RVA: 0x1536E14
        public UnityDumper() { }
    }

    public class UnityNode : AbstractNode
    {
        public static Dictionary<string, string> TypeNames; // 0x0
        public static string DefaultTypeName;               // 0x8

        private GameObject gameObject;    // 0x18
        private Renderer renderer;        // 0x20
        private RectTransform rectTransform; // 0x28
        private Rect rect;                // 0x30
        private Vector2 objectPos;        // 0x40
        private List<string> components;  // 0x48
        private Camera camera;            // 0x50

        // RVA: 0x1536B14
        public UnityNode(GameObject obj)
        {
            gameObject = obj;
            if (obj == null) return;
            renderer = obj.GetComponent<Renderer>();
            rectTransform = obj.GetComponent<RectTransform>();
            camera = Camera.main;
            components = GameObjectAllComponents();
            rect = GameObjectRect(renderer, rectTransform);
            objectPos = new Vector2(rect.x, rect.y);
        }

        // RVA: 0x15371F0
        public override AbstractNode getParent()
        {
            if (gameObject == null || gameObject.transform.parent == null) return null;
            return new UnityNode(gameObject.transform.parent.gameObject);
        }

        // RVA: 0x1537284
        public override List<AbstractNode> getChildren()
        {
            List<AbstractNode> children = new List<AbstractNode>();
            if (gameObject == null) return children;
            Transform transform = gameObject.transform;
            for (int i = 0; i < transform.childCount; i++)
                children.Add(new UnityNode(transform.GetChild(i).gameObject));
            return children;
        }

        // RVA: 0x1537554
        public override object getAttr(string attrName)
        {
            switch (attrName)
            {
                case "name": return gameObject != null ? gameObject.name : null;
                case "type": return GuessObjectTypeFromComponentNames(components);
                case "visible": return GameObjectVisible(renderer, components);
                case "pos": return GameObjectPosInScreen(gameObject.transform.position, renderer, rectTransform, rect);
                case "size": return GameObjectSizeInScreen(rect, rectTransform);
                case "scale": return gameObject != null ? new[] { gameObject.transform.localScale.x, gameObject.transform.localScale.y } : null;
                case "anchor": return GameObjectAnchorInScreen(renderer, rect, gameObject.transform.position);
                case "zOrders": return GameObjectzOrders();
                case "clickable": return GameObjectClickable(components);
                case "components": return components;
                case "text": return GameObjectText();
                case "tag": return GameObjectTag();
                case "layer": return GameObjectLayerName();
                default: return base.getAttr(attrName);
            }
        }

        // RVA: 0x1539050
        public override Dictionary<string, object> enumerateAttrs()
        {
            Dictionary<string, object> attrs = GetPayload();
            attrs["name"] = gameObject != null ? gameObject.name : null;
            attrs["type"] = GuessObjectTypeFromComponentNames(components);
            attrs["tag"] = GameObjectTag();
            attrs["layer"] = GameObjectLayerName();
            return attrs;
        }

        // RVA: 0x15391A4
        private Dictionary<string, object> GetPayload()
        {
            return new Dictionary<string, object>
            {
                ["visible"] = GameObjectVisible(renderer, components),
                ["pos"] = GameObjectPosInScreen(gameObject != null ? gameObject.transform.position : Vector3.zero, renderer, rectTransform, rect),
                ["size"] = GameObjectSizeInScreen(rect, rectTransform),
                ["scale"] = gameObject != null ? new[] { gameObject.transform.localScale.x, gameObject.transform.localScale.y } : null,
                ["anchor"] = GameObjectAnchorInScreen(renderer, rect, gameObject != null ? gameObject.transform.position : Vector3.zero),
                ["zOrders"] = GameObjectzOrders(),
                ["clickable"] = GameObjectClickable(components),
                ["components"] = components,
                ["text"] = GameObjectText(),
            };
        }

        // RVA: 0x1537B74
        private string GuessObjectTypeFromComponentNames(List<string> componentNames)
        {
            if (componentNames == null) return DefaultTypeName;
            if (TypeNames != null)
            {
                foreach (string name in componentNames)
                {
                    if (TypeNames.TryGetValue(name, out string type)) return type;
                }
            }
            return DefaultTypeName;
        }

        // RVA: 0x1537D8C
        private bool GameObjectVisible(Renderer r, List<string> comps)
        {
            if (gameObject == null || !gameObject.activeInHierarchy) return false;
            CanvasGroup group = gameObject.GetComponent<CanvasGroup>();
            if (group != null && (group.alpha <= 0f || !group.blocksRaycasts)) return false;
            if (r != null && !r.enabled) return false;
            return true;
        }

        // RVA: 0x1539034
        private int GameObjectLayer() => gameObject != null ? gameObject.layer : 0;

        // RVA: 0x153900C
        private string GameObjectLayerName()
            => gameObject != null ? LayerMask.LayerToName(gameObject.layer) : null;

        // RVA: 0x1538AC4
        private bool GameObjectClickable(List<string> comps)
        {
            if (comps == null) return false;
            return comps.Contains("Button") || comps.Contains("Toggle") || comps.Contains("Slider")
                   || comps.Contains("Scrollbar") || comps.Contains("Dropdown")
                   || comps.Contains("InputField");
        }

        // RVA: 0x1538B74
        private string GameObjectText()
        {
            if (gameObject == null) return null;
            Text text = gameObject.GetComponent<Text>();
            if (text != null) return text.text;
            InputField input = gameObject.GetComponent<InputField>();
            return input != null ? input.text : null;
        }

        // RVA: 0x1538F10
        private string GameObjectTag() => gameObject != null ? gameObject.tag : null;

        // RVA: 0x153709C
        private List<string> GameObjectAllComponents()
        {
            List<string> names = new List<string>();
            if (gameObject == null) return names;
            foreach (Component component in gameObject.GetComponents<Component>())
            {
                if (component != null) names.Add(component.GetType().Name);
            }
            return names;
        }

        // RVA: 0x153896C
        private Dictionary<string, float> GameObjectzOrders()
        {
            Dictionary<string, float> result = new Dictionary<string, float>();
            if (gameObject == null) return result;

            Canvas canvas = GetRootCanvas(gameObject);
            if (canvas != null)
            {
                result["canvas"] = canvas.sortingOrder;
                result["viewport"] = canvas.overrideSorting ? canvas.sortingLayerID : 0;
            }
            return result;
        }

        // RVA: 0x1536E1C
        private Rect GameObjectRect(Renderer r, RectTransform rt)
        {
            if (rt != null) return RectTransformToScreenSpace(rt);
            if (r != null) return RendererToScreenSpace(camera, r);
            return new Rect(0f, 0f, 0f, 0f);
        }

        // RVA: 0x1537EC0
        private float[] GameObjectPosInScreen(Vector3 objectPos, Renderer r, RectTransform rt, Rect rect)
        {
            if (rt != null)
            {
                Vector2 gui = WorldToGUIPoint(camera, rt.position);
                return new[] { gui.x, gui.y };
            }
            if (r != null)
            {
                Vector3 center = r.bounds.center;
                Vector2 gui = WorldToGUIPoint(camera, center);
                return new[] { gui.x, gui.y };
            }
            Vector2 point = WorldToGUIPoint(camera, objectPos);
            return new[] { point.x, point.y };
        }

        // RVA: 0x1539BC4
        private Canvas GetRootCanvas(GameObject go)
        {
            if (go == null) return null;
            Canvas canvas = go.GetComponentInParent<Canvas>();
            while (canvas != null && canvas.transform.parent != null)
            {
                Canvas parent = canvas.transform.parent.GetComponentInParent<Canvas>();
                if (parent == null) break;
                canvas = parent;
            }
            return canvas;
        }

        // RVA: 0x15382F4
        private float[] GameObjectSizeInScreen(Rect rect, RectTransform rt)
        {
            if (rt != null)
            {
                Rect screen = RectTransformToScreenSpace(rt);
                return new[] { screen.width, screen.height };
            }
            return new[] { rect.width, rect.height };
        }

        // RVA: 0x1538628
        private float[] GameObjectAnchorInScreen(Renderer r, Rect rect, Vector3 objectPos)
        {
            float x = rect.width > 0f ? (objectPos.x - rect.x) / rect.width : 0f;
            float y = rect.height > 0f ? (objectPos.y - rect.y) / rect.height : 0f;
            return new[] { x, y };
        }

        // RVA: 0x1538C2C
        private string GetImageSourceTexture()
        {
            if (gameObject == null) return null;
            Image image = gameObject.GetComponent<Image>();
            if (image != null && image.sprite != null) return image.sprite.name;
            RawImage raw = gameObject.GetComponent<RawImage>();
            return raw != null && raw.texture != null ? raw.texture.name : null;
        }

        // RVA: 0x1536F5C
        protected static Vector2 WorldToGUIPoint(Camera cam, Vector3 world)
        {
            if (cam == null) cam = Camera.main;
            Vector2 screen = cam != null ? (Vector2)cam.WorldToScreenPoint(world) : (Vector2)world;
            screen.y = Screen.height - screen.y;
            return screen;
        }

        // RVA: 0x15395D4
        protected static Rect RendererToScreenSpace(Camera cam, Renderer r)
        {
            if (r == null) return new Rect();
            Vector3 min = r.bounds.min;
            Vector3 max = r.bounds.max;
            Vector2 minGui = WorldToGUIPoint(cam, min);
            Vector2 maxGui = WorldToGUIPoint(cam, max);
            return Rect.MinMaxRect(Mathf.Min(minGui.x, maxGui.x), Mathf.Min(minGui.y, maxGui.y),
                Mathf.Max(minGui.x, maxGui.x), Mathf.Max(minGui.y, maxGui.y));
        }

        // RVA: 0x1539A08
        protected static Rect RectTransformToScreenSpace(RectTransform rt)
        {
            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector2 min = WorldToGUIPoint(null, corners[0]);
            Vector2 max = WorldToGUIPoint(null, corners[2]);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        // RVA: 0x1539CBC
        public static bool SetText(GameObject go, string textVal)
        {
            if (go == null) return false;
            Text text = go.GetComponent<Text>();
            if (text != null) { text.text = textVal; return true; }
            InputField input = go.GetComponent<InputField>();
            if (input != null) { input.text = textVal; return true; }
            return false;
        }

        // RVA: 0x1539DAC
        static UnityNode()
        {
            TypeNames = new Dictionary<string, string>
            {
                ["Button"] = "Button",
                ["Toggle"] = "Toggle",
                ["Slider"] = "Slider",
                ["Scrollbar"] = "ScrollBar",
                ["ScrollRect"] = "ScrollView",
                ["InputField"] = "InputField",
                ["Text"] = "Text",
                ["Image"] = "Image",
                ["RawImage"] = "Image",
            };
            DefaultTypeName = "GameObject";
        }
    }
}
