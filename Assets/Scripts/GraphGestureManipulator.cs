using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class GraphGestureManipulator : MonoBehaviour
{
    [Header("Vitesses")]
    public float moveSpeed = 0.0015f;     // drag
    public float rotateSpeed = 0.2f;      // twist
    public float minScale = 0.10f;
    public float maxScale = 2.0f;

    [Header("Lock Y (déplacement sur plan horizontal)")]
    public bool lockY = true;

    private Camera cam;

    void OnEnable() => EnhancedTouchSupport.Enable();
    void OnDisable() => EnhancedTouchSupport.Disable();

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        var touches = Touch.activeTouches;
        if (touches.Count == 0) return;

        // Ignore si touch sur UI
        if (IsTouchOverUI(touches[0].screenPosition)) return;

        if (touches.Count == 1)
        {
            HandleDrag(touches[0]);
        }
        else if (touches.Count >= 2)
        {
            // Ignore si UI sur un des deux doigts
            if (IsTouchOverUI(touches[1].screenPosition)) return;

            HandlePinchAndRotate(touches[0], touches[1]);
        }
    }

    void HandleDrag(Touch t)
    {
        if (t.phase != UnityEngine.InputSystem.TouchPhase.Moved) return;

        Vector2 delta = t.delta;

        // Déplacement relatif à la caméra (droite/avant), plus naturel
        Vector3 right = cam.transform.right;
        Vector3 forward = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;

        Vector3 move = (right * delta.x + forward * delta.y) * moveSpeed;

        if (lockY) move.y = 0f;

        transform.position += move;
    }

    void HandlePinchAndRotate(Touch t0, Touch t1)
    {
        // Pinch
        float prevDist = (t0.screenPosition - t0.delta - (t1.screenPosition - t1.delta)).magnitude;
        float currDist = (t0.screenPosition - t1.screenPosition).magnitude;

        if (prevDist > 0.001f)
        {
            float pinch = currDist / prevDist;
            Vector3 s = transform.localScale * pinch;

            float clamped = Mathf.Clamp(s.x, minScale, maxScale);
            transform.localScale = Vector3.one * clamped;
        }

        // Rotation (twist)
        Vector2 prevDir = (t1.screenPosition - t1.delta) - (t0.screenPosition - t0.delta);
        Vector2 currDir = t1.screenPosition - t0.screenPosition;

        float angle = Vector2.SignedAngle(prevDir, currDir);
        transform.Rotate(Vector3.up, -angle * rotateSpeed, Space.World);
    }

    bool IsTouchOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = screenPosition
        };

        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        return results.Count > 0;
    }
}