using System.Collections.Generic;
using NonsensicalKit.VisualMotion.Camera;
using UnityEngine;
#if TEXTMESHPRO_PRESENT
using TMPro;
#endif

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 画外指示示例：大场地上散布多台设备，部分设备在画面外时屏幕边缘出现指向箭头。
    /// </summary>
    public class OffscreenIndicatorDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private Transform _cameraRig;
        private readonly List<Transform> _devices = new List<Transform>();
        private readonly List<Transform> _alarms = new List<Transform>();
        private ViewTransition _view;
        private OffscreenIndicator _indicator;
        private AlarmLocator _alarm;
        private int _alarmCursor;
        private Vector3 _startPos;
        private Quaternion _startRot;
#if TEXTMESHPRO_PRESENT
        private TMP_FontAsset _font;
        private TMP_Text _hint;
#endif

        private static readonly Color AlarmColor = new Color(1f, 0.3f, 0.25f, 1f);
        private static readonly Color SelectColor = new Color(0.25f, 0.85f, 1f, 1f);

        private void Awake()
        {
            if (m_buildOnAwake) Build();
        }

        public void Build()
        {
            DemoUiUtil.EnsureEventSystem();
            _cameraRig = DemoUiUtil.EnsureCamera(new Vector3(0f, 7f, -12f), new Vector3(26f, 0f, 0f));
            _startPos = _cameraRig.position;
            _startRot = _cameraRig.rotation;
#if TEXTMESHPRO_PRESENT
            _font = DemoUiUtil.LoadChineseFont();
#endif
            var world = new GameObject("World").transform;
            DemoUiUtil.CreateFloor(world, 90f);

            // 近处一排设备，远处和两侧的设备在初始视角之外。
            AddDevice(world, "注塑机", new Vector3(-4f, 0.8f, 0f), 0);
            AddDevice(world, "机械臂", new Vector3(-1.2f, 0.8f, 1.5f), 1);
            AddDevice(world, "检测台", new Vector3(2f, 0.9f, 0.5f), 2);
            AddDevice(world, "码垛机", new Vector3(5f, 0.8f, -1f), 3);
            AddDevice(world, "仓储货架", new Vector3(-22f, 1.5f, 6f), 4);
            AddDevice(world, "包装线", new Vector3(24f, 0.8f, 4f), 5);
            AddDevice(world, "空压机", new Vector3(3f, 1f, 26f), 6);
            AddDevice(world, "配电柜", new Vector3(-8f, 1f, -24f), 7);
            AddDevice(world, "冷却塔", new Vector3(20f, 1.6f, -20f), 8);

            var systems = new GameObject("VisualMotionSystems");
            var motion = ScriptableObject.CreateInstance<VisualMotionSettings>();
            _view = systems.AddComponent<ViewTransition>();
            _view.Driven = _cameraRig;
            _view.Motion = motion;

            var alarmGo = new GameObject("AlarmLocator");
            _alarm = alarmGo.AddComponent<AlarmLocator>();
            _alarm.ViewTransition = _view;
            _alarm.NudgeCamera = false;

            _indicator = systems.AddComponent<OffscreenIndicator>();
            _indicator.TargetCamera = _cameraRig.GetComponent<UnityEngine.Camera>();
            _indicator.ViewTransition = _view;
            // 左侧按钮栏约占 310，箭头避开它。
            _indicator.ExtraMargins = new Vector4(300f, 0f, 0f, 0f);
            _indicator.ArrowClicked += OnArrowClicked;

            var freeCam = gameObject.AddComponent<DemoOrbitCamera>();
            freeCam.Bind(_cameraRig, true, () => _view.Cancel());

            BuildUi();
            TriggerAlarm();
            TriggerAlarm();
        }

        private void AddDevice(Transform world, string name, Vector3 pos, int i)
        {
            var d = DemoUiUtil.CreateDevice(name, pos, new Vector3(1.6f, pos.y * 2f, 1.6f),
                Color.HSVToRGB(i * 0.11f, 0.45f, 0.85f), world);
            _devices.Add(d.transform);
        }

        private void TriggerAlarm()
        {
            if (_devices.Count == 0) return;
            // 依次让远处的设备告警，保证至少有一个在画面外。
            int[] order = { 4, 5, 6, 7, 8, 0, 3 };
            Transform t = _devices[order[_alarmCursor % order.Length]];
            _alarmCursor++;
            if (_alarms.Contains(t)) return;
            _alarms.Add(t);
            _alarm.Locate(t, false);
            _indicator.AddTarget(t, AlarmColor, t.name);
            SetHint("告警：" + t.name + "。若它在画面外，看屏幕边缘的红色箭头，箭头指向该设备；点击箭头镜头会转过去。");
        }

        private void SelectFarDevice()
        {
            Transform t = _devices[6];
            _indicator.AddTarget(t, SelectColor, t.name);
            SetHint("选中：" + t.name + "（蓝色箭头）。拖动旋转镜头或滚轮缩放，目标进入画面后箭头会淡出。");
        }

        private void ClearAll()
        {
            _alarms.Clear();
            _indicator.ClearTargets();
            SetHint("已清除所有指示。点“告警：下一台设备”重新添加。");
        }

        private void BackToStart()
        {
            _view.TransitionTo(_startPos, _startRot);
            SetHint("回到初始视角。画面外的告警设备会重新在屏幕边缘显示箭头。");
        }

        private void OnArrowClicked(Transform t)
        {
            SetHint("点击了箭头：镜头正在转向 " + t.name + "。目标进入画面后，它的箭头会淡出。");
        }

        private void SetHint(string s)
        {
#if TEXTMESHPRO_PRESENT
            if (_hint != null) _hint.text = s;
#endif
        }

        private void BuildUi()
        {
            var canvas = DemoUiUtil.CreateCanvas();
            _indicator.TargetCanvas = canvas;
            var panel = DemoUiUtil.CreatePanel(canvas.transform, "Sidebar",
                new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(16f, 16f), new Vector2(310f, -16f),
                new Color(0.08f, 0.09f, 0.12f, 0.88f));

#if TEXTMESHPRO_PRESENT
            var title = DemoUiUtil.CreateLabel(panel, "画外指示", 22f, TextAlignmentOptions.Top, _font, Color.white);
            PlaceTop(title.rectTransform, -12f, 36f);

            _hint = DemoUiUtil.CreateLabel(panel,
                "画外的告警设备会在屏幕边缘内侧出现红色箭头，选中的设备是蓝色箭头，箭头随目标方向旋转。点箭头镜头转向该设备。拖动旋转，中键平移，滚轮缩放，WASD 移动。",
                14f, TextAlignmentOptions.TopLeft, _font, new Color(0.8f, 0.85f, 0.9f));
            PlaceTop(_hint.rectTransform, -52f, 170f);

            float y = -236f;
            AddSection(panel, "画外指示", ref y);
            DemoUiUtil.AddSidebarButton(panel, "告警：下一台设备", ref y, TriggerAlarm, _font,
                new Color(0.65f, 0.25f, 0.22f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "选中：远处的空压机", ref y, SelectFarDevice, _font,
                new Color(0.2f, 0.45f, 0.6f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "清除所有指示", ref y, ClearAll, _font,
                new Color(0.25f, 0.32f, 0.4f), Color.white);
            y -= 8f;
            AddSection(panel, "镜头", ref y);
            DemoUiUtil.AddSidebarButton(panel, "回到初始视角", ref y, BackToStart, _font,
                new Color(0.25f, 0.32f, 0.4f), Color.white);
#endif
        }

#if TEXTMESHPRO_PRESENT
        private static void PlaceTop(RectTransform rt, float y, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(-24f, h);
            rt.anchoredPosition = new Vector2(0f, y);
        }

        private void AddSection(Transform parent, string text, ref float y)
        {
            var label = DemoUiUtil.CreateLabel(parent, text, 15f, TextAlignmentOptions.Left, _font, new Color(0.65f, 0.72f, 0.8f));
            var rt = label.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(-36f, 26f);
            rt.anchoredPosition = new Vector2(0f, y);
            y -= 32f;
        }
#endif
    }
}
