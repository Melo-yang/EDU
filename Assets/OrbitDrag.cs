using UnityEngine;
using UnityEngine.EventSystems;

public class OrbitDrag : MonoBehaviour
{
    public Transform target;          // 围绕的中心点（PlantCenter）
    public float distance = 3f;

    [Header("Framing (camera local offset)")]
    public Vector2 cameraOffset = Vector2.zero; // 关键：X<0 物体更靠左，Y>0 物体更靠下/上看你相机朝向
                                                 // 例：(-1.0f, 0.0f)

    [Header("Rotate")]
    public float rotateSpeed = 0.2f;
    public float minPitch = -30f;
    public float maxPitch = 70f;

    [Header("Zoom")]
    public bool enableZoom = true;
    public float zoomSpeed = 0.01f;
    public float minDistance = 1.5f;
    public float maxDistance = 6f;

    [Header("Ignore UI Drag")]
    public bool ignoreWhenOverUI = true;

    float yaw;
    float pitch;
    Camera cam;

    void Awake()
    {
        cam = GetComponentInChildren<Camera>();
        if (cam == null) cam = Camera.main;

        Vector3 e = transform.rotation.eulerAngles;
        yaw = e.y;
        pitch = e.x;
    }

    void LateUpdate()
    {
        if (target == null || cam == null) return;
        if (ignoreWhenOverUI && IsPointerOverUI()) return;

        // 旋转：单指/鼠标左键拖动
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
            {
                Vector2 d = t.deltaPosition;
                yaw += d.x * rotateSpeed;
                pitch -= d.y * rotateSpeed;
            }
        }
        else if (Input.touchCount == 0 && Input.GetMouseButton(0))
        {
            yaw += Input.GetAxis("Mouse X") * (rotateSpeed * 50f);
            pitch -= Input.GetAxis("Mouse Y") * (rotateSpeed * 50f);
        }

        // 缩放：双指捏合/滚轮
        if (enableZoom)
        {
            if (Input.touchCount == 2)
            {
                Touch t0 = Input.GetTouch(0);
                Touch t1 = Input.GetTouch(1);
                Vector2 p0Prev = t0.position - t0.deltaPosition;
                Vector2 p1Prev = t1.position - t1.deltaPosition;

                float prev = (p0Prev - p1Prev).magnitude;
                float curr = (t0.position - t1.position).magnitude;

                distance -= (curr - prev) * zoomSpeed;
                distance = Mathf.Clamp(distance, minDistance, maxDistance);
            }
            else if (Input.touchCount == 0)
            {
                float scroll = Input.mouseScrollDelta.y;
                if (Mathf.Abs(scroll) > 0.0001f)
                {
                    distance -= scroll * 0.2f;
                    distance = Mathf.Clamp(distance, minDistance, maxDistance);
                }
            }
        }

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // ✅ 关键：Pivot 永远在 target（旋转中心不变 = 物体中心）
        transform.position = target.position;
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        // ✅ 关键：只偏移相机的“本地位置”，改变构图，不改变旋转中心
        cam.transform.localPosition = new Vector3(cameraOffset.x, cameraOffset.y, -distance);
        cam.transform.localRotation = Quaternion.identity;
    }

    bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;

        if (Input.touchCount == 0)
            return EventSystem.current.IsPointerOverGameObject();

        for (int i = 0; i < Input.touchCount; i++)
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(i).fingerId))
                return true;

        return false;
    }
}