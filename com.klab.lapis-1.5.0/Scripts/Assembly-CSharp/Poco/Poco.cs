// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Poco 层级树导出
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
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

        // RVA: 0x153630C
        public virtual AbstractNode getParent() => null;

        // RVA: 0x1536314
        public virtual List<AbstractNode> getChildren() => null;

        // RVA: 0x153631C
        public virtual object getAttr(string attrName)
        {
            var attrs = new Dictionary<string, object>
            {
                { "name", "<Root>" }, { "type", "Root" }, { "visible", true },
                { "pos", new List<float> { 0f, 0f } },
                { "size", new List<float> { 0f, 0f } },
                { "scale", new List<float> { 1f, 1f } },
                { "anchorPoint", new List<float> { .5f, .5f } },
                { "zOrders", new Dictionary<string, object> { { "local", 0 }, { "global", 0 } } }
            };
            return attrs.ContainsKey(attrName) ? attrs[attrName] : null;
        }

        // RVA: 0x1536680
        public virtual void setAttr(string attrName, object val) { }

        // RVA: 0x1536684
        public virtual Dictionary<string, object> enumerateAttrs()
        {
            var attrs = new Dictionary<string, object>();
            foreach (string key in requiredAttrs) attrs.Add(key, getAttr(key));
            return attrs;
        }

        // RVA: 0x15367DC
        public AbstractNode()
        {
            requiredAttrs = new List<string>
                { "name", "type", "visible", "pos", "size", "scale", "anchorPoint", "zOrders" };
        }
    }

    public class RootNode : AbstractNode
    {
        private List<AbstractNode> children; // 0x18

        // RVA: 0x1536924
        public RootNode()
        {
            children = new List<AbstractNode>();
            foreach (GameObject go in UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))
                if (go.transform.parent == null) children.Add(new UnityNode(go));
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
            => dumpHierarchyImpl(getRoot(), true);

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

            var payload = node.enumerateAttrs();
            var result = new Dictionary<string, object>
            {
                { "name", (string)node.getAttr("name") }, { "payload", payload }
            };
            var children = new List<object>();
            foreach (AbstractNode child in node.getChildren())
                if (!onlyVisibleNode || (bool)child.getAttr("visible"))
                    children.Add(dumpHierarchyImpl(child, onlyVisibleNode));
            if (children.Count > 0) result.Add("children", children);
            return result;
        }

        // RVA: 0x15362FC
        public virtual List<float> getPortSize() => null;

        // RVA: 0x1536304
        public AbstractDumper() { }
    }

    public class UnityDumper : AbstractDumper
    {
        // RVA: 0x1536DBC
        public override AbstractNode getRoot() => new RootNode();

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
            camera = Camera.main;
            foreach (Camera candidate in Camera.allCameras)
                if (candidate != Camera.main && (candidate.cullingMask & (1 << obj.layer)) != 0)
                    camera = candidate;
            renderer = obj.GetComponent<Renderer>();
            rectTransform = obj.GetComponent<RectTransform>();
            rect = GameObjectRect(renderer, rectTransform);
            objectPos = renderer ? WorldToGUIPoint(camera, renderer.bounds.center) : Vector2.zero;
            components = GameObjectAllComponents();
        }

        // RVA: 0x15371F0
        public override AbstractNode getParent()
        {
            return new UnityNode(gameObject.transform.parent.gameObject);
        }

        // RVA: 0x1537284
        public override List<AbstractNode> getChildren()
        {
            List<AbstractNode> children = new List<AbstractNode>();
            foreach (Transform child in gameObject.transform)
                children.Add(new UnityNode(child.gameObject));
            return children;
        }

        // RVA: 0x1537554
        public override object getAttr(string attrName)
        {
            switch (attrName)
            {
                case "name": return gameObject.name;
                case "type": return GuessObjectTypeFromComponentNames(components);
                case "visible": return GameObjectVisible(renderer, components);
                case "pos": return GameObjectPosInScreen(objectPos, renderer, rectTransform, rect);
                case "size": return GameObjectSizeInScreen(rect, rectTransform);
                case "scale": return new List<float> { 1f, 1f };
                case "anchorPoint": return GameObjectAnchorInScreen(renderer, rect, objectPos);
                case "zOrders": return GameObjectzOrders();
                case "clickable": return GameObjectClickable(components);
                case "components": return components;
                case "text": return GameObjectText();
                case "texture": return GetImageSourceTexture();
                case "tag": return GameObjectTag();
                case "_ilayer": return gameObject.layer;
                case "layer": return GameObjectLayerName();
                case "_instanceId": return gameObject.GetInstanceID();
                default: return null;
            }
        }

        // RVA: 0x1539050
        public override Dictionary<string, object> enumerateAttrs()
        {
            var attrs = new Dictionary<string, object>();
            foreach (var pair in GetPayload())
                if (pair.Value != null) attrs.Add(pair.Key, pair.Value);
            return attrs;
        }

        // RVA: 0x15391A4
        private Dictionary<string, object> GetPayload()
        {
            return new Dictionary<string, object>
            {
                ["name"] = gameObject.name,
                ["type"] = GuessObjectTypeFromComponentNames(components),
                ["visible"] = GameObjectVisible(renderer, components),
                ["pos"] = GameObjectPosInScreen(objectPos, renderer, rectTransform, rect),
                ["size"] = GameObjectSizeInScreen(rect, rectTransform),
                ["scale"] = new List<float> { 1f, 1f },
                ["anchorPoint"] = GameObjectAnchorInScreen(renderer, rect, objectPos),
                ["zOrders"] = GameObjectzOrders(),
                ["clickable"] = GameObjectClickable(components),
                ["text"] = GameObjectText(),
                ["components"] = components,
                ["texture"] = GetImageSourceTexture(),
                ["tag"] = GameObjectTag(),
                ["_ilayer"] = gameObject.layer,
                ["layer"] = GameObjectLayerName(),
                ["_instanceId"] = gameObject.GetInstanceID(),
            };
        }

        // RVA: 0x1537B74
        private string GuessObjectTypeFromComponentNames(List<string> componentNames)
        {
            var names = new List<string>(componentNames);
            names.Reverse();
            foreach (string name in names)
                if (TypeNames.ContainsKey(name)) return TypeNames[name];
            return DefaultTypeName;
        }

        // RVA: 0x1537D8C
        private bool GameObjectVisible(Renderer r, List<string> comps)
        {
            if (!gameObject.activeInHierarchy) return false;
            bool light = comps.Contains("Light");
            bool particles = comps.Contains("ParticleSystem") && comps.Contains("ParticleSystemRenderer");
            if (light || particles) return false;
            return !r || r.isVisible;
        }

        // RVA: 0x1539034
        private int GameObjectLayer() => gameObject.layer;

        // RVA: 0x153900C
        private string GameObjectLayerName()
            => LayerMask.LayerToName(gameObject.layer);

        // RVA: 0x1538AC4
        private bool GameObjectClickable(List<string> comps)
        {
            Button button = gameObject.GetComponent<Button>();
            return button && button.isActiveAndEnabled;
        }

        // RVA: 0x1538B74
        private string GameObjectText()
        {
            Text text = gameObject.GetComponent<Text>();
            return text ? text.text : null;
        }

        // RVA: 0x1538F10
        private string GameObjectTag()
        {
            try { return gameObject.CompareTag("Untagged") ? null : gameObject.tag; }
            catch (UnityException) { return null; }
        }

        // RVA: 0x153709C
        private List<string> GameObjectAllComponents()
        {
            List<string> names = new List<string>();
            foreach (Component component in gameObject.GetComponents<Component>())
            {
                if (component != null) names.Add(component.GetType().Name);
            }
            return names;
        }

        // RVA: 0x153896C
        private Dictionary<string, float> GameObjectzOrders()
        {
            float depth = camera != null ? camera.WorldToViewportPoint(gameObject.transform.position).z : 0f;
            return new Dictionary<string, float> { { "global", 0f }, { "local", -Math.Abs(depth) } };
        }

        // RVA: 0x1536E1C
        private Rect GameObjectRect(Renderer r, RectTransform rt)
        {
            if (r != null) return RendererToScreenSpace(camera, r);
            if (rt != null) return RectTransformToScreenSpace(rt);
            return new Rect(0f, 0f, 0f, 0f);
        }

        // RVA: 0x1537EC0
        private float[] GameObjectPosInScreen(Vector3 objectPos, Renderer r, RectTransform rt, Rect rect)
        {
            if (r) return new[] { objectPos.x / Screen.width, objectPos.y / Screen.height };
            if (!rt) return new float[2];
            Canvas canvas = GetRootCanvas(gameObject);
            Vector2 point = rect.center;
            if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                point = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, rt.transform.position);
                point.Set(point.x - rt.rect.width * canvas.scaleFactor * (rt.pivot.x - .5f),
                    rt.rect.height * canvas.scaleFactor * (rt.pivot.y - .5f) - point.y + Screen.height);
            }
            else if (canvas != null && canvas.renderMode == RenderMode.WorldSpace)
            {
                point = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, rt.transform.position);
                point.y = Screen.height - point.y;
            }
            return new[] { point.x / Screen.width, point.y / Screen.height };
        }

        // RVA: 0x1539BC4
        private Canvas GetRootCanvas(GameObject go)
        {
            Canvas canvas = go.GetComponentInParent<Canvas>();
            return canvas && !canvas.isRootCanvas ? canvas.rootCanvas : canvas;
        }

        // RVA: 0x15382F4
        private float[] GameObjectSizeInScreen(Rect rect, RectTransform rt)
        {
            Canvas canvas = rt ? GetRootCanvas(gameObject) : null;
            if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                Rect adjusted = RectTransformUtility.PixelAdjustRect(rt, canvas);
                return new[] { adjusted.width * canvas.scaleFactor / Screen.width,
                    adjusted.height * canvas.scaleFactor / Screen.height };
            }
            if (canvas != null && canvas.renderMode == RenderMode.WorldSpace)
            {
                Rect local = rt.rect;
                var root = canvas.GetComponent<RectTransform>();
                return new[] { local.width / root.rect.width, local.height / root.rect.height };
            }
            return new[] { rect.width / Screen.width, rect.height / Screen.height };
        }

        // RVA: 0x1538628
        private float[] GameObjectAnchorInScreen(Renderer r, Rect rect, Vector3 objectPos)
        {
            if (rectTransform)
            {
                Vector2 pivot = rectTransform.pivot;
                return new[] { pivot.x, 1f - pivot.y };
            }
            if (r)
            {
                float x = (objectPos.x - rect.xMin) / rect.width;
                float y = (objectPos.y - rect.yMin) / rect.height;
                if (!float.IsNaN(x) && !float.IsNaN(y) && !float.IsInfinity(x) && !float.IsInfinity(y))
                    return new[] { x, y };
            }
            return new[] { .5f, .5f };
        }

        // RVA: 0x1538C2C
        private string GetImageSourceTexture()
        {
            Image image = gameObject.GetComponent<Image>();
            if (image != null && image.sprite != null) return image.sprite.name;
            RawImage raw = gameObject.GetComponent<RawImage>();
            if (raw != null && raw.texture != null) return raw.texture.name;
            var spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sprite != null) return spriteRenderer.sprite.name;
            gameObject.GetComponent<Renderer>();
            return renderer != null && renderer.material != null ? renderer.material.color.ToString() : null;
        }

        // RVA: 0x1536F5C
        protected static Vector2 WorldToGUIPoint(Camera cam, Vector3 world)
        {
            if (cam == null) return Vector2.zero;
            Vector2 screen = cam.WorldToScreenPoint(world);
            screen.y = Screen.height - screen.y;
            return screen;
        }

        // RVA: 0x15395D4
        protected static Rect RendererToScreenSpace(Camera cam, Renderer r)
        {
            Vector3 center = r.bounds.center;
            Vector3 extents = r.bounds.extents;
            var corners = new Vector2[8];
            for (int i = 0; i < corners.Length; i++)
                corners[i] = WorldToGUIPoint(cam, new Vector3(
                    center.x + ((i & 1) == 0 ? -extents.x : extents.x),
                    center.y + ((i & 4) == 0 ? -extents.y : extents.y),
                    center.z + ((i & 2) == 0 ? -extents.z : extents.z)));
            Vector2 min = corners[0], max = corners[0];
            foreach (Vector2 point in corners)
            {
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }
            return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
        }

        // RVA: 0x1539A08
        protected static Rect RectTransformToScreenSpace(RectTransform rt)
        {
            Vector2 size = Vector2.Scale(rt.rect.size, rt.lossyScale);
            var result = new Rect(rt.position.x, Screen.height - rt.position.y, size.x, size.y);
            result.x -= size.x * rt.pivot.x;
            result.y -= size.y * (1f - rt.pivot.y);
            return result;
        }

        // RVA: 0x1539CBC
        public static bool SetText(GameObject go, string textVal)
        {
            if (go == null) return false;
            InputField input = go.GetComponent<InputField>();
            if (input != null) { input.text = textVal; return true; }
            return false;
        }

        // RVA: 0x1539DAC
        static UnityNode()
        {
            TypeNames = new Dictionary<string, string>
            {
                ["Text"] = "Text",
                ["Gradient Text"] = "Gradient.Text",
                ["Image"] = "Image",
                ["RawImage"] = "Raw.Image",
                ["Mask"] = "Mask",
                ["2DRectMask"] = "2D-Rect.Mask",
                ["Button"] = "Button",
                ["InputField"] = "InputField",
                ["Toggle"] = "Toggle",
                ["Toggle Group"] = "ToggleGroup",
                ["Slider"] = "Slider",
                ["ScrollBar"] = "ScrollBar",
                ["DropDown"] = "DropDown",
                ["ScrollRect"] = "ScrollRect",
                ["Selectable"] = "Selectable",
                ["Camera"] = "Camera",
                ["RectTransform"] = "Node",
            };
            DefaultTypeName = "GameObject";
        }
    }
}
