using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NonsensicalKit.VisualMotion.Demo
{
    /// <summary>
    /// 示例用自由镜头：拖动旋转，中键平移，滚轮缩放，WASD 平移。
    /// 只在用户操作时写入相机，避免盖掉镜头过渡和避障。
    /// </summary>
    [DefaultExecutionOrder(50)]
    public class DemoOrbitCamera : MonoBehaviour
    {
        public Transform TargetCamera;
        public bool AllowLeftDrag = true;
        public Action UserTookControl;

        private Vector3 _pivot;
        private float _yaw;
        private float _pitch = 28f;
        private float _distance = 16f;
        private bool _orbiting;
        private bool _panning;
        private bool _leftPending;
        private Vector3 _pressMouse;
        private Vector3 _lastMouse;

        public void Bind(Transform cameraTransform, bool allowLeftDrag, Action userTookControl)
        {
            TargetCamera = cameraTransform;
            AllowLeftDrag = allowLeftDrag;
            UserTookControl = userTookControl;
        }

        private void Update()
        {
            if (TargetCamera == null) return;

            bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

            if (Input.GetMouseButtonDown(1) && !overUi)
                BeginOrbit();
            if (Input.GetMouseButtonDown(2) && !overUi)
                BeginPan();
            if (AllowLeftDrag && Input.GetMouseButtonDown(0) && !overUi)
            {
                _leftPending = true;
                _pressMouse = Input.mousePosition;
                _lastMouse = _pressMouse;
            }

            if (_leftPending && Input.GetMouseButton(0))
            {
                if ((Input.mousePosition - _pressMouse).sqrMagnitude > 36f)
                {
                    _leftPending = false;
                    BeginOrbit();
                }
            }

            if (Input.GetMouseButtonUp(0)) _leftPending = false;
            if (Input.GetMouseButtonUp(1)) _orbiting = false;
            if (Input.GetMouseButtonUp(2)) _panning = false;
            if (AllowLeftDrag && Input.GetMouseButtonUp(0)) _orbiting = false;

            bool changed = false;
            if (_orbiting && (Input.GetMouseButton(1) || (AllowLeftDrag && Input.GetMouseButton(0))))
            {
                Vector3 delta = Input.mousePosition - _lastMouse;
                _lastMouse = Input.mousePosition;
                _yaw += delta.x * 0.25f;
                _pitch = Mathf.Clamp(_pitch - delta.y * 0.2f, 5f, 85f);
                changed = true;
            }

            if (_panning && Input.GetMouseButton(2))
            {
                Vector3 delta = Input.mousePosition - _lastMouse;
                _lastMouse = Input.mousePosition;
                float scale = Mathf.Max(0.01f, _distance) * 0.0016f;
                _pivot -= TargetCamera.right * delta.x * scale;
                _pivot -= TargetCamera.up * delta.y * scale;
                changed = true;
            }

            float scroll = Input.mouseScrollDelta.y;
            if (!overUi && Mathf.Abs(scroll) > 0.01f)
            {
                if (!_orbiting && !_panning) CaptureFromCamera();
                UserTookControl?.Invoke();
                _distance = Mathf.Clamp(_distance - scroll * Mathf.Max(0.8f, _distance * 0.12f), 1.2f, 60f);
                changed = true;
            }

            Vector3 move = Vector3.zero;
            Vector3 flatForward = TargetCamera.forward;
            flatForward.y = 0f;
            if (flatForward.sqrMagnitude < 0.001f) flatForward = Vector3.forward;
            flatForward.Normalize();
            Vector3 flatRight = TargetCamera.right;
            flatRight.y = 0f;
            if (flatRight.sqrMagnitude < 0.001f) flatRight = Vector3.right;
            flatRight.Normalize();
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) move += flatForward;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) move -= flatForward;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move += flatRight;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move -= flatRight;
            if (Input.GetKey(KeyCode.E)) move += Vector3.up;
            if (Input.GetKey(KeyCode.Q)) move -= Vector3.up;
            if (move.sqrMagnitude > 0.001f)
            {
                if (!_orbiting && !_panning) CaptureFromCamera();
                UserTookControl?.Invoke();
                float speed = Mathf.Max(4f, _distance * 0.8f);
                _pivot += move.normalized * speed * Time.deltaTime;
                changed = true;
            }

            if (changed) ApplyOrbit();
        }

        private void BeginOrbit()
        {
            CaptureFromCamera();
            _orbiting = true;
            _panning = false;
            _lastMouse = Input.mousePosition;
            UserTookControl?.Invoke();
        }

        private void BeginPan()
        {
            CaptureFromCamera();
            _panning = true;
            _orbiting = false;
            _lastMouse = Input.mousePosition;
            UserTookControl?.Invoke();
        }

        private void CaptureFromCamera()
        {
            var plane = new Plane(Vector3.up, new Vector3(0f, 1f, 0f));
            var ray = new Ray(TargetCamera.position, TargetCamera.forward);
            if (plane.Raycast(ray, out float enter) && enter > 0.8f && enter < 80f)
                _pivot = ray.GetPoint(enter);
            else
                _pivot = TargetCamera.position + TargetCamera.forward * 12f;

            Vector3 offset = TargetCamera.position - _pivot;
            _distance = Mathf.Clamp(offset.magnitude, 1.2f, 60f);
            if (_distance < 0.01f) _distance = 12f;
            _yaw = Mathf.Atan2(-offset.x, -offset.z) * Mathf.Rad2Deg;
            _pitch = Mathf.Asin(Mathf.Clamp(offset.y / _distance, -1f, 1f)) * Mathf.Rad2Deg;
            _pitch = Mathf.Clamp(_pitch, 5f, 85f);
        }

        private void ApplyOrbit()
        {
            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            TargetCamera.position = _pivot + rot * new Vector3(0f, 0f, -_distance);
            Vector3 look = _pivot - TargetCamera.position;
            if (look.sqrMagnitude > 0.0001f)
                TargetCamera.rotation = Quaternion.LookRotation(look, Vector3.up);
        }
    }
}
