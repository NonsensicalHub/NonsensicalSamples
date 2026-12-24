using System.Collections.Generic;
using NonsensicalKit.VisualMotion.Camera;
using UnityEngine;
#if TEXTMESHPRO_PRESENT
using TMPro;
#endif

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 自动巡航示例：镜头依次平滑切到几个预设视角并停留，用户操作镜头即停止。
    /// </summary>
    public class CameraTourDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private Transform _cameraRig;
        private CameraTour _tour;
        private ViewTransition _view;
        private Vector3 _startPos;
        private Quaternion _startRot;
#if TEXTMESHPRO_PRESENT
        private TMP_FontAsset _font;
        private TMP_Text _hint;
        private TMP_Text _status;
#endif

        private void Awake()
        {
            if (m_buildOnAwake) Build();
        }

        public void Build()
        {
            DemoUiUtil.EnsureEventSystem();
            _cameraRig = DemoUiUtil.EnsureCamera(new Vector3(0f, 12f, -22f), new Vector3(28f, 0f, 0f));
            _startPos = _cameraRig.position;
            _startRot = _cameraRig.rotation;
#if TEXTMESHPRO_PRESENT
            _font = DemoUiUtil.LoadChineseFont();
#endif
            var world = new GameObject("World").transform;
            DemoUiUtil.CreateFloor(world, 60f);

            // 三个区域：左侧产线、中间厂房、右侧仓储。
            for (int i = 0; i < 4; i++)
                DemoUiUtil.CreateDevice("产线设备" + (i + 1), new Vector3(-14f + i * 0.2f, 0.8f, -4f + i * 2.6f),
                    new Vector3(2f, 1.6f, 1.8f), new Color(0.35f, 0.6f, 0.85f), world);
            Color wall = new Color(0.62f, 0.66f, 0.72f);
            DemoUiUtil.CreateDevice("厂房后墙", new Vector3(0f, 2f, 4f), new Vector3(9f, 4f, 0.3f), wall, world);
            DemoUiUtil.CreateDevice("厂房左墙", new Vector3(-4.5f, 2f, 0.5f), new Vector3(0.3f, 4f, 7.3f), wall, world);
            DemoUiUtil.CreateDevice("厂房右墙", new Vector3(4.5f, 2f, 0.5f), new Vector3(0.3f, 4f, 7.3f), wall, world);
            DemoUiUtil.CreateDevice("厂房设备", new Vector3(0f, 0.9f, 0.5f), new Vector3(2f, 1.8f, 2f), new Color(0.9f, 0.6f, 0.3f), world);
            for (int x = 0; x < 3; x++)
            for (int z = 0; z < 3; z++)
                DemoUiUtil.CreateDevice("货架", new Vector3(12f + x * 2.6f, 1.5f, -3f + z * 3f),
                    new Vector3(1.6f, 3f, 1.2f), new Color(0.45f, 0.75f, 0.5f), world);

            var systems = new GameObject("VisualMotionSystems");
            var motion = ScriptableObject.CreateInstance<VisualMotionSettings>();
            _view = systems.AddComponent<ViewTransition>();
            _view.Driven = _cameraRig;
            _view.Motion = motion;

            _tour = systems.AddComponent<CameraTour>();
            _tour.Driven = _cameraRig;
            _tour.Motion = motion;
            _tour.DwellSeconds = 2.5f;
            _tour.TransitionDuration = 1.8f;
            var stops = new List<CameraTour.TourStop>
            {
                Look("全景", new Vector3(0f, 14f, -24f), new Vector3(0f, 1f, 0f)),
                Look("左侧产线", new Vector3(-20f, 6f, -12f), new Vector3(-14f, 0.8f, 0f)),
                Look("中间厂房", new Vector3(0f, 5f, -11f), new Vector3(0f, 1.2f, 0.5f)),
                Look("右侧仓储", new Vector3(22f, 7f, -12f), new Vector3(14.5f, 1.2f, 0f)),
                Look("俯视", new Vector3(0f, 26f, -6f), new Vector3(0f, 0f, 0f)),
            };
            _tour.SetStops(stops);
            _tour.StoppedByUser += () => SetHint("检测到你操作了镜头，巡航已停止。点“开始巡航”可重新开始。");

            var freeCam = gameObject.AddComponent<DemoOrbitCamera>();
            freeCam.Bind(_cameraRig, true, () =>
            {
                _view.Cancel();
                _tour.NotifyUserInput();
            });

            BuildUi();
        }

        private static CameraTour.TourStop Look(string name, Vector3 pos, Vector3 target)
        {
            Quaternion rot = Quaternion.LookRotation(target - pos, Vector3.up);
            return new CameraTour.TourStop(name, pos, rot.eulerAngles);
        }

        private void Update()
        {
#if TEXTMESHPRO_PRESENT
            if (_status == null || _tour == null) return;
            _status.text = _tour.IsPlaying
                ? "巡航中：" + (string.IsNullOrEmpty(_tour.CurrentStopName) ? "前往第一个视角" : _tour.CurrentStopName)
                : "巡航已停止";
#endif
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
            var panel = DemoUiUtil.CreatePanel(canvas.transform, "Sidebar",
                new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(16f, 16f), new Vector2(310f, -16f),
                new Color(0.08f, 0.09f, 0.12f, 0.88f));

#if TEXTMESHPRO_PRESENT
            var title = DemoUiUtil.CreateLabel(panel, "自动巡航", 22f, TextAlignmentOptions.Top, _font, Color.white);
            PlaceTop(title.rectTransform, -12f, 36f);

            _hint = DemoUiUtil.CreateLabel(panel,
                "点“开始巡航”，看镜头依次平滑切到全景、左侧产线、中间厂房、右侧仓储和俯视，并在每个视角停留。拖动、滚轮或 WASD 操作镜头会立刻停止巡航。",
                14f, TextAlignmentOptions.TopLeft, _font, new Color(0.8f, 0.85f, 0.9f));
            PlaceTop(_hint.rectTransform, -52f, 170f);

            _status = DemoUiUtil.CreateLabel(panel, "巡航已停止", 15f, TextAlignmentOptions.Left, _font, new Color(1f, 0.85f, 0.45f));
            PlaceTop(_status.rectTransform, -222f, 26f);

            float y = -262f;
            AddSection(panel, "自动巡航", ref y);
            DemoUiUtil.AddSidebarButton(panel, "开始巡航", ref y, () =>
            {
                _view.Cancel();
                _tour.Loop = true;
                _tour.Play();
                SetHint("巡航开始：镜头依次前往各个预设视角，到每个视角后停留约 2.5 秒，然后循环。操作镜头即停止。");
            }, _font, new Color(0.2f, 0.45f, 0.6f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "停止巡航", ref y, () =>
            {
                _tour.Stop();
                SetHint("已停止巡航，镜头停在当前位置。");
            }, _font, new Color(0.25f, 0.32f, 0.4f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "巡航一次（不循环）", ref y, () =>
            {
                _view.Cancel();
                _tour.Loop = false;
                _tour.Play();
                SetHint("巡航一次：依次经过所有视角，到最后一个视角停留后结束，不回到开头。");
            }, _font, new Color(0.2f, 0.4f, 0.55f), Color.white);
            y -= 8f;
            AddSection(panel, "镜头", ref y);
            DemoUiUtil.AddSidebarButton(panel, "回到初始视角", ref y, () =>
            {
                _tour.Stop();
                _view.TransitionTo(_startPos, _startRot);
            }, _font, new Color(0.25f, 0.32f, 0.4f), Color.white);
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
