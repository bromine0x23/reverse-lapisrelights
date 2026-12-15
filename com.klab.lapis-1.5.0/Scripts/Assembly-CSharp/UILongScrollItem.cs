// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UILongScrollItem
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Jigbox.Components;
using Jigbox.UIControl;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;
using UnityEngine.UI;

public class UILongScrollItem : MonoBehaviour
{
    private static readonly int MAX_LENGTH;
    private static readonly string IMAGE_ROOT;

    [SerializeField]
    private GameObject _textPrefab;

    [SerializeField]
    private GameObject _imagePrefab;

    [SerializeField]
    private GameObject _paragraphPrefab;

    private List<GameObject> _listGo;

    // RVA: 0x1725150
    public void Init()
    {
        foreach (GameObject go in _listGo)
        {
            UnityEngine.Object.Destroy(go);
        }
        _listGo.Clear();
    }

    // RVA: 0x1725280
    public void AddText(string text)
    {
        string s = text.Replace("\\\"", "\"");
        int pos = 0;
        int chunkLen = 0;
        while (true)
        {
            Transform parent = base.transform;
            GameObject go = UnityEngine.Object.Instantiate<GameObject>(_textPrefab, parent);
            _listGo.Add(go);
            TextView textViewComp = go.GetComponent<TextView>();
            Text textComp = go.GetComponent<Text>();
            if (s.Length < MAX_LENGTH + chunkLen)
            {
                UpdateText(s.Substring(pos), textViewComp, textComp);
                return;
            }
            int length = (MAX_LENGTH + pos >= s.Length) ? (s.Length - pos) : MAX_LENGTH;
            string segment = s.Substring(pos, length);
            int nl = segment.LastIndexOf("\n");
            chunkLen = (nl < 0) ? segment.Length : nl;
            string piece = segment.Substring(0, chunkLen);
            UpdateText(piece, textViewComp, textComp);
            int next = pos + chunkLen;
            pos = next + 1;
            if (pos >= s.Length)
            {
                return;
            }
        }
    }

    // RVA: 0x1725510
    private void UpdateText(string text, TextView textViewComp, Text textComp)
    {
        if (textViewComp)
        {
            textViewComp.Text = text;
            UpdateTextViewHeight(textViewComp);
            return;
        }
        if (textComp)
        {
            textComp.text = text;
            return;
        }
        throw new NotImplementedException();
    }

    // RVA: 0x1725640
    private void UpdateTextViewHeight(TextView textView)
    {
        RectTransform textRectTransform = textView.rectTransform;
        Rect rect = textRectTransform.rect;
        Vector2 size = rect.size;
        RectTransform selfRectTransform = (RectTransform)base.transform;
        float width = selfRectTransform.rect.width;
        RectTransformUtils.SetSize(textView.rectTransform, new Vector2(width, size.y), true);
        float preferredHeight = textView.GetPreferredHeight();
        RectTransformUtils.SetSize(textView.rectTransform, new Vector2(width, preferredHeight), true);
    }

    // RVA: 0x1725778
    private void UpdateTextViewWidth(TextView textView)
    {
        RectTransform textRectTransform = textView.rectTransform;
        Rect rect = textRectTransform.rect;
        Vector2 size = rect.size;
        RectTransform selfRectTransform = (RectTransform)base.transform;
        float width = selfRectTransform.rect.width;
        RectTransformUtils.SetSize(textView.rectTransform, new Vector2(width, size.y), true);
        float preferredWidth = textView.GetPreferredWidth();
        RectTransformUtils.SetSize(textView.rectTransform, new Vector2(preferredWidth, size.y), true);
    }

    // RVA: 0x17258B0
    public void AddImage(string imageName)
    {
        Transform parent = base.transform;
        GameObject go = UnityEngine.Object.Instantiate<GameObject>(_imagePrefab, parent);
        Image image = go.GetComponent<Image>();
        AssetRef assetRef = ResourceManager.LoadSync(imageName, typeof(Sprite));
        object asset = assetRef.Asset;
        if (asset != null && !(asset is Sprite))
        {
            string path = Path.Combine(IMAGE_ROOT, imageName);
            assetRef = ResourceManager.LoadSync(path, typeof(Sprite));
            asset = assetRef.Asset;
        }
        image.sprite = (Sprite)asset;
        _listGo.Add(go);
    }

    // RVA: 0x1725B84
    public void AddDescription(string description)
    {
        char[] separator = new char[1];
        separator[0] = '\n';
        string[] lines = description.Split(separator);
        for (int i = 0; i < lines.Length; i++)
        {
            StringReader reader = new StringReader("<Root>" + lines[i] + " </Root>");
            IEnumerable<XElement> nodes = StreamRootChildDoc(reader);
            // RVA: 0x1726878
            Func<XElement, GameObject> selector = delegate(XElement el)
            {
                CreateGameObject(el);
                return null;
            };
            IEnumerable<GameObject> source = Enumerable.Select(nodes, selector);
            Enumerable.Count(source);
        }
    }

    // RVA: 0x1725DA4
    private GameObject CreateGameObject(XElement el)
    {
        GameObject paragraph = UnityEngine.Object.Instantiate<GameObject>(_paragraphPrefab, base.transform);
        _listGo.Add(paragraph);
        HorizontalLayoutGroup layout = paragraph.GetComponent<HorizontalLayoutGroup>();
        string nodeName = el.Name.ToString();
        if (nodeName == "head")
        {
            float maxHeight = 0f;
            AssetRef quoteAsset = null;
            if (el.Attribute("quoteImg") != null)
            {
                GameObject quoteGo = UnityEngine.Object.Instantiate<GameObject>(_imagePrefab, layout.transform);
                _listGo.Add(quoteGo);
                string quoteImageName = (string)el.Attribute("quoteImg");
                quoteAsset = ResourceManager.LoadSync(quoteImageName, typeof(Sprite));
                if (quoteGo == null)
                {
                    throw new NullReferenceException();
                }
                Image quoteImage = quoteGo.GetComponent<Image>();
                quoteImage.sprite = (Sprite)quoteAsset.Asset;
                quoteImage.SetNativeSize();
                float quoteHeight = quoteImage.rectTransform.rect.height;
                if (quoteHeight > 0f)
                {
                    maxHeight = quoteImage.rectTransform.rect.height;
                }
            }
            else
            {
                maxHeight = 0f;
            }

            GameObject textGo = UnityEngine.Object.Instantiate<GameObject>(_textPrefab, layout.transform);
            _listGo.Add(textGo);
            TextView textView = textGo.GetComponent<TextView>();
            int fontSize = 34;
            if (el.Attribute("size") != null)
            {
                fontSize = (int)el.Attribute("size");
            }
            textView.FontSize = fontSize;
            if (el.Attribute("color") != null)
            {
                if (ColorUtility.TryParseHtmlString((string)el.Attribute("color"), out Color color))
                {
                    textView.color = color;
                }
            }
            textView.Text = (string)el;
            UpdateTextViewHeight(textView);
            UpdateTextViewWidth(textView);
            if (maxHeight < textView.rectTransform.rect.height)
            {
                maxHeight = textView.rectTransform.rect.height;
            }
            if (el.Attribute("quoteImg") != null)
            {
                GameObject quoteGo2 = UnityEngine.Object.Instantiate<GameObject>(_imagePrefab, layout.transform);
                _listGo.Add(quoteGo2);
                Image quoteImage2 = quoteGo2.GetComponent<Image>();
                Transform quoteTransform = quoteImage2.transform;
                quoteTransform.localScale = quoteTransform.localScale + new Vector3(-2f, 0f, 0f);
                quoteImage2.sprite = (Sprite)quoteAsset.Asset;
                quoteImage2.SetNativeSize();
                if (maxHeight < quoteImage2.rectTransform.rect.height)
                {
                    maxHeight = quoteImage2.rectTransform.rect.height;
                }
            }
            RectTransform paragraphRect = (RectTransform)paragraph.transform;
            Rect paragraphRectValue = paragraphRect.rect;
            Vector2 paragraphSize = paragraphRectValue.size;
            RectTransformUtils.SetSize((RectTransform)paragraph.transform, new Vector2(paragraphSize.x, maxHeight), true);
        }
        else if (nodeName == "p")
        {
            XNode node = el.FirstNode;
            if (node != null)
            {
                while (node != null)
                {
                    if (node.NodeType == XmlNodeType.Element)
                    {
                        XElement element = (XElement)node;
                        if (element.Name.ToString() == "img")
                        {
                            AddImage((string)element.Attribute("src"));
                        }
                    }
                    else if (node.NodeType == XmlNodeType.Text)
                    {
                        string text = node.ToString();
                        string[] lines = text.Split(new char[1] { '\n' });
                        foreach (string line in lines)
                        {
                            AddText(line);
                        }
                    }
                    else
                    {
                        Debug.Log(node.NodeType);
                    }
                    node = node.NextNode;
                }
            }
        }
        return null;
    }

    // RVA: 0x1725D24（<StreamRootChildDoc>d__14: .ctor 0x1726764, Dispose 0x1726890, MoveNext 0x172697C, <>m__Finally1 0x17268BC, get_Current 0x1726CB8, Reset 0x1726CC0, IEnumerator.get_Current 0x1726D20, GetEnumerator 0x1726D28, IEnumerator.GetEnumerator 0x1726DD4）
    private IEnumerable<XElement> StreamRootChildDoc(StringReader stringReader)
    {
        using (XmlReader reader = XmlReader.Create(stringReader))
        {
            reader.MoveToContent();
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element)
                {
                    if (reader.Name == "head")
                    {
                        XNode node = XNode.ReadFrom(reader);
                        if (node is XElement element)
                        {
                            yield return element;
                        }
                    }
                    else if (reader.Name == "p")
                    {
                        XNode node2 = XNode.ReadFrom(reader);
                        if (node2 is XElement element2)
                        {
                            yield return element2;
                        }
                    }
                }
                else if (reader.NodeType == XmlNodeType.Text || reader.NodeType == XmlNodeType.Whitespace)
                {
                    XElement element3 = new XElement("p", reader.Value);
                    if (element3 != null)
                    {
                        yield return element3;
                    }
                }
            }
        }
    }

    // RVA: 0x172679C
    public UILongScrollItem()
    {
        _listGo = new List<GameObject>();
    }

    // RVA: 0x172680C
    static UILongScrollItem()
    {
        MAX_LENGTH = 14000;
        IMAGE_ROOT = "UI/Copyright";
    }
}
