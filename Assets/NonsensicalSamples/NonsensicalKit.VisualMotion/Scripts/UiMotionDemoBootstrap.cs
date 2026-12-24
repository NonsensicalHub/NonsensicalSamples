using System.Collections.Generic;
using NonsensicalKit.VisualMotion;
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
    /// 界面动效与主题示例：面板出入场、列表错开出现、弹窗缩放、数字滚动、进度填充、状态色过渡、主题切换、按钮悬停反馈，以及缓动/线性对比。
    /// 运行时搭建 UI，不依赖三维场景与自由镜头。
    /// </summary>
    public class UiMotionDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private VisualMotionSettings _motion;
        private VisualMotionTheme _themeDark;
        private VisualMotionTheme _themeLight;
        private VisualMotionTheme _activeTheme;

        private PanelTransition _demoPanel;
        private PanelTransition _leftPanel;
        private PopupScale _popup;
        private ListStaggerAppear _list;
        private NumberRoller _number;
        private ProgressReveal _progress;
        private StatusColorTransition _statusColor;
        private TMP_FontAsset _font;
        private bool _premium = true;
        private float _numberValue = 1280f;
        private bool _demoPanelVisible = true;
        private bool _statusAlarm;
        private TMP_Text _demoPanelToggleText;
        private TMP_Text _modeButtonText;
        private TMP_Text _themeButtonText;
        private TMP_Text _explain;
        private Transform _uiCanvas;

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
            BuildBackdrop();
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
            if (UnityEngine.Camera.main != null) return;
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<UnityEngine.Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.09f, 0.12f);
            go.AddComponent<AudioListener>();
        }

        private void CreateSettings()
        {
            _motion = ScriptableObject.CreateInstance<VisualMotionSettings>();
            _themeDark = ScriptableObject.CreateInstance<VisualMotionTheme>();
            _themeLight = ScriptableObject.CreateInstance<VisualMotionTheme>();
            _themeLight.Background = new Color(0.9f, 0.92f, 0.95f, 0.95f);
            _themeLight.Panel = new Color(1f, 1f, 1f, 0.92f);
            _themeLight.TextPrimary = new Color(0.12f, 0.14f, 0.18f, 1f);
            _themeLight.TextSecondary = new Color(0.35f, 0.38f, 0.45f, 1f);
            _themeLight.ButtonNormal = new Color(0.85f, 0.88f, 0.92f, 1f);
            _themeLight.ButtonHover = new Color(0.75f, 0.8f, 0.9f, 1f);
            _themeLight.Primary = new Color(0.15f, 0.45f, 0.9f, 1f);
            _activeTheme = _themeDark;
        }

        /// <summary>
        /// 铺一层跟随主题的底色，主题切换时背景也会一起变化。
        /// </summary>
        private void BuildBackdrop()
        {
            var canvasGo = new GameObject("BackdropCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -10;
            var bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            var rt = bg.GetComponent<RectTransform>();
            rt.SetParent(canvasGo.transform, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = _activeTheme.Background;
            var applier = bg.AddComponent<ThemeApplier>();
            applier.ColorRole = ThemeColorRole.Background;
            applier.Theme = _activeTheme;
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

            _uiCanvas = canvasRt;
            BuildTopBar(canvasRt);
            BuildExplain(canvasRt);
            BuildLeftPanel(canvasRt);
            BuildDemoPanel(canvasRt);
            BuildDataCard(canvasRt);
            BuildList(canvasRt);
            BuildPopup(canvasRt);
        }

        private void BuildTopBar(Transform canvas)
        {
            var bar = CreatePanel(canvas, "TopBar", new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -36f), new Vector2(0f, 72f), _activeTheme.Panel);
            bar.offsetMin = new Vector2(0f, bar.offsetMin.y);
            bar.offsetMax = new Vector2(0f, bar.offsetMax.y);

            var title = CreateLabel(bar, "NonsensicalKit.VisualMotion 演示：界面动效与主题", 22, TextAnchor.MiddleLeft);
            PlaceAnchored(title.rectTransform, new Vector2(0f, 0.5f), new Vector2(24f, 0f), new Vector2(760f, 48f), new Vector2(0f, 0.5f));

            var mode = AddTopButton(bar, "动效：缓动", -392f, 176f, TogglePremium);
            _modeButtonText = mode.GetComponentInChildren<TMP_Text>();
            var theme = AddTopButton(bar, "主题：深色", -204f, 168f, ToggleTheme);
            _themeButtonText = theme.GetComponentInChildren<TMP_Text>();
            var toggle = AddTopButton(bar, "隐藏左侧面板", -20f, 168f, ToggleLeftPanel);
            // 顶部按钮不随左侧面板滑出，方便把面板叫回来。
        }

        private void BuildExplain(Transform canvas)
        {
            var box = CreatePanel(canvas, "Explain", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(40f, -88f), new Vector2(760f, 78f), _activeTheme.Panel);
            box.pivot = new Vector2(0.5f, 1f);
            box.anchoredPosition = new Vector2(40f, -88f);
            _explain = CreateLabel(box, "点左侧按钮或顶部按钮。这里会写明正在演示哪个效果、该看哪里。", 18, TextAnchor.MiddleLeft);
            PlaceAnchored(_explain.rectTransform, new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(720f, 62f), new Vector2(0f, 0.5f));
        }

        private void BuildLeftPanel(Transform canvas)
        {
            var left = CreatePanel(canvas, "LeftPanel", new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -182f), new Vector2(340f, 720f), _activeTheme.Panel);
            left.pivot = new Vector2(0f, 1f);
            left.anchoredPosition = new Vector2(24f, -182f);
            _leftPanel = left.gameObject.AddComponent<PanelTransition>();
            _leftPanel.Motion = _motion;
            _leftPanel.Direction = PanelSlideDirection.Left;

            float y = -16f;
            y = AddSection(left, "界面动效，看对应的面板", y);
            y = AddPanelButton(left, "面板：隐藏 / 显示中间面板", y, ToggleDemoPanel);
            var pb = left.Find("面板：隐藏 / 显示中间面板");
            if (pb != null) _demoPanelToggleText = pb.GetComponentInChildren<TMP_Text>();
            y = AddPanelButton(left, "列表：错开出现", y, PlayListDemo);
            y = AddPanelButton(left, "弹窗：缩放出现", y, ShowPopupDemo);
            y = AddPanelButton(left, "数字：滚动变化", y, RollNumberDemo);
            y = AddPanelButton(left, "进度：填充动画", y, PlayProgressDemo);
            y = AddPanelButton(left, "状态色：正常 / 告警", y, ToggleStatusColor);

            y -= 8f;
            y = AddSection(left, "主题与按钮反馈", y);
            y = AddPanelButton(left, "主题：深色 / 浅色", y, ToggleTheme);
            y = AddPanelButton(left, "动效：缓动 / 线性", y, TogglePremium);

            y -= 8f;
            var note = CreateLabel(left, "把鼠标移到任意按钮上，或按下按钮，可看到按钮的悬停与按下反馈。", 14, TextAnchor.UpperLeft);
            note.color = _activeTheme.TextSecondary;
            PlaceAnchored(note.rectTransform, new Vector2(0f, 1f), new Vector2(22f, y - 4f), new Vector2(296f, 72f), new Vector2(0f, 1f));
        }

        private void BuildDemoPanel(Transform canvas)
        {
            var panel = CreatePanel(canvas, "DemoPanel", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(40f, -190f), new Vector2(760f, 300f), _activeTheme.Panel);
            panel.pivot = new Vector2(0.5f, 1f);
            panel.anchoredPosition = new Vector2(40f, -190f);
            _demoPanel = panel.gameObject.AddComponent<PanelTransition>();
            _demoPanel.Motion = _motion;
            _demoPanel.Direction = PanelSlideDirection.Left;

            var caption = CreateLabel(panel, "中间面板  ·  面板出入场", 18, TextAnchor.MiddleLeft);
            caption.color = _activeTheme.TextSecondary;
            PlaceAnchored(caption.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -16f), new Vector2(700f, 32f), new Vector2(0f, 1f));

            var body = CreateLabel(panel, "点左侧“面板：隐藏 / 显示中间面板”，看这块面板向左滑出并淡出，或滑入并淡入。\n顶部“隐藏左侧面板”演示的是左侧按钮面板本身的出入场。", 18, TextAnchor.UpperLeft);
            PlaceAnchored(body.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -64f), new Vector2(712f, 120f), new Vector2(0f, 1f));
        }

        private void BuildDataCard(Transform canvas)
        {
            var right = CreatePanel(canvas, "DataCard", new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-24f, -182f), new Vector2(340f, 320f), _activeTheme.Panel);
            right.pivot = new Vector2(1f, 1f);
            right.anchoredPosition = new Vector2(-24f, -182f);

            var caption = CreateLabel(right, "产量  ·  数字滚动", 16, TextAnchor.MiddleLeft);
            caption.color = _activeTheme.TextSecondary;
            PlaceAnchored(caption.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -16f), new Vector2(292f, 28f), new Vector2(0f, 1f));

            var numGo = CreateLabel(right, "1280", 46, TextAnchor.MiddleLeft);
            PlaceAnchored(numGo.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -46f), new Vector2(292f, 60f), new Vector2(0f, 1f));
            _number = numGo.gameObject.AddComponent<NumberRoller>();
            _number.Motion = _motion;
            _number.SetValue(1280f, false);

            var progressCaption = CreateLabel(right, "进度  ·  填充动画", 16, TextAnchor.MiddleLeft);
            progressCaption.color = _activeTheme.TextSecondary;
            PlaceAnchored(progressCaption.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -120f), new Vector2(292f, 26f), new Vector2(0f, 1f));

            var track = new GameObject("ProgressTrack", typeof(RectTransform), typeof(Image));
            track.transform.SetParent(right, false);
            var trackRt = track.GetComponent<RectTransform>();
            PlaceAnchored(trackRt, new Vector2(0f, 1f), new Vector2(24f, -154f), new Vector2(292f, 16f), new Vector2(0f, 1f));
            track.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.12f);

            var fillGo = new GameObject("Progress", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(trackRt, false);
            var fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            var fillImg = fillGo.GetComponent<Image>();
            fillImg.color = _activeTheme.Accent;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillAmount = 0.35f;
            _progress = fillGo.AddComponent<ProgressReveal>();
            _progress.Motion = _motion;
            _progress.Fill = fillImg;

            var statusCaption = CreateLabel(right, "状态色  ·  颜色过渡", 16, TextAnchor.MiddleLeft);
            statusCaption.color = _activeTheme.TextSecondary;
            PlaceAnchored(statusCaption.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -190f), new Vector2(292f, 26f), new Vector2(0f, 1f));

            var chip = new GameObject("StatusChip", typeof(RectTransform), typeof(Image));
            chip.transform.SetParent(right, false);
            var chipRt = chip.GetComponent<RectTransform>();
            PlaceAnchored(chipRt, new Vector2(0f, 1f), new Vector2(24f, -224f), new Vector2(292f, 64f), new Vector2(0f, 1f));
            chip.GetComponent<Image>().color = _activeTheme.Accent;
            _statusColor = chip.AddComponent<StatusColorTransition>();
            _statusColor.Motion = _motion;
            var chipText = CreateLabel(chipRt, "运行中", 20, TextAnchor.MiddleCenter);
        }

        private void BuildList(Transform canvas)
        {
            var listPanel = CreatePanel(canvas, "ListPanel", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(40f, 24f), new Vector2(560f, 230f), _activeTheme.Panel);
            listPanel.pivot = new Vector2(0.5f, 0f);
            listPanel.anchoredPosition = new Vector2(40f, 24f);

            var caption = CreateLabel(listPanel, "设备列表  ·  错开出现", 16, TextAnchor.MiddleLeft);
            PlaceAnchored(caption.rectTransform, new Vector2(0f, 1f), new Vector2(18f, -10f), new Vector2(320f, 28f), new Vector2(0f, 1f));
            caption.color = _activeTheme.TextSecondary;

            var listRoot = new GameObject("Items", typeof(RectTransform)).GetComponent<RectTransform>();
            listRoot.SetParent(listPanel, false);
            listRoot.anchorMin = Vector2.zero;
            listRoot.anchorMax = Vector2.one;
            listRoot.offsetMin = new Vector2(16f, 14f);
            listRoot.offsetMax = new Vector2(-16f, -44f);

            var items = new List<RectTransform>();
            for (int i = 0; i < 4; i++)
            {
                var item = CreatePanel(listRoot, "Item" + i, new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(0f, -16f - i * 40f), new Vector2(0f, 34f), _activeTheme.ButtonNormal);
                item.pivot = new Vector2(0.5f, 0.5f);
                item.anchorMin = new Vector2(0f, 1f);
                item.anchorMax = new Vector2(1f, 1f);
                item.sizeDelta = new Vector2(0f, 34f);
                item.anchoredPosition = new Vector2(0f, -16f - i * 40f);
                var itemTheme = item.GetComponent<ThemeApplier>();
                if (itemTheme != null) { itemTheme.ColorRole = ThemeColorRole.ButtonNormal; itemTheme.Apply(); }
                var label = CreateLabel(item, "设备 " + (i + 1), 16, TextAnchor.MiddleLeft);
                label.rectTransform.offsetMin = new Vector2(14f, 2f);
                items.Add(item);
            }

            _list = listRoot.gameObject.AddComponent<ListStaggerAppear>();
            _list.Motion = _motion;
            _list.SetItems(items.ToArray());
            _list.PlayOnEnable = false;
        }

        private void BuildPopup(Transform canvas)
        {
            var popup = CreatePanel(canvas, "Popup", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(40f, -140f), new Vector2(420f, 220f), _activeTheme.Panel);
            var text = CreateLabel(popup, "弹窗缩放\n这是 PopupScale 的出现效果", 20, TextAnchor.MiddleCenter);
            PlaceAnchored(text.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(360f, 90f), new Vector2(0.5f, 1f));

            var close = CreateButton(popup, "关闭弹窗", new Vector2(160f, 42f));
            PlaceAnchored(close.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0f, 22f), new Vector2(160f, 42f), new Vector2(0.5f, 0f));
            _popup = popup.gameObject.AddComponent<PopupScale>();
            _popup.Motion = _motion;
            close.onClick.AddListener(() => _popup.Hide());
            popup.gameObject.SetActive(false);
        }


        private bool _leftPanelVisible = true;

        private void SetPremium(bool premium)
        {
            _premium = premium;
            _demoPanel.UsePremium = premium;
            _leftPanel.UsePremium = premium;
            _popup.UsePremium = premium;
            _list.UsePremium = premium;
            _number.UsePremium = premium;
            _progress.UsePremium = premium;
            _statusColor.UsePremium = premium;
            if (_modeButtonText != null)
                _modeButtonText.text = premium ? "动效：缓动" : "动效：线性";
            Explain(premium
                ? "当前使用缓动。接下来的界面动画会带加减速，用来对比高级感。"
                : "当前使用线性。接下来的界面动画会匀速变化，用来对比旧观感。");
        }

        private void TogglePremium() => SetPremium(!_premium);

        private void ToggleLeftPanel()
        {
            _leftPanelVisible = !_leftPanelVisible;
            if (_leftPanelVisible) _leftPanel.Show();
            else _leftPanel.Hide();
            Explain(_leftPanelVisible
                ? "面板出入场：左侧按钮面板滑入并淡入。"
                : "面板出入场：左侧按钮面板已向左滑出并淡出。点顶部“显示左侧面板”可以把它叫回来。");
            RefreshTopToggleText();
        }

        private void RefreshTopToggleText()
        {
            var top = _uiCanvas != null ? _uiCanvas.Find("TopBar") : null;
            if (top == null) return;
            foreach (var t in top.GetComponentsInChildren<TMP_Text>(true))
            {
                if (t.text == "隐藏左侧面板" || t.text == "显示左侧面板")
                    t.text = _leftPanelVisible ? "隐藏左侧面板" : "显示左侧面板";
            }
        }

        private void ToggleDemoPanel()
        {
            _demoPanelVisible = !_demoPanelVisible;
            if (_demoPanelVisible) _demoPanel.Show();
            else _demoPanel.Hide();
            Explain(_demoPanelVisible
                ? "面板出入场：看画面中间偏上的“中间面板”，它滑入并淡入。"
                : "面板出入场：看画面中间偏上，“中间面板”已向左滑出并淡出。再点一次可让它滑回来。");
        }

        private void PlayListDemo()
        {
            _list.Play();
            Explain("列表错开出现：看底部“设备列表”，各项会依次淡入并上移。");
        }

        private void ShowPopupDemo()
        {
            _popup.Show();
            Explain("弹窗缩放出现：看画面中间的弹窗，它会从较小的尺寸放大出现。");
        }

        private void RollNumberDemo()
        {
            _numberValue += UnityEngine.Random.Range(20f, 180f);
            _number.SetValue(_numberValue, true);
            Explain("数字滚动：看右侧“产量”的数字，它会滚动到新的数值。");
        }

        private void PlayProgressDemo()
        {
            _progress.SetValue(UnityEngine.Random.Range(0.2f, 1f), true);
            Explain("进度填充：看右侧进度条，它会过渡到新的进度。");
        }

        private void ToggleStatusColor()
        {
            _statusAlarm = !_statusAlarm;
            _statusColor.TransitionTo(_statusAlarm ? _activeTheme.Danger : _activeTheme.Accent);
            var chip = _statusColor.GetComponentInChildren<TMP_Text>();
            if (chip != null) chip.text = _statusAlarm ? "告警" : "运行中";
            Explain(_statusAlarm
                ? "状态色过渡：看右侧下方的状态色块，它会过渡到告警色。"
                : "状态色过渡：看右侧下方的状态色块，它会过渡回正常的强调色。");
        }

        private void Explain(string text)
        {
            if (_explain != null) _explain.text = text;
        }

        private void ToggleTheme()
        {
            _activeTheme = _activeTheme == _themeDark ? _themeLight : _themeDark;
            foreach (var applier in Object.FindObjectsOfType<ThemeApplier>())
            {
                applier.Theme = _activeTheme;
                applier.Apply();
            }
            bool dark = _activeTheme == _themeDark;
            if (_themeButtonText != null)
                _themeButtonText.text = dark ? "主题：深色" : "主题：浅色";
            RefreshThemeVisuals();
            _statusColor.TransitionTo(_statusAlarm ? _activeTheme.Danger : _activeTheme.Accent);
            Explain(dark ? "主题切换：当前是深色主题，看面板、按钮、文字和背景的颜色。" : "主题切换：当前是浅色主题，看面板、按钮、文字和背景的颜色。");
        }

        private void RefreshThemeVisuals()
        {
            if (_uiCanvas == null) return;
            foreach (var text in _uiCanvas.GetComponentsInChildren<TMP_Text>(true))
                text.color = _activeTheme.TextPrimary;
            foreach (var button in _uiCanvas.GetComponentsInChildren<Button>(true))
            {
                var img = button.GetComponent<Image>();
                if (img != null) img.color = _activeTheme.ButtonNormal;
                var fb = button.GetComponent<ButtonFeedback>();
                if (fb != null) fb.Theme = _activeTheme;
            }
            if (_explain != null) _explain.color = _activeTheme.TextPrimary;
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

    }
}
