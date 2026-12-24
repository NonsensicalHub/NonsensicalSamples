using System.Collections;
using NonsensicalKit.VisualMotion;
using NonsensicalKit.VisualMotion.Camera;
using UnityEngine;
#if TEXTMESHPRO_PRESENT
using TMPro;
#endif

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 剖切查看 + 镜头避障示例。
    /// </summary>
    public class CutAvoidDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private Transform _cameraRig;
        private Transform _building;
        private Transform _plane;
        private CrossSectionCutter _cutter;
        private CameraObstacleAvoidance _avoid;
        private ViewTransition _view;
        private float _planeX = 0f;
        private bool _cutOn;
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
            _cameraRig = DemoUiUtil.EnsureCamera(new Vector3(8f, 6f, -10f), new Vector3(20f, -35f, 0f));
#if TEXTMESHPRO_PRESENT
            _font = DemoUiUtil.LoadChineseFont();
#endif
            var world = new GameObject("World").transform;
            DemoUiUtil.CreateFloor(world, 50f);

            _building = new GameObject("Building").transform;
            _building.SetParent(world, false);

            // 外壳 + 内部设备，剖切开后能看到里面。
            DemoUiUtil.CreateDevice("外壳", new Vector3(0f, 2f, 0f), new Vector3(6f, 4f, 4f),
                new Color(0.45f, 0.5f, 0.58f, 1f), _building);
            DemoUiUtil.CreateDevice("内机 A", new Vector3(-1.2f, 1f, 0f), new Vector3(1.2f, 1.6f, 1.2f),
                new Color(0.3f, 0.7f, 0.85f), _building);
            DemoUiUtil.CreateDevice("内机 B", new Vector3(1.3f, 1.1f, 0.3f), new Vector3(1.4f, 1.8f, 1.1f),
                new Color(0.85f, 0.55f, 0.3f), _building);

            // 挡在镜头前的墙，用来演示避障。
            DemoUiUtil.CreateDevice("前景墙", new Vector3(3.5f, 1.5f, -4f), new Vector3(0.4f, 3f, 4f),
                new Color(0.3f, 0.32f, 0.36f), world);

            var systems = new GameObject("VisualMotionSystems");
            var motion = ScriptableObject.CreateInstance<VisualMotionSettings>();
            _view = systems.AddComponent<ViewTransition>();
            _view.Driven = _cameraRig;
            _view.Motion = motion;

            _plane = new GameObject("SectionPlane").transform;
            _plane.position = new Vector3(_planeX, 2f, 0f);
            _plane.rotation = Quaternion.LookRotation(Vector3.right);

            _cutter = systems.AddComponent<CrossSectionCutter>();
            _cutter.Plane = _plane;
            _cutter.TargetRoot = _building;
            _cutter.SectionEnabled = false;

            _avoid = _cameraRig.gameObject.AddComponent<CameraObstacleAvoidance>();
            _avoid.CameraTransform = _cameraRig;
            _avoid.LookAt = _building;
            _avoid.AvoidanceEnabled = true;

            var freeCam = gameObject.AddComponent<DemoOrbitCamera>();
            freeCam.Bind(_cameraRig, true, () => _view.Cancel());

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
            var title = DemoUiUtil.CreateLabel(panel, "剖切与镜头避障", 20f, TextAlignmentOptions.Top, _font, Color.white);
            var tr = title.rectTransform;
            tr.anchorMin = new Vector2(0f, 1f);
            tr.anchorMax = new Vector2(1f, 1f);
            tr.pivot = new Vector2(0.5f, 1f);
            tr.sizeDelta = new Vector2(-20f, 36f);
            tr.anchoredPosition = new Vector2(0f, -12f);

            _hint = DemoUiUtil.CreateLabel(panel,
                "拖动旋转镜头，中键平移，滚轮缩放，WASD 移动。避障要靠镜头靠近墙才能看出来。剖切会切开厂房外壳。",
                14f, TextAlignmentOptions.TopLeft, _font, new Color(0.8f, 0.85f, 0.9f));
            var hr = _hint.rectTransform;
            hr.anchorMin = new Vector2(0f, 1f);
            hr.anchorMax = new Vector2(1f, 1f);
            hr.pivot = new Vector2(0.5f, 1f);
            hr.sizeDelta = new Vector2(-24f, 130f);
            hr.anchoredPosition = new Vector2(0f, -52f);

            float y = -200f;
            DemoUiUtil.AddSidebarButton(panel, "剖切：开/关", ref y, ToggleCut, _font,
                new Color(0.2f, 0.4f, 0.65f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "剖切面：左移", ref y, () => MovePlane(-0.6f), _font,
                new Color(0.25f, 0.32f, 0.4f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "剖切面：右移", ref y, () => MovePlane(0.6f), _font,
                new Color(0.25f, 0.32f, 0.4f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "镜头：穿向墙内", ref y, NudgeIntoWall, _font,
                new Color(0.55f, 0.35f, 0.2f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "避障：开/关", ref y, ToggleAvoid, _font,
                new Color(0.25f, 0.32f, 0.4f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "镜头：复位", ref y, () =>
            {
                _view.TransitionTo(new Vector3(8f, 6f, -10f), Quaternion.Euler(20f, -35f, 0f));
            }, _font, new Color(0.25f, 0.32f, 0.4f), Color.white);
#endif
        }

        private void ToggleCut()
        {
            _cutOn = !_cutOn;
            _cutter.SectionEnabled = _cutOn;
#if TEXTMESHPRO_PRESENT
            if (_hint != null) _hint.text = _cutOn ? "剖切已开启，可左右移动裁剪面。" : "剖切已关闭，材质已恢复。";
#endif
        }

        private void MovePlane(float delta)
        {
            _planeX += delta;
            _cutter.MovePlane(new Vector3(_planeX, 2f, 0f), Vector3.right);
            if (!_cutOn)
            {
                _cutOn = true;
                _cutter.SectionEnabled = true;
            }
        }

        private void ToggleAvoid()
        {
            _avoid.AvoidanceEnabled = !_avoid.AvoidanceEnabled;
#if TEXTMESHPRO_PRESENT
            if (_hint != null)
                _hint.text = _avoid.AvoidanceEnabled ? "镜头避障已开启。" : "镜头避障已关闭（可对比穿模）。";
#endif
        }

        private void NudgeIntoWall()
        {
            // 目标位故意穿进前景墙后方，避障应把它挡在墙外。
            Vector3 targetPos = new Vector3(2.8f, 2.2f, -2.2f);
            Quaternion rot = Quaternion.LookRotation((_building.position + Vector3.up) - targetPos);
            _view.TransitionTo(targetPos, rot, 0.9f);
#if TEXTMESHPRO_PRESENT
            if (_hint != null)
                _hint.text = _avoid.AvoidanceEnabled
                    ? "正在穿墙：避障开启时应停在墙外。"
                    : "正在穿墙：避障关闭时会穿模。";
#endif
        }
    }
}
