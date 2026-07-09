using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;

    public float distance = 5f;
    public float rotationSpeed = 100f;
    public float zoomSpeed = 2f;
    public float minDistance = 0.5f;

    float currentX = 0f;
    float currentY = 20f;
    Vector3 orbitPoint;
    Vector3 zoomTarget;
    bool hasZoomTarget = false;
    float lastScrollTime = 0f;
    const float scrollGestureTimeout = 0.2f;

    void Start()
    {
        orbitPoint = target != null ? target.position : Vector3.zero;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            currentX += mouseDelta.x * rotationSpeed * Time.deltaTime;
            currentY -= mouseDelta.y * rotationSpeed * Time.deltaTime;
        }

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            if (!hasZoomTarget)
            {
                Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    zoomTarget = hit.point;
                    hasZoomTarget = true;
                }
            }

            lastScrollTime = Time.time;
            distance -= scroll * zoomSpeed * 0.01f;
            distance = Mathf.Max(distance, minDistance);
        }

        if (hasZoomTarget && Time.time - lastScrollTime > scrollGestureTimeout)
            hasZoomTarget = false;
    }

    void LateUpdate()
    {
        if (hasZoomTarget)
            orbitPoint = Vector3.Lerp(orbitPoint, zoomTarget, 5f * Time.deltaTime);

        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        transform.position = orbitPoint + rotation * new Vector3(0, 0, -distance);
        transform.LookAt(orbitPoint);
    }
}
