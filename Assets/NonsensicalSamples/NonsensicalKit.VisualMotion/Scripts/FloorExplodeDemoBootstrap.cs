using System.Collections.Generic;
using NonsensicalKit.VisualMotion.Camera;
using UnityEngine;
#if TEXTMESHPRO_PRESENT
using TMPro;
#endif

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 楼层分离示例：四层厂房，抬起或侧移上层，露出下面一层。
    /// </summary>
    public class FloorExplodeDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private const int FloorTotal = 4;
        private const float FloorHeight = 3f;

        private Transform _cameraRig;
        private FloorSeparator _separator;
        private ViewTransition _view;
        private int _floor;
        private bool _sideways;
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
            _cameraRig = DemoUiUtil.EnsureCamera(new Vector3(16f, 13f, -20f), new Vector3(24f, -38f, 0f));
#if TEXTMESHPRO_PRESENT
            _font = DemoUiUtil.LoadChineseFont();
#endif
            var world = new GameObject("World").transform;
            DemoUiUtil.CreateFloor(world, 50f);

            var building = new GameObject("多层厂房").transform;
            building.SetParent(world, false);
            var floors = new List<Transform>();
            Color[] floorColors =
            {
                new Color(0.35f, 0.6f, 0.85f), new Color(0.45f, 0.75f, 0.5f),
                new Color(0.9f, 0.65f, 0.3f), new Color(0.75f, 0.45f, 0.7f),
            };
            for (int f = 0; f < FloorTotal; f++)
            {
                var floor = new GameObject((f + 1) + "层").transform;
                floor.SetParent(building, false);
                floors.Add(floor);
                float baseY = f * FloorHeight;
                DemoUiUtil.CreateDevice("楼板", new Vector3(0f, baseY + 0.1f, 0f), new Vector3(12f, 0.2f, 9f),
                    new Color(0.55f, 0.57f, 0.6f), floor);
                // 后墙和两侧矮墙，前面敞开，便于看到楼层内部。
                DemoUiUtil.CreateDevice("后墙", new Vector3(0f, baseY + 1.5f, 4.4f), new Vector3(12f, 2.6f, 0.2f),
                    new Color(0.68f, 0.7f, 0.74f), floor);
                DemoUiUtil.CreateDevice("左墙", new Vector3(-5.9f, baseY + 1.5f, 0f), new Vector3(0.2f, 2.6f, 9f),
                    new Color(0.64f, 0.66f, 0.7f), floor);
                DemoUiUtil.CreateDevice("右墙", new Vector3(5.9f, baseY + 1.5f, 0f), new Vector3(0.2f, 2.6f, 9f),
                    new Color(0.64f, 0.66f, 0.7f), floor);
                for (int i = 0; i < 3; i++)
                    DemoUiUtil.CreateDevice((f + 1) + "层设备" + (i + 1), new Vector3(-3.6f + i * 3.6f, baseY + 0.9f, 0.5f),
                        new Vector3(1.8f, 1.4f, 1.8f), floorColors[f], floor);
            }

            var roof = new GameObject("屋顶").transform;
            roof.SetParent(floors[FloorTotal - 1], false);
            DemoUiUtil.CreateDevice("屋顶板", new Vector3(0f, FloorTotal * FloorHeight + 0.1f, 0f), new Vector3(12.4f, 0.25f, 9.4f),
                new Color(0.35f, 0.4f, 0.48f), roof);

            var systems = new GameObject("VisualMotionSystems");
            var motion = ScriptableObject.CreateInstance<VisualMotionSettings>();
            _view = systems.AddComponent<ViewTransition>();
            _view.Driven = _cameraRig;
            _view.Motion = motion;

            _separator = building.gameObject.AddComponent<FloorSeparator>();
            _separator.Motion = motion;
            _separator.SetFloors(floors);
            _separator.LiftPerFloor = 3.2f;
            _separator.SideOffsetPerFloor = 13f;
            _separator.SideDirection = Vector3.right;

            var freeCam = gameObject.AddComponent<DemoOrbitCamera>();
            freeCam.Bind(_cameraRig, true, () => _view.Cancel());

            BuildUi();
        }

        private void Apply()
        {
            _separator.Separate(_floor, _sideways);
            SetHint("露出 " + (_floor + 1) + " 层：看厂房，第 " + (_floor + 2) + " 层及以上已" +
                    (_sideways ? "抬起并向右移开" : "抬起") + "，可以看清 " + (_floor + 1) + " 层里的设备。");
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
            var title = DemoUiUtil.CreateLabel(panel, "楼层分离", 22f, TextAlignmentOptions.Top, _font, Color.white);
            PlaceTop(title.rectTransform, -12f, 36f);

            _hint = DemoUiUtil.CreateLabel(panel,
                "四层厂房，每层颜色不同。选择要露出的楼层，它上面的楼层会平滑抬起或向右移开。拖动旋转，中键平移，滚轮缩放。",
                14f, TextAlignmentOptions.TopLeft, _font, new Color(0.8f, 0.85f, 0.9f));
            PlaceTop(_hint.rectTransform, -52f, 130f);

            float y = -196f;
            AddSection(panel, "楼层分离：选择露出的楼层", ref y);
            for (int f = 0; f < FloorTotal - 1; f++)
            {
                int captured = f;
                DemoUiUtil.AddSidebarButton(panel, "露出 " + (f + 1) + " 层", ref y, () =>
                {
                    _floor = captured;
                    Apply();
                }, _font, new Color(0.2f, 0.45f, 0.6f), Color.white);
            }

            y -= 8f;
            AddSection(panel, "分离方式", ref y);
            DemoUiUtil.AddSidebarButton(panel, "方式：向上抬起", ref y, () =>
            {
                _sideways = false;
                if (_separator.IsSeparated) Apply();
                else SetHint("分离方式：向上抬起。再选择要露出的楼层。");
            }, _font, new Color(0.2f, 0.4f, 0.55f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "方式：抬起并向右移开", ref y, () =>
            {
                _sideways = true;
                if (_separator.IsSeparated) Apply();
                else SetHint("分离方式：抬起并向右移开。再选择要露出的楼层。");
            }, _font, new Color(0.2f, 0.4f, 0.55f), Color.white);
            y -= 8f;
            AddSection(panel, "恢复", ref y);
            DemoUiUtil.AddSidebarButton(panel, "合拢楼层", ref y, () =>
            {
                _separator.Collapse();
                SetHint("合拢：各楼层平滑回到原位，厂房恢复完整。");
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
