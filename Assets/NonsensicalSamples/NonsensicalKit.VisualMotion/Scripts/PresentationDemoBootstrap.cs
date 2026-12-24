using System.Collections.Generic;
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
    /// 镜头与设备状态示例：镜头过渡、聚焦引导、待机环绕、设备状态提示。
    /// 界面动效与主题见 UiMotionDemo，墙面透视见 WallSeeThroughDemo。运行时搭建场景与 UI。
    /// </summary>
    public class PresentationDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private VisualMotionSettings _motion;
        private VisualMotionTheme _theme;
        private bool _premium = true;

        private Transform _worldRoot;
        private Transform _cameraRig;
        private ViewTransition _view;
        private FocusGuidance _focus;
        private IdleOrbit _orbit;
        private readonly List<Transform> _devices = new List<Transform>();
        private readonly List<StatusCue> _cues = new List<StatusCue>();
        private int _focusIndex;

        private TMP_FontAsset _font;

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
            SetPremium(true);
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
                return;
            }

            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<UnityEngine.Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.09f, 0.12f);
            go.AddComponent<AudioListener>();
            go.transform.position = new Vector3(0f, 8f, -14f);
            go.transform.rotation = Quaternion.Euler(28f, 0f, 0f);
            _cameraRig = go.transform;
        }

        private void CreateSettings()
        {
            _motion = ScriptableObject.CreateInstance<VisualMotionSettings>();
            _theme = ScriptableObject.CreateInstance<VisualMotionTheme>();
        }

        private void BuildWorld()
        {
            _worldRoot = new GameObject("World").transform;
            // Floor
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.SetParent(_worldRoot, false);
            floor.transform.localScale = new Vector3(2.2f, 1f, 1.6f);
            SetColor(floor, new Color(0.22f, 0.24f, 0.28f));

            // Devices row
            for (int i = 0; i < 4; i++)
            {
                var device = new GameObject("Device_" + i).transform;
                device.SetParent(_worldRoot, false);
                device.position = new Vector3(-4.5f + i * 3f, 0f, 2.5f);

                var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
                body.name = "Body";
                body.transform.SetParent(device, false);
                body.transform.localScale = new Vector3(1.4f, 1.8f, 1.2f);
                body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
                SetColor(body, new Color(0.45f, 0.48f, 0.55f));

                var lamp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                lamp.name = "Lamp";
                lamp.transform.SetParent(device, false);
                lamp.transform.localScale = new Vector3(0.35f, 0.15f, 0.35f);
                lamp.transform.localPosition = new Vector3(0f, 2.0f, 0f);
                SetColor(lamp, new Color(0.7f, 0.75f, 0.8f));

                var cue = device.gameObject.AddComponent<StatusCue>();
                cue.SetRenderers(device.GetComponentsInChildren<Renderer>());
                if (i == 0) cue.Kind = DeviceStatusCueKind.Running;
                if (i == 3) cue.Kind = DeviceStatusCueKind.Alarm;

                _devices.Add(device);
                _cues.Add(cue);
            }

            // Area marker
            var area = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            area.name = "AreaPad";
            area.transform.SetParent(_worldRoot, false);
            area.transform.position = new Vector3(0f, 0.05f, -3f);
            area.transform.localScale = new Vector3(3f, 0.05f, 3f);
            SetColor(area, new Color(0.3f, 0.45f, 0.55f));
        }

        private void BuildCameraSystems()
        {
            var systems = new GameObject("CameraSystems");
            _view = systems.AddComponent<ViewTransition>();
            _view.Driven = _cameraRig;
            _view.Motion = _motion;

            _focus = systems.AddComponent<FocusGuidance>();
            var fade = systems.AddComponent<ObjectFadeController>();
            // Force serialized wiring via public API
            _focus.RegisterSceneRoots(_worldRoot);
            // Use reflection-free assignment: FocusGuidance grabs ViewTransition via GetComponent
            // Set motion through a small helper on FocusGuidance - we exposed ViewTransition property only.
            // Motion is serialized; set via public field pattern - add runtime assign:
            _focus.ViewTransition = _view;
            _focus.Motion = _motion;
            _focus.FadeController = fade;

            _orbit = systems.AddComponent<IdleOrbit>();
            _orbit.Driven = _cameraRig;
            _orbit.Pivot = _worldRoot;
            _orbit.OrbitEnabled = false;

            var freeCam = systems.AddComponent<DemoOrbitCamera>();
            freeCam.Bind(_cameraRig, true, () =>
            {
                if (_view != null) _view.Cancel();
                if (_orbit != null)
                {
                    _orbit.OrbitEnabled = false;
                    _orbit.NotifyUserInput();
                }
            });
        }

        private TMP_Text _modeButtonText;
        private TMP_Text _explain;
        private TMP_Text _deviceLabel;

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
            BuildRightInfo(canvasRt);
        }

        private void BuildTopBar(Transform canvas)
        {
            var bar = CreatePanel(canvas, "TopBar", new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -36f), new Vector2(0f, 72f), _theme.Panel);
            bar.offsetMin = new Vector2(0f, bar.offsetMin.y);
            bar.offsetMax = new Vector2(0f, bar.offsetMax.y);

            var title = CreateLabel(bar, "NonsensicalKit.VisualMotion 演示：镜头与设备状态", 22, TextAnchor.MiddleLeft);
            PlaceAnchored(title.rectTransform, new Vector2(0f, 0.5f), new Vector2(24f, 0f), new Vector2(760f, 48f), new Vector2(0f, 0.5f));

            var mode = AddTopButton(bar, "动效：缓动", -20f, 176f, TogglePremium);
            _modeButtonText = mode.GetComponentInChildren<TMP_Text>();
        }

        private void BuildExplain(Transform canvas)
        {
            var box = CreatePanel(canvas, "Explain", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(40f, -88f), new Vector2(760f, 78f), _theme.Panel);
            box.pivot = new Vector2(0.5f, 1f);
            box.anchoredPosition = new Vector2(40f, -88f);
            _explain = CreateLabel(box, "点左侧按钮。拖动可旋转镜头，中键平移，滚轮缩放，WASD 移动。这里会写明正在演示哪个效果、该看哪里。", 18, TextAnchor.MiddleLeft);
            PlaceAnchored(_explain.rectTransform, new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(720f, 62f), new Vector2(0f, 0.5f));
        }

        private void BuildLeftPanel(Transform canvas)
        {
            var left = CreatePanel(canvas, "LeftPanel", new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -182f), new Vector2(340f, 560f), _theme.Panel);
            left.pivot = new Vector2(0f, 1f);
            left.anchoredPosition = new Vector2(24f, -182f);

            float y = -16f;
            y = AddSection(left, "镜头，看中间的场景", y);
            y = AddPanelButton(left, "镜头过渡：看向区域", y, TransitionToArea);
            y = AddPanelButton(left, "镜头过渡：下一台设备", y, TransitionToNextDevice);
            y = AddPanelButton(left, "聚焦引导：对准当前设备", y, FocusCurrent);
            y = AddPanelButton(left, "聚焦引导：退出", y, ExitFocusDemo);
            y = AddPanelButton(left, "待机环绕：开 / 关", y, ToggleOrbit);

            y -= 8f;
            y = AddSection(left, "设备状态，看当前这台设备", y);
            y = AddPanelButton(left, "状态提示：运行呼吸", y, () => SetCue(DeviceStatusCueKind.Running));
            y = AddPanelButton(left, "状态提示：告警闪烁", y, () => SetCue(DeviceStatusCueKind.Alarm));
            y = AddPanelButton(left, "数据到达：设备强调", y, PulseData);

            y -= 8f;
            var note = CreateLabel(left, "当前设备显示在右上角。界面动效与主题见 UiMotionDemo，墙面透视见 WallSeeThroughDemo。", 14, TextAnchor.UpperLeft);
            note.color = _theme.TextSecondary;
            PlaceAnchored(note.rectTransform, new Vector2(0f, 1f), new Vector2(22f, y - 4f), new Vector2(296f, 72f), new Vector2(0f, 1f));
        }

        private void BuildRightInfo(Transform canvas)
        {
            var right = CreatePanel(canvas, "RightInfo", new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-24f, -182f), new Vector2(340f, 64f), _theme.Panel);
            right.pivot = new Vector2(1f, 1f);
            right.anchoredPosition = new Vector2(-24f, -182f);

            _deviceLabel = CreateLabel(right, "当前设备：设备 1", 18, TextAnchor.MiddleLeft);
            _deviceLabel.color = _theme.TextSecondary;
            PlaceAnchored(_deviceLabel.rectTransform, new Vector2(0f, 0.5f), new Vector2(24f, 0f), new Vector2(292f, 36f), new Vector2(0f, 0.5f));
        }

        private void SetPremium(bool premium)
        {
            _premium = premium;
            _view.UsePremiumMotion = premium;
            if (_modeButtonText != null)
                _modeButtonText.text = premium ? "动效：缓动" : "动效：线性";
            Explain(premium
                ? "当前使用缓动。接下来的镜头动画会带加减速，用来对比高级感。"
                : "当前使用线性。接下来的镜头动画会匀速变化，用来对比旧观感。");
        }

        private void TogglePremium() => SetPremium(!_premium);

        private void TransitionToArea()
        {
            var area = _worldRoot.Find("AreaPad");
            if (area == null) return;
            Vector3 pos = area.position + new Vector3(0f, 6f, -8f);
            Quaternion rot = Quaternion.LookRotation(area.position + Vector3.up - pos, Vector3.up);
            _orbit.NotifyUserInput();
            _view.TransitionTo(pos, rot);
            Explain("镜头过渡：镜头正在移向场景前方的区域平台。");
        }

        private void TransitionToNextDevice()
        {
            if (_devices.Count == 0) return;
            _focusIndex = (_focusIndex + 1) % _devices.Count;
            var d = _devices[_focusIndex];
            Vector3 pos = d.position + new Vector3(0f, 3.5f, -5f);
            Quaternion rot = Quaternion.LookRotation(d.position + Vector3.up - pos, Vector3.up);
            _orbit.NotifyUserInput();
            _view.TransitionTo(pos, rot);
            RefreshDeviceLabel();
            Explain("镜头过渡：镜头正在移向设备 " + (_focusIndex + 1) + "。右上角会显示当前设备。");
        }

        private void ExitFocusDemo()
        {
            _focus.ExitFocus();
            Explain("聚焦引导：已退出聚焦，镜头回到进入聚焦前的视角。");
        }

        private void RefreshDeviceLabel()
        {
            if (_deviceLabel != null)
                _deviceLabel.text = "当前设备：设备 " + (_focusIndex + 1);
        }

        private void Explain(string text)
        {
            if (_explain != null) _explain.text = text;
        }

        private void FocusCurrent()
        {
            if (_devices.Count == 0) return;
            _orbit.NotifyUserInput();
            _orbit.OrbitEnabled = false;
            _focus.FocusOn(_devices[_focusIndex]);
            RefreshDeviceLabel();
            Explain("聚焦引导：镜头靠近设备 " + (_focusIndex + 1) + "，其他物体会淡出。");
        }

        private void ToggleOrbit()
        {
            if (_orbit.OrbitEnabled)
            {
                _orbit.OrbitEnabled = false;
                _orbit.NotifyUserInput();
                Explain("待机环绕：已关闭，镜头停止绕场景旋转。");
            }
            else
            {
                _orbit.IdleSeconds = 0.5f;
                _orbit.ForceStart();
                Explain("待机环绕：已开启，镜头会绕场景缓慢旋转。再点一次可关闭。");
            }
        }

        private void SetCue(DeviceStatusCueKind kind)
        {
            if (_cues.Count == 0) return;
            _cues[_focusIndex].Kind = kind;
            RefreshDeviceLabel();
            if (kind == DeviceStatusCueKind.Alarm)
                Explain("状态提示：看设备 " + (_focusIndex + 1) + "，它进入告警闪烁。");
            else
                Explain("状态提示：看设备 " + (_focusIndex + 1) + "，它进入运行呼吸。");
        }

        private void PulseData()
        {
            foreach (var c in _cues) c.PulseEmphasis();
            Explain("数据到达：看场景里的设备，它们会强调闪一下。");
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
            applier.Theme = _theme;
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
            t.color = _theme.TextPrimary;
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
            label.color = _theme.TextSecondary;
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
            img.color = _theme.ButtonNormal;
            var btn = go.GetComponent<Button>();
            var text = CreateLabel(rt, label, 16, TextAnchor.MiddleCenter);
            text.color = _theme.TextPrimary;
            var fb = go.AddComponent<ButtonFeedback>();
            fb.Motion = _motion;
            fb.Theme = _theme;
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
            img.color = _theme.ButtonNormal;
            var btn = go.GetComponent<Button>();
            if (action != null) btn.onClick.AddListener(action);
            var text = CreateLabel(rt, label, 14, TextAnchor.MiddleCenter);
            text.color = _theme.TextPrimary;
            var fb = go.AddComponent<ButtonFeedback>();
            fb.Motion = _motion;
            fb.Theme = _theme;
            fb.TargetGraphic = img;
            return btn;
        }
    }
}
