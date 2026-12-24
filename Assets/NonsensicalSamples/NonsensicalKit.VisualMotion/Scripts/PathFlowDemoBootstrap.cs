using NonsensicalKit.VisualMotion.Camera;
using UnityEngine;
#if TEXTMESHPRO_PRESENT
using TMPro;
#endif

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 路径流向示例。
    /// </summary>
    public class PathFlowDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private Transform _cameraRig;
        private PathFlowVisualizer _flow;
        private PathFlowVisualizer _flowB;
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
            _cameraRig = DemoUiUtil.EnsureCamera(new Vector3(0f, 14f, -4f), new Vector3(55f, 0f, 0f));
#if TEXTMESHPRO_PRESENT
            _font = DemoUiUtil.LoadChineseFont();
#endif
            var world = new GameObject("World").transform;
            DemoUiUtil.CreateFloor(world, 40f);

            // 站点方块
            Vector3[] stations =
            {
                new Vector3(-8f, 0.4f, -2f),
                new Vector3(-4f, 0.4f, 1f),
                new Vector3(0f, 0.4f, 0f),
                new Vector3(4f, 0.4f, 2f),
                new Vector3(8f, 0.4f, -1f),
            };
            for (int i = 0; i < stations.Length; i++)
            {
                DemoUiUtil.CreateDevice("站点" + (i + 1), stations[i], new Vector3(1.2f, 0.8f, 1.2f),
                    new Color(0.4f, 0.45f, 0.5f), world);
            }

            var pathGo = new GameObject("MainPath");
            pathGo.transform.SetParent(world, false);
            _flow = pathGo.AddComponent<PathFlowVisualizer>();
            _flow.SetPoints(new[]
            {
                new Vector3(-8f, 0.12f, -2f),
                new Vector3(-4f, 0.12f, 1f),
                new Vector3(0f, 0.12f, 0f),
                new Vector3(4f, 0.12f, 2f),
                new Vector3(8f, 0.12f, -1f),
            });

            var pathB = new GameObject("BranchPath");
            pathB.transform.SetParent(world, false);
            _flowB = pathB.AddComponent<PathFlowVisualizer>();
            _flowB.SetPoints(new[]
            {
                new Vector3(0f, 0.12f, 0f),
                new Vector3(1.5f, 0.12f, -3f),
                new Vector3(5f, 0.12f, -4.5f),
            });
            _flowB.FlowColor = new Color(1f, 0.75f, 0.3f, 1f);
            _flowB.Speed = 0.4f;

            var freeCam = gameObject.AddComponent<DemoOrbitCamera>();
            freeCam.Bind(_cameraRig, true, null);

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
            var title = DemoUiUtil.CreateLabel(panel, "路径流向", 22f, TextAlignmentOptions.Top, _font, Color.white);
            var tr = title.rectTransform;
            tr.anchorMin = new Vector2(0f, 1f);
            tr.anchorMax = new Vector2(1f, 1f);
            tr.pivot = new Vector2(0.5f, 1f);
            tr.sizeDelta = new Vector2(-20f, 36f);
            tr.anchoredPosition = new Vector2(0f, -12f);

            _hint = DemoUiUtil.CreateLabel(panel,
                "物流主线与支线上的高亮段沿路径移动，表示物料方向。拖动旋转镜头，中键平移，滚轮缩放，WASD 移动。",
                14f, TextAlignmentOptions.TopLeft, _font, new Color(0.8f, 0.85f, 0.9f));
            var hr = _hint.rectTransform;
            hr.anchorMin = new Vector2(0f, 1f);
            hr.anchorMax = new Vector2(1f, 1f);
            hr.pivot = new Vector2(0.5f, 1f);
            hr.sizeDelta = new Vector2(-24f, 100f);
            hr.anchoredPosition = new Vector2(0f, -52f);

            float y = -170f;
            DemoUiUtil.AddSidebarButton(panel, "流动：暂停/继续", ref y, () =>
            {
                bool next = !(_flow != null && _flow.Playing);
                if (_flow != null) _flow.Playing = next;
                if (_flowB != null) _flowB.Playing = next;
            }, _font, new Color(0.2f, 0.4f, 0.55f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "流动：加速", ref y, () =>
            {
                if (_flow != null) _flow.Speed = Mathf.Min(2f, _flow.Speed + 0.2f);
                if (_flowB != null) _flowB.Speed = Mathf.Min(2f, _flowB.Speed + 0.2f);
            }, _font, new Color(0.25f, 0.32f, 0.4f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "流动：复位", ref y, () =>
            {
                _flow?.ResetFlow();
                _flowB?.ResetFlow();
            }, _font, new Color(0.25f, 0.32f, 0.4f), Color.white);
#endif
        }
    }
}
