using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if TEXTMESHPRO_PRESENT
using TMPro;
#endif

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 示例共用：EventSystem、相机、中文 TMP、左侧按钮栏。
    /// </summary>
    public static class DemoUiUtil
    {
        public const string ChineseFontResource = "Fonts & Materials/SourceHanSansSC-Normal-2 SDF";

#if TEXTMESHPRO_PRESENT
        public static TMP_FontAsset LoadChineseFont()
        {
            return Resources.Load<TMP_FontAsset>(ChineseFontResource);
        }
#endif

        public static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        public static Transform EnsureCamera(Vector3 position, Vector3 euler)
        {
            if (UnityEngine.Camera.main != null)
            {
                var t = UnityEngine.Camera.main.transform;
                t.position = position;
                t.rotation = Quaternion.Euler(euler);
                return t;
            }

            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<UnityEngine.Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.09f, 0.12f);
            go.AddComponent<AudioListener>();
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(euler);
            return go.transform;
        }

        public static Canvas CreateCanvas(string name = "DemoCanvas")
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static RectTransform CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            go.GetComponent<Image>().color = color;
            return rt;
        }

#if TEXTMESHPRO_PRESENT
        public static TextMeshProUGUI CreateLabel(Transform parent, string text, float fontSize, TextAlignmentOptions align,
            TMP_FontAsset font, Color color)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = align;
            tmp.color = color;
            tmp.raycastTarget = false;
            return tmp;
        }

        public static Button AddSidebarButton(Transform parent, string label, ref float y, UnityEngine.Events.UnityAction action,
            TMP_FontAsset font, Color buttonColor, Color textColor)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(260f, 34f);
            rt.anchoredPosition = new Vector2(0f, y);
            y -= 40f;
            var img = go.GetComponent<Image>();
            img.color = buttonColor;
            var btn = go.GetComponent<Button>();
            if (action != null) btn.onClick.AddListener(action);
            var textGo = new GameObject("Text", typeof(RectTransform));
            var tr = textGo.GetComponent<RectTransform>();
            tr.SetParent(rt, false);
            tr.anchorMin = Vector2.zero;
            tr.anchorMax = Vector2.one;
            tr.offsetMin = Vector2.zero;
            tr.offsetMax = Vector2.zero;
            var tmp = textGo.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = label;
            tmp.fontSize = 15f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = textColor;
            tmp.raycastTarget = false;
            return btn;
        }
#else
        public static Text CreateLabel(Transform parent, string text, float fontSize, TextAnchor align, Color color)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var label = go.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.text = text;
            label.fontSize = Mathf.RoundToInt(fontSize);
            label.alignment = align;
            label.color = color;
            label.raycastTarget = false;
            return label;
        }

        public static Button AddSidebarButton(Transform parent, string label, ref float y, UnityEngine.Events.UnityAction action,
            Color buttonColor, Color textColor)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(260f, 34f);
            rt.anchoredPosition = new Vector2(0f, y);
            y -= 40f;
            go.GetComponent<Image>().color = buttonColor;
            var btn = go.GetComponent<Button>();
            if (action != null) btn.onClick.AddListener(action);
            CreateLabel(rt, label, 15f, TextAnchor.MiddleCenter, textColor);
            return btn;
        }
#endif

        public static GameObject CreateDevice(string name, Vector3 position, Vector3 scale, Color color, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            if (r != null)
            {
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
                else if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
                r.sharedMaterial = mat;
            }

            return go;
        }

        public static void CreateFloor(Transform parent, float size = 40f)
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.SetParent(parent, false);
            floor.transform.localScale = Vector3.one * (size / 10f);
            var r = floor.GetComponent<Renderer>();
            if (r != null)
            {
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                var c = new Color(0.18f, 0.2f, 0.24f, 1f);
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
                else if (mat.HasProperty("_Color")) mat.SetColor("_Color", c);
                r.sharedMaterial = mat;
            }
        }
    }
}
