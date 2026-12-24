using System.Collections.Generic;
using NonsensicalKit.VisualMotion.Camera;
using UnityEngine;
#if TEXTMESHPRO_PRESENT
using TMPro;
#endif

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 开场依次出现示例：地面、厂房、设备按顺序升起淡入。
    /// </summary>
    public class IntroRevealDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private Transform _cameraRig;
        private IntroReveal _reveal;
        private ViewTransition _view;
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
            _cameraRig = DemoUiUtil.EnsureCamera(new Vector3(0f, 9f, -17f), new Vector3(26f, 0f, 0f));
#if TEXTMESHPRO_PRESENT
            _font = DemoUiUtil.LoadChineseFont();
#endif
            var world = new GameObject("World").transform;

            var ground = new List<Transform>();
            DemoUiUtil.CreateFloor(world, 40f);
            ground.Add(world.Find("Floor"));
            for (int i = -2; i <= 2; i++)
            {
                var road = DemoUiUtil.CreateDevice("道路标记", new Vector3(i * 4f, 0.02f, -6f), new Vector3(2f, 0.02f, 0.3f),
                    new Color(0.85f, 0.8f, 0.45f), world);
                ground.Add(road.transform);
            }

            var building = new List<Transform>();
            var root = new GameObject("厂房").transform;
            root.SetParent(world, false);
            building.Add(root);
            Color wall = new Color(0.62f, 0.66f, 0.72f);
            DemoUiUtil.CreateDevice("后墙", new Vector3(0f, 2.5f, 6f), new Vector3(18f, 5f, 0.3f), wall, root);
            DemoUiUtil.CreateDevice("左墙", new Vector3(-9f, 2.5f, 1f), new Vector3(0.3f, 5f, 10.3f), wall, root);
            DemoUiUtil.CreateDevice("右墙", new Vector3(9f, 2.5f, 1f), new Vector3(0.3f, 5f, 10.3f), wall, root);
            DemoUiUtil.CreateDevice("前墙左", new Vector3(-6f, 2.5f, -4f), new Vector3(6f, 5f, 0.3f), wall, root);
            DemoUiUtil.CreateDevice("前墙右", new Vector3(6f, 2.5f, -4f), new Vector3(6f, 5f, 0.3f), wall, root);
            for (int i = -2; i <= 2; i++)
                DemoUiUtil.CreateDevice("立柱", new Vector3(i * 4f, 2.8f, 5.6f), new Vector3(0.4f, 5.6f, 0.4f),
                    new Color(0.4f, 0.44f, 0.5f), root);
            DemoUiUtil.CreateDevice("屋顶", new Vector3(0f, 5.15f, 1f), new Vector3(18.6f, 0.3f, 10.8f),
                new Color(0.35f, 0.4f, 0.48f), root);

            var devices = new List<Transform>();
            Vector3[] pos =
            {
                new Vector3(-6f, 0.8f, 2f), new Vector3(-2f, 0.8f, 2.5f), new Vector3(2f, 0.9f, 2f),
                new Vector3(6f, 0.8f, 2.5f), new Vector3(-4f, 0.6f, -1.5f), new Vector3(0f, 0.6f, -1.5f),
                new Vector3(4f, 0.6f, -1.5f),
            };
            string[] names = { "注塑机", "机械臂", "检测台", "码垛机", "输送线A", "输送线B", "输送线C" };
            for (int i = 0; i < pos.Length; i++)
            {
                var d = DemoUiUtil.CreateDevice(names[i], pos[i], new Vector3(1.6f, pos[i].y * 2f, 1.6f),
                    Color.HSVToRGB(i * 0.13f, 0.5f, 0.9f), world);
                devices.Add(d.transform);
            }

            var systems = new GameObject("VisualMotionSystems");
            var motion = ScriptableObject.CreateInstance<VisualMotionSettings>();
            _view = systems.AddComponent<ViewTransition>();
            _view.Driven = _cameraRig;
            _view.Motion = motion;

            _reveal = systems.AddComponent<IntroReveal>();
            _reveal.Motion = motion;
            _reveal.AddGroup("地面", ground);
            _reveal.AddGroup("厂房", building);
            _reveal.AddGroup("设备", devices);

            var freeCam = gameObject.AddComponent<DemoOrbitCamera>();
            freeCam.Bind(_cameraRig, true, () => _view.Cancel());

            BuildUi();
        }

        private void Replay(IntroReveal.RevealStyle style, string label)
        {
            _reveal.Style = style;
            _reveal.Replay();
            SetHint(label + "：看场景中央，地面先出现，然后厂房墙体和屋顶，最后里面的设备依次升起落稳。");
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
            var title = DemoUiUtil.CreateLabel(panel, "开场依次出现", 22f, TextAlignmentOptions.Top, _font, Color.white);
            PlaceTop(title.rectTransform, -12f, 36f);

            _hint = DemoUiUtil.CreateLabel(panel,
                "进入场景时自动播放：地面、厂房、设备按顺序淡入并轻微升起后落稳。看场景中央。可重新播放或切换方式。拖动旋转，滚轮缩放。",
                14f, TextAlignmentOptions.TopLeft, _font, new Color(0.8f, 0.85f, 0.9f));
            PlaceTop(_hint.rectTransform, -52f, 150f);

            float y = -216f;
            AddSection(panel, "开场依次出现", ref y);
            DemoUiUtil.AddSidebarButton(panel, "重新播放：淡入 + 升起", ref y,
                () => Replay(IntroReveal.RevealStyle.FadeAndRise, "淡入 + 升起"), _font, new Color(0.2f, 0.45f, 0.6f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "重新播放：只淡入", ref y,
                () => Replay(IntroReveal.RevealStyle.Fade, "只淡入"), _font, new Color(0.2f, 0.4f, 0.55f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "重新播放：只升起", ref y,
                () => Replay(IntroReveal.RevealStyle.Rise, "只升起"), _font, new Color(0.2f, 0.4f, 0.55f), Color.white);
            y -= 8f;
            AddSection(panel, "状态", ref y);
            DemoUiUtil.AddSidebarButton(panel, "跳过，直接全部显示", ref y, () =>
            {
                _reveal.ShowImmediately();
                SetHint("已跳过开场，所有物体直接显示在最终位置。");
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
