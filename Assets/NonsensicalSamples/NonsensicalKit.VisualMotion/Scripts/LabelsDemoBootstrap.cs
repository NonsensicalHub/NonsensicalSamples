using System.Collections.Generic;
using NonsensicalKit.VisualMotion.UI;
using UnityEngine;
using UnityEngine.UI;
#if TEXTMESHPRO_PRESENT
using TMPro;
#endif

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 标注引线 + 标签避让示例。
    /// </summary>
    public class LabelsDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private bool m_buildOnAwake = true;

        private Transform _cameraRig;
        private readonly List<Transform> _devices = new List<Transform>();
        private LabelAvoidanceController _avoidance;
        private bool _avoidanceOn = true;
        private readonly Vector3 _pivot = new Vector3(0f, 1f, 1f);
        private float _yaw;
        private float _pitch = 28f;
        private float _distance = 18f;
        private bool _dragging;
        private bool _autoOrbit;
        private Vector3 _lastMouse;
        private bool _hasGoal;
        private float _goalYaw;
        private float _goalPitch;
        private float _goalDistance;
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
            _cameraRig = DemoUiUtil.EnsureCamera(new Vector3(0f, 9f, -16f), new Vector3(28f, 0f, 0f));
#if TEXTMESHPRO_PRESENT
            _font = DemoUiUtil.LoadChineseFont();
#endif
            var world = new GameObject("World").transform;
            DemoUiUtil.CreateFloor(world);

            // 故意挤在一起，方便看出避让。
            Vector3[] positions =
            {
                new Vector3(-1.2f, 0.75f, 0f),
                new Vector3(-0.2f, 0.75f, 0.4f),
                new Vector3(0.8f, 0.75f, -0.2f),
                new Vector3(2.2f, 0.9f, 1.5f),
                new Vector3(-3f, 0.9f, 2f),
                new Vector3(0f, 1.1f, 4.5f),
            };
            string[] names = { "包装机 A", "包装机 B", "贴标机", "输送段", "暂存位", "远端设备" };
            Color[] colors =
            {
                new Color(0.35f, 0.55f, 0.85f),
                new Color(0.4f, 0.7f, 0.55f),
                new Color(0.85f, 0.65f, 0.35f),
                new Color(0.55f, 0.45f, 0.75f),
                new Color(0.7f, 0.4f, 0.45f),
                new Color(0.45f, 0.6f, 0.65f),
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var device = DemoUiUtil.CreateDevice(names[i], positions[i], new Vector3(1.2f, 1.5f, 1.2f), colors[i], world);
                _devices.Add(device.transform);
            }

            // 远处挡板，用来演示遮挡淡出。
            var wall = DemoUiUtil.CreateDevice("遮挡墙", new Vector3(0f, 1.5f, 3.2f), new Vector3(4f, 3f, 0.3f),
                new Color(0.25f, 0.27f, 0.3f), world);

            BuildUi();
            CaptureOrbitFromCamera();
            ApplyOrbit();
        }

        private void Update()
        {
            if (_cameraRig == null) return;

            bool overUi = UnityEngine.EventSystems.EventSystem.current != null &&
                          UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();

            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
            {
                if (!overUi)
                {
                    _dragging = true;
                    _lastMouse = Input.mousePosition;
                    _hasGoal = false;
                    _autoOrbit = false;
                }
            }

            if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2))
                _dragging = false;

            if (_dragging && (Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2)))
            {
                Vector3 mouse = Input.mousePosition;
                Vector3 delta = mouse - _lastMouse;
                _lastMouse = mouse;
                _yaw += delta.x * 0.25f;
                _pitch = Mathf.Clamp(_pitch - delta.y * 0.2f, 8f, 80f);
            }

            float scroll = Input.mouseScrollDelta.y;
            if (!overUi && Mathf.Abs(scroll) > 0.01f)
            {
                _distance = Mathf.Clamp(_distance - scroll * 1.4f, 4f, 36f);
                _hasGoal = false;
            }

            if (_hasGoal)
            {
                float t = 1f - Mathf.Exp(-6f * Time.deltaTime);
                _yaw = Mathf.LerpAngle(_yaw, _goalYaw, t);
                _pitch = Mathf.Lerp(_pitch, _goalPitch, t);
                _distance = Mathf.Lerp(_distance, _goalDistance, t);
                if (Mathf.Abs(Mathf.DeltaAngle(_yaw, _goalYaw)) < 0.2f &&
                    Mathf.Abs(_pitch - _goalPitch) < 0.2f &&
                    Mathf.Abs(_distance - _goalDistance) < 0.05f)
                {
                    _yaw = _goalYaw;
                    _pitch = _goalPitch;
                    _distance = _goalDistance;
                    _hasGoal = false;
                }
            }
            else if (_autoOrbit && !_dragging)
            {
                _yaw += 18f * Time.deltaTime;
            }

            ApplyOrbit();
        }

        private void CaptureOrbitFromCamera()
        {
            Vector3 offset = _cameraRig.position - _pivot;
            _distance = Mathf.Max(4f, offset.magnitude);
            _yaw = Mathf.Atan2(-offset.x, -offset.z) * Mathf.Rad2Deg;
            _pitch = Mathf.Asin(Mathf.Clamp(offset.y / _distance, -1f, 1f)) * Mathf.Rad2Deg;
            _pitch = Mathf.Clamp(_pitch, 8f, 80f);
        }

        private void ApplyOrbit()
        {
            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            _cameraRig.position = _pivot + rot * new Vector3(0f, 0f, -_distance);
            _cameraRig.rotation = Quaternion.LookRotation(_pivot - _cameraRig.position, Vector3.up);
        }

        private void BuildUi()
        {
            var canvas = DemoUiUtil.CreateCanvas("LabelsDemoCanvas");
            var panel = DemoUiUtil.CreatePanel(canvas.transform, "Sidebar",
                new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(16f, 16f), new Vector2(300f, -16f),
                new Color(0.08f, 0.09f, 0.12f, 0.88f));

#if TEXTMESHPRO_PRESENT
            var title = DemoUiUtil.CreateLabel(panel, "标注与标签", 22f, TextAlignmentOptions.Top,
                _font, Color.white);
            var titleRt = title.rectTransform;
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(1f, 1f);
            titleRt.pivot = new Vector2(0.5f, 1f);
            titleRt.sizeDelta = new Vector2(-20f, 40f);
            titleRt.anchoredPosition = new Vector2(0f, -12f);

            _hint = DemoUiUtil.CreateLabel(panel,
                "按住鼠标拖动可旋转镜头，滚轮缩放。镜头一动，标签会跟着设备投影移动，挤在一起时被推开。也可点“自动环绕”看连续避让。",
                14f, TextAlignmentOptions.TopLeft, _font, new Color(0.8f, 0.85f, 0.9f));
            var hintRt = _hint.rectTransform;
            hintRt.anchorMin = new Vector2(0f, 1f);
            hintRt.anchorMax = new Vector2(1f, 1f);
            hintRt.pivot = new Vector2(0.5f, 1f);
            hintRt.sizeDelta = new Vector2(-24f, 120f);
            hintRt.anchoredPosition = new Vector2(0f, -56f);
#endif

            float y = -190f;
#if TEXTMESHPRO_PRESENT
            DemoUiUtil.AddSidebarButton(panel, "避让：开/关", ref y, ToggleAvoidance, _font,
                new Color(0.2f, 0.35f, 0.55f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "相机：靠近一簇", ref y, () => MoveCam(new Vector3(0f, 5f, -6f)), _font,
                new Color(0.25f, 0.32f, 0.4f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "相机：拉远总览", ref y, () => MoveCam(new Vector3(0f, 12f, -22f)), _font,
                new Color(0.25f, 0.32f, 0.4f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "相机：绕到墙后", ref y, () => MoveCam(new Vector3(0f, 6f, 8f)), _font,
                new Color(0.25f, 0.32f, 0.4f), Color.white);
            DemoUiUtil.AddSidebarButton(panel, "相机：自动环绕", ref y, ToggleAutoOrbit, _font,
                new Color(0.2f, 0.42f, 0.38f), Color.white);
#else
            DemoUiUtil.AddSidebarButton(panel, "避让：开/关", ref y, ToggleAvoidance,
                new Color(0.2f, 0.35f, 0.55f), Color.white);
#endif

            var labelsRoot = new GameObject("Labels", typeof(RectTransform)).GetComponent<RectTransform>();
            labelsRoot.SetParent(canvas.transform, false);
            labelsRoot.anchorMin = Vector2.zero;
            labelsRoot.anchorMax = Vector2.one;
            labelsRoot.offsetMin = Vector2.zero;
            labelsRoot.offsetMax = Vector2.zero;

            _avoidance = canvas.gameObject.AddComponent<LabelAvoidanceController>();
            _avoidance.WorldCamera = _cameraRig.GetComponent<UnityEngine.Camera>();
            _avoidance.Canvas = canvas;

            var labels = new List<DeviceFloatingLabel>();
            for (int i = 0; i < _devices.Count; i++)
            {
                var device = _devices[i];
                var labelGo = new GameObject("Label_" + device.name, typeof(RectTransform), typeof(Image), typeof(CanvasGroup),
                    typeof(DeviceFloatingLabel));
                var lrt = labelGo.GetComponent<RectTransform>();
                lrt.SetParent(labelsRoot, false);
                labelGo.GetComponent<Image>().color = new Color(0.1f, 0.12f, 0.16f, 0.92f);
                var label = labelGo.GetComponent<DeviceFloatingLabel>();
                label.WorldTarget = device;
                label.WorldCamera = _cameraRig.GetComponent<UnityEngine.Camera>();
                label.WorldOffset = new Vector3(0f, 1.1f, 0f);
                label.ScreenOffset = new Vector2(56f + (i % 3) * 4f, 40f + (i % 2) * 6f);
#if TEXTMESHPRO_PRESENT
                label.SetText(device.name, _font);
#else
                label.SetText(device.name);
#endif

                var lineGo = new GameObject("Leader", typeof(RectTransform), typeof(Image), typeof(WorldAnnotationLeader));
                var lineRt = lineGo.GetComponent<RectTransform>();
                lineRt.SetParent(labelsRoot, false);
                lineGo.GetComponent<Image>().color = new Color(0.45f, 0.75f, 1f, 0.85f);
                var leader = lineGo.GetComponent<WorldAnnotationLeader>();
                leader.SetTargets(lrt, device);
                leader.WorldCamera = _cameraRig.GetComponent<UnityEngine.Camera>();
                leader.WorldOffset = new Vector3(0f, 0.2f, 0f);
                leader.LineWidth = 2.5f;
                label.Leader = leader;

                labels.Add(label);
            }

            _avoidance.SetLabels(labels);
        }

        private void ToggleAvoidance()
        {
            _avoidanceOn = !_avoidanceOn;
            if (_avoidance != null) _avoidance.AvoidanceEnabled = _avoidanceOn;
#if TEXTMESHPRO_PRESENT
            if (_hint != null)
                _hint.text = _avoidanceOn
                    ? "避让已开启：重叠标签会推开；遮挡/过远会淡出。"
                    : "避让已关闭：标签会叠在一起，方便对比。";
#endif
        }

        private void ToggleAutoOrbit()
        {
            _autoOrbit = !_autoOrbit;
            _hasGoal = false;
#if TEXTMESHPRO_PRESENT
            if (_hint != null)
                _hint.text = _autoOrbit
                    ? "自动环绕中：看标签如何随视角变化被推开、遮挡后淡出。拖动镜头会停止环绕。"
                    : "自动环绕已停止。按住鼠标拖动可旋转镜头，滚轮缩放。";
#endif
        }

        private void MoveCam(Vector3 pos)
        {
            _autoOrbit = false;
            Vector3 offset = pos - _pivot;
            _goalDistance = Mathf.Clamp(offset.magnitude, 4f, 36f);
            _goalYaw = Mathf.Atan2(-offset.x, -offset.z) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(offset.y / Mathf.Max(0.01f, offset.magnitude), -1f, 1f)) * Mathf.Rad2Deg;
            _goalPitch = Mathf.Clamp(pitch, 8f, 80f);
            _hasGoal = true;
        }
    }
}
