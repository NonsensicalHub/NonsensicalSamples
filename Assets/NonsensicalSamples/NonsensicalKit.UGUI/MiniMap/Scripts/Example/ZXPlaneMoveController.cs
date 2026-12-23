using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// WASD 在 ZX 平面上移动物体；鼠标左键点击 ZX 平面后，物体移动到点击位置。
/// W/S 沿世界 Z 轴，A/D 沿世界 X 轴，高度 Y 保持不变。
/// 点击位置用平面求交，不再做 Physics.RaycastAll，避免点击时分配数组和遍历碰撞体。
/// </summary>
public class ZXPlaneMoveController : MonoBehaviour
{
    [SerializeField] private Transform m_target;
    [SerializeField] private Camera m_camera;
    [SerializeField] private float m_moveSpeed = 5f;
    [SerializeField] private float m_arriveDistance = 0.05f;
    [SerializeField] private bool m_ignoreClickOverUI = true;

    private Transform _target;
    private Camera _camera;
    private bool _hasClickTarget;
    private Vector3 _clickTarget;
    private float _arriveDistanceSqr;

    private void Awake()
    {
        _target = m_target != null ? m_target : transform;
        _camera = m_camera != null ? m_camera : Camera.main;
        _arriveDistanceSqr = m_arriveDistance * m_arriveDistance;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleMouseClick();
        }

        float x = 0f;
        float z = 0f;
        if (Input.GetKey(KeyCode.A)) x -= 1f;
        if (Input.GetKey(KeyCode.D)) x += 1f;
        if (Input.GetKey(KeyCode.S)) z -= 1f;
        if (Input.GetKey(KeyCode.W)) z += 1f;

        if (x != 0f || z != 0f)
        {
            _hasClickTarget = false;
            Vector3 direction = new Vector3(x, 0f, z);
            if (x != 0f && z != 0f)
            {
                direction.Normalize();
            }

            _target.position += direction * (m_moveSpeed * Time.deltaTime);
            return;
        }

        if (!_hasClickTarget)
        {
            return;
        }

        Vector3 current = _target.position;
        float dx = _clickTarget.x - current.x;
        float dz = _clickTarget.z - current.z;
        float distanceSqr = dx * dx + dz * dz;
        if (distanceSqr <= _arriveDistanceSqr)
        {
            _target.position = new Vector3(_clickTarget.x, current.y, _clickTarget.z);
            _hasClickTarget = false;
            return;
        }

        float step = m_moveSpeed * Time.deltaTime;
        float distance = Mathf.Sqrt(distanceSqr);
        if (step >= distance)
        {
            _target.position = new Vector3(_clickTarget.x, current.y, _clickTarget.z);
            _hasClickTarget = false;
            return;
        }

        float scale = step / distance;
        _target.position = new Vector3(current.x + dx * scale, current.y, current.z + dz * scale);
    }

    private void HandleMouseClick()
    {
        if (m_ignoreClickOverUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (_camera == null)
        {
            _camera = m_camera != null ? m_camera : Camera.main;
            if (_camera == null)
            {
                return;
            }
        }

        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, new Vector3(0f, _target.position.y, 0f));
        if (!plane.Raycast(ray, out float enter))
        {
            return;
        }

        Vector3 point = ray.GetPoint(enter);
        _clickTarget = new Vector3(point.x, _target.position.y, point.z);
        _hasClickTarget = true;
    }
}