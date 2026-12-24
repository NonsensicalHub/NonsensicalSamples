using System.Collections.Generic;
using NonsensicalKit.VisualMotion;
using NonsensicalKit.VisualMotion.Camera;
using UnityEngine;
#if TEXTMESHPRO_PRESENT
using TMPro;
#endif

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 悬停预选 + 选中落点 + 告警定位示例。
    /// </summary>
    public class SelectAlertDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private Transform _cameraRig;
        private readonly List<Transform> _devices = new List<Transform>();
        private ViewTransition _view;
        private FocusGuidance _focus;
        private HoverPreselect _hover;
        private SelectionGroundRing _ring;
        private AlarmLocator _alarm;
        private int _alarmIndex;
#if TEXTMESHPRO_PRESENT
        private TMP_FontAsset _font;
        private TMP_Text _hint;
#endif

        private void Awake()
        {
            if (m_buildOnAwake) Build();
        }

        public void Build()
        {
            DemoUiUtil.EnsureEventSystem();
            _cameraRig = DemoUiUtil.EnsureCamera(new Vector3(0f, 8f, -14f), new Vector3(28f, 0f, 0f));
#if TEXTMESHPRO_PRESENT
            _font = DemoUiUtil.LoadChineseFont();
#endif
            var world = new GameObject("World").transform;
            DemoUiUtil.CreateFloor(world);

            Vector3[] positions =
            {
                new Vector3(-4f, 0.8f, 0f),
                new Vector3(-1.2f, 0.8f, 1.5f),
                new Vector3(2f, 0.9f, 0.5f),
                new Vector3(5f, 0.8f, -1f),
            };
            string[] names = { "注塑机", "机械臂", "检测台", "码垛机" };
            for (int i = 0; i < positions.Length; i++)
            {
                var d = DemoUiUtil.CreateDevice(names[i], positions[i], new Vector3(1.4f, 1.6f, 1.4f),
                    Color.HSVToRGB(i * 0.18f, 0.45f, 0.85f), world);
                _devices.Add(d.transform);
            }

            var systems = new GameObject("VisualMotionSystems");
            var motion = ScriptableObject.CreateInstance<VisualMotionSettings>();
            _view = systems.AddComponent<ViewTransition>();
            _view.Driven = _cameraRig;
            _view.Motion = motion;
            _focus = systems.AddComponent<FocusGuidance>();
            _focus.ViewTransition = _view;
            _focus.Motion = motion;
            _focus.RegisterSceneRoots(world);

            var ringGo = new GameObject("SelectionRing");
            _ring = ringGo.AddComponent<SelectionGroundRing>();
            var alarmGo = new GameObject("AlarmLocator");
            _alarm = alarmGo.AddComponent<AlarmLocator>();
            _alarm.ViewTransition = _view;

            _hover = systems.AddComponent<HoverPreselect>();
            _hover.RaycastCamera = _cameraRig.GetComponent<UnityEngine.Camera>();
            _hover.FocusGuidance = _focus;
            _hover.SelectionRing = _ring;
            _hover.SetDevices(_devices);

            var freeCam = gameObject.AddComponent<DemoOrbitCamera>();
            freeCam.Bind(_cameraRig, false, () => _view.Cancel());

            BuildUi();
        }

        private void BuildUi()
        {
            var canvas = DemoUiUtil.CreateCanvas();
            var panel = DemoUiUtil.CreatePanel(canvas.transform, "Sidebar",
                new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(16f, 16f), new Vector2(300f, -16f),
                new Color(0.08f, 0.09f, 0.12f, 0.88f));

#if TEXTMESHPRO_PRESENT
            var title = DemoUiUtil.CreateLabel(panel, "选中 / 悬停 / 告警", 20f, TextAlignmentOptions.Top, _font, Color.white);
            var tr = title.rectTransform;
            tr.anchorMin = new Vector2(0f, 1f);
            tr.anchorMax = new Vector2(1f, 1f);
            tr.pivot = new Vector2(0.5f, 1f);
            tr.sizeDelta = new Vector2(-20f, 36f);
            tr.anchoredPosition = new Vector2(0f, -12f);

            _hint = DemoUiUtil.CreateLabel(panel,
                "左键点设备会聚焦并出现地面环。右键拖动旋转镜头，中键平移，滚轮缩放，WASD 移动。左侧按钮可触发告警定位。",
                14f, TextAlignmentOptions.TopLeft, _font, new Color(0.8f, 0.85f, 0.9f));
            var hr = _hint.rectTransform;
            hr.anchorMin = new Vector2(0f, 1f);
            hr.anchorMax = new Vector2(1f, 1f);
            hr.pivot = new Vector2(0.5f, 1f);
            hr.sizeDelta = new Vector2(-24f, 140f);
            hr.anchoredPosition = new Vector2(0f, -52f);

            float y = -210f;
            DemoUiUtil.AddSidebarButton(panel, "告警：下一台设备", ref y, TriggerAlarm, _font,
                new Color(0.65f, 0.25f, 0.22f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "选中落点：演示环", ref y, () =>
            {
                if (_devices.Count > 0) _ring.PlayAt(_devices[0]);
            }, _font, new Color(0.2f, 0.4f, 0.6f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "取消聚焦", ref y, () => _focus.ExitFocus(), _font,
                new Color(0.25f, 0.32f, 0.4f), Color.white);
#endif
        }

        private void TriggerAlarm()
        {
            if (_devices.Count == 0) return;
            _alarmIndex = (_alarmIndex + 1) % _devices.Count;
            _alarm.Locate(_devices[_alarmIndex], true);
#if TEXTMESHPRO_PRESENT
            if (_hint != null) _hint.text = "告警定位：" + _devices[_alarmIndex].name + "（红圈 + 镜头过渡）";
#endif
        }
    }
}
