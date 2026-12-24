using NonsensicalKit.VisualMotion;
using NonsensicalKit.VisualMotion.Camera;
using NonsensicalKit.VisualMotion.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if TEXTMESHPRO_PRESENT
using TMPro;
#endif

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 墙面透视示例：镜头靠近墙体时，靠近摄像机的墙面变成点状透明，能看到屋里的设备；可开关透视做对比。
    /// 运行时搭建场景与 UI。
    /// </summary>
    public class WallSeeThroughDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private VisualMotionSettings _motion;
        private VisualMotionTheme _activeTheme;

        private Transform _worldRoot;
        private Transform _cameraRig;
        private ViewTransition _view;

        private Transform _wallRoot;
        private CameraWallSeeThrough _wallSeeThrough;
        private TMP_Text _wallToggleText;

        private TMP_FontAsset _font;
        private TMP_Text _explain;

        private static readonly Vector3 OverviewPosition = new Vector3(0f, 7f, -13f);

        private void Awake()
        {
            if (m_buildOnAwake)
                Build();
        }

        public void Build()
        {
            EnsureEventSystem();
            EnsureCamera();
            CreateSettings();
            BuildWorld();
            BuildCameraSystems();
            BuildUI();
        }

        private void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        private void EnsureCamera()
        {
            if (UnityEngine.Camera.main != null)
            {
                _cameraRig = UnityEngine.Camera.main.transform;
            }
            else
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                var cam = go.AddComponent<UnityEngine.Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.08f, 0.09f, 0.12f);
                go.AddComponent<AudioListener>();
                _cameraRig = go.transform;
            }

            _cameraRig.position = OverviewPosition;
            _cameraRig.rotation = Quaternion.LookRotation(new Vector3(0f, 1.5f, 0f) - OverviewPosition, Vector3.up);
        }

        private void CreateSettings()
        {
            _motion = ScriptableObject.CreateInstance<VisualMotionSettings>();
            _activeTheme = ScriptableObject.CreateInstance<VisualMotionTheme>();
        }

        private void BuildWorld()
        {
            _worldRoot = new GameObject("World").transform;
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.SetParent(_worldRoot, false);
            floor.transform.localScale = new Vector3(3f, 1f, 3f);
            SetColor(floor, new Color(0.22f, 0.24f, 0.28f));

            BuildWallCorner();
        }

        /// <summary>
        /// 场景中央的小屋：前墙、左墙、右墙，屋里放一台设备。镜头靠近前墙时演示墙面透视。
        /// </summary>
        private void BuildWallCorner()
        {
            _wallRoot = new GameObject("WallCorner").transform;
            _wallRoot.SetParent(_worldRoot, false);
            _wallRoot.position = Vector3.zero;

            CreateWall("FrontWall", new Vector3(0f, 1.75f, -2f), new Vector3(5f, 3.5f, 0.25f), new Color(0.78f, 0.7f, 0.58f));
            CreateWall("LeftWall", new Vector3(-2.4f, 1.75f, 0.25f), new Vector3(0.25f, 3.5f, 4.5f), new Color(0.7f, 0.66f, 0.6f));
            CreateWall("RightWall", new Vector3(2.4f, 1.75f, 0.25f), new Vector3(0.25f, 3.5f, 4.5f), new Color(0.7f, 0.66f, 0.6f));

            var inside = GameObject.CreatePrimitive(PrimitiveType.Cube);
            inside.name = "InsideDevice";
            inside.transform.SetParent(_wallRoot, false);
            inside.transform.localPosition = new Vector3(0f, 0.9f, 0.6f);
            inside.transform.localScale = new Vector3(1.6f, 1.8f, 1.4f);
            SetColor(inside, new Color(0.25f, 0.6f, 0.75f));

            var lamp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            lamp.name = "InsideLamp";
            lamp.transform.SetParent(_wallRoot, false);
            lamp.transform.localPosition = new Vector3(0f, 2.0f, 0.6f);
            lamp.transform.localScale = new Vector3(0.4f, 0.15f, 0.4f);
            SetColor(lamp, new Color(0.95f, 0.8f, 0.3f));

            var holder = new GameObject("WallSeeThrough");
            holder.transform.SetParent(_worldRoot, false);
            _wallSeeThrough = holder.AddComponent<CameraWallSeeThrough>();
            _wallSeeThrough.SetFadeDistances(0.6f, 4f);
            // 只让三面墙参与透视，屋里的设备保持原样。
            _wallSeeThrough.SetWalls(new[]
            {
                _wallRoot.Find("FrontWall").GetComponent<Renderer>(),
                _wallRoot.Find("LeftWall").GetComponent<Renderer>(),
                _wallRoot.Find("RightWall").GetComponent<Renderer>()
            });
        }

        private void CreateWall(string name, Vector3 localPos, Vector3 scale, Color color)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(_wallRoot, false);
            wall.transform.localPosition = localPos;
            wall.transform.localScale = scale;
            SetColor(wall, color);
        }


        private void BuildCameraSystems()
        {
            var systems = new GameObject("CameraSystems");
            _view = systems.AddComponent<ViewTransition>();
            _view.Driven = _cameraRig;
            _view.Motion = _motion;

            var freeCam = systems.AddComponent<DemoOrbitCamera>();
            freeCam.Bind(_cameraRig, true, () =>
            {
                if (_view != null) _view.Cancel();
            });
        }

        private void BuildUI()
        {
            var canvasGo = new GameObject("DemoCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            _font = Resources.Load<TMP_FontAsset>("Fonts & Materials/SourceHanSansSC-Normal-2 SDF");
            canvasGo.AddComponent<GraphicRaycaster>();
            var canvasRt = canvasGo.GetComponent<RectTransform>();

            BuildTopBar(canvasRt);
            BuildExplain(canvasRt);
            BuildLeftPanel(canvasRt);
        }

        private void BuildTopBar(Transform canvas)
        {
            var bar = CreatePanel(canvas, "TopBar", new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -36f), new Vector2(0f, 72f), _activeTheme.Panel);
            bar.offsetMin = new Vector2(0f, bar.offsetMin.y);
            bar.offsetMax = new Vector2(0f, bar.offsetMax.y);

            var title = CreateLabel(bar, "NonsensicalKit.VisualMotion 演示：墙面透视", 22, TextAnchor.MiddleLeft);
            PlaceAnchored(title.rectTransform, new Vector2(0f, 0.5f), new Vector2(24f, 0f), new Vector2(760f, 48f), new Vector2(0f, 0.5f));
        }

        private void BuildExplain(Transform canvas)
        {
            var box = CreatePanel(canvas, "Explain", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(40f, -88f), new Vector2(760f, 78f), _activeTheme.Panel);
            box.pivot = new Vector2(0.5f, 1f);
            box.anchoredPosition = new Vector2(40f, -88f);
            _explain = CreateLabel(box, "点左侧按钮。拖动可旋转镜头，中键平移，滚轮缩放，WASD 移动，也可以自己把镜头推近墙体。", 18, TextAnchor.MiddleLeft);
            PlaceAnchored(_explain.rectTransform, new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(720f, 62f), new Vector2(0f, 0.5f));
        }

        private void BuildLeftPanel(Transform canvas)
        {
            var left = CreatePanel(canvas, "LeftPanel", new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -182f), new Vector2(340f, 300f), _activeTheme.Panel);
            left.pivot = new Vector2(0f, 1f);
            left.anchoredPosition = new Vector2(24f, -182f);

            float y = -16f;
            y = AddSection(left, "墙面透视，看中间的小屋", y);
            y = AddPanelButton(left, "墙面透视：靠近墙体", y, ApproachWall);
            y = AddPanelButton(left, "墙面透视：关闭透视", y, ToggleWallSeeThrough);
            var wallBtn = left.Find("墙面透视：关闭透视");
            if (wallBtn != null) _wallToggleText = wallBtn.GetComponentInChildren<TMP_Text>();
            y = AddPanelButton(left, "回到全景", y, BackToOverview);

            y -= 8f;
            var note = CreateLabel(left, "靠近后看小屋的前墙：靠近摄像机的部分会变透明，露出屋里的设备。", 14, TextAnchor.UpperLeft);
            note.color = _activeTheme.TextSecondary;
            PlaceAnchored(note.rectTransform, new Vector2(0f, 1f), new Vector2(22f, y - 4f), new Vector2(296f, 72f), new Vector2(0f, 1f));
        }

        private void ApproachWall()
        {
            if (_wallRoot == null || _wallSeeThrough == null) return;
            // 停在前墙外侧约 1 米处，平视屋里。
            Vector3 front = _wallRoot.TransformPoint(new Vector3(0f, 1.75f, -2f));
            Vector3 pos = front + new Vector3(0f, 0.2f, -1.1f);
            Quaternion rot = Quaternion.LookRotation(front + Vector3.forward * 3f - pos, Vector3.up);
            _view.TransitionTo(pos, rot);
            Explain(_wallSeeThrough.SeeThroughEnabled
                ? "墙面透视：镜头靠近小屋的前墙。看前墙，靠近摄像机的部分会变成点状透明，能看到屋里的设备；离得远的墙面仍不透明。"
                : "墙面透视：镜头靠近小屋的前墙。当前透视已关闭，前墙保持不透明，挡住屋里的设备。");
        }

        private void BackToOverview()
        {
            Quaternion rot = Quaternion.LookRotation(new Vector3(0f, 1.5f, 0f) - OverviewPosition, Vector3.up);
            _view.TransitionTo(OverviewPosition, rot);
            Explain("回到全景：镜头退回远处，墙面恢复不透明，可以再点“靠近墙体”对比。");
        }

        private void ToggleWallSeeThrough()
        {
            if (_wallSeeThrough == null) return;
            _wallSeeThrough.SeeThroughEnabled = !_wallSeeThrough.SeeThroughEnabled;
            bool on = _wallSeeThrough.SeeThroughEnabled;
            if (_wallToggleText != null)
                _wallToggleText.text = on ? "墙面透视：关闭透视" : "墙面透视：开启透视";
            Explain(on
                ? "墙面透视：已开启。若镜头在墙边，靠近摄像机的墙面会重新变成点状透明。"
                : "墙面透视：已关闭，墙体恢复原来的不透明材质。可再点一次开启，对比墙边的效果。");
        }

        private void Explain(string text)
        {
            if (_explain != null) _explain.text = text;
        }

        private static void SetColor(GameObject go, Color c)
        {
            var r = go.GetComponent<Renderer>();
            if (r == null) return;
            // instance material is OK for demo primitives
            r.material.color = c;
        }

        private RectTransform CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 anchoredPos, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.color = color;
            var applier = go.AddComponent<ThemeApplier>();
            applier.Theme = _activeTheme;
            applier.ColorRole = ThemeColorRole.Panel;
            return rt;
        }

        private TMP_Text CreateLabel(Transform parent, string text, int size, TextAnchor anchor)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(8f, 4f);
            rt.offsetMax = new Vector2(-8f, -4f);
            var t = go.AddComponent<TextMeshProUGUI>();
            if (_font != null) t.font = _font;
            t.text = text.Replace("\\n", "\n");
            t.fontSize = size;
            t.alignment = ToTmpAlignment(anchor);
            t.color = _activeTheme.TextPrimary;
            t.enableWordWrapping = true;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            return t;
        }

        private static void PlaceLabel(TMP_Text label, Vector2 anchoredPos, Vector2 size)
        {
            var rt = label.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
        }

        private static TextAlignmentOptions ToTmpAlignment(TextAnchor anchor)
        {
            switch (anchor)
            {
                case TextAnchor.UpperLeft: return TextAlignmentOptions.TopLeft;
                case TextAnchor.UpperCenter: return TextAlignmentOptions.Top;
                case TextAnchor.UpperRight: return TextAlignmentOptions.TopRight;
                case TextAnchor.MiddleLeft: return TextAlignmentOptions.Left;
                case TextAnchor.MiddleRight: return TextAlignmentOptions.Right;
                case TextAnchor.LowerLeft: return TextAlignmentOptions.BottomLeft;
                case TextAnchor.LowerCenter: return TextAlignmentOptions.Bottom;
                case TextAnchor.LowerRight: return TextAlignmentOptions.BottomRight;
                default: return TextAlignmentOptions.Center;
            }
        }


        private float AddSection(RectTransform parent, string title, float y)
        {
            var label = CreateLabel(parent, title, 15, TextAnchor.MiddleLeft);
            label.color = _activeTheme.TextSecondary;
            PlaceAnchored(label.rectTransform, new Vector2(0f, 1f), new Vector2(22f, y), new Vector2(276f, 26f), new Vector2(0f, 1f));
            return y - 32f;
        }

        private float AddPanelButton(RectTransform parent, string label, float y, UnityEngine.Events.UnityAction action)
        {
            var btn = CreateButton(parent, label, new Vector2(276f, 40f));
            PlaceAnchored(btn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(22f, y), new Vector2(276f, 40f), new Vector2(0f, 1f));
            if (action != null) btn.onClick.AddListener(action);
            return y - 48f;
        }

        private Button AddTopButton(RectTransform parent, string label, float xFromRight, float width, UnityEngine.Events.UnityAction action)
        {
            var btn = CreateButton(parent, label, new Vector2(width, 42f));
            PlaceAnchored(btn.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(xFromRight, 0f), new Vector2(width, 42f), new Vector2(1f, 0.5f));
            if (action != null) btn.onClick.AddListener(action);
            return btn;
        }

        private Button CreateButton(Transform parent, string label, Vector2 size)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.color = _activeTheme.ButtonNormal;
            var btn = go.GetComponent<Button>();
            var text = CreateLabel(rt, label, 16, TextAnchor.MiddleCenter);
            text.color = _activeTheme.TextPrimary;
            var fb = go.AddComponent<ButtonFeedback>();
            fb.Motion = _motion;
            fb.Theme = _activeTheme;
            fb.TargetGraphic = img;
            return btn;
        }

        private static void PlaceAnchored(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size, Vector2 pivot)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        private Button AddButton(Transform parent, string label, ref float y, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(260f, 32f);
            rt.anchoredPosition = new Vector2(0f, y);
            y -= 38f;
            var img = go.GetComponent<Image>();
            img.color = _activeTheme.ButtonNormal;
            var btn = go.GetComponent<Button>();
            if (action != null) btn.onClick.AddListener(action);
            var text = CreateLabel(rt, label, 14, TextAnchor.MiddleCenter);
            text.color = _activeTheme.TextPrimary;
            var fb = go.AddComponent<ButtonFeedback>();
            fb.Motion = _motion;
            fb.Theme = _activeTheme;
            fb.TargetGraphic = img;
            return btn;
        }
    }
}
