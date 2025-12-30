using UnityEngine;

public class SmoothCameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Offset")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Smoothing")]
    [Tooltip("Plus la valeur est grande, plus la caméra est réactive")]
    [SerializeField] private float smoothSpeed = 8f;

    [Header("Dead Zone (optional)")]
    [Tooltip("Zone dans laquelle la caméra ne bouge pas")]
    [SerializeField] private Vector2 deadZoneSize = Vector2.zero;

    [Header("Limits (optional)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds;

    private Vector3 velocity = Vector3.zero;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPos = target.position + offset;

        // Dead zone
        if (deadZoneSize != Vector2.zero)
        {
            Vector3 delta = targetPos - transform.position;

            if (Mathf.Abs(delta.x) < deadZoneSize.x / 2f)
                targetPos.x = transform.position.x;

            if (Mathf.Abs(delta.y) < deadZoneSize.y / 2f)
                targetPos.y = transform.position.y;
        }

        // Smooth follow
        Vector3 smoothPos = Vector3.SmoothDamp(
            transform.position,
            targetPos,
            ref velocity,
            1f / Mathf.Max(0.01f, smoothSpeed)
        );

        // Clamp camera inside bounds
        if (useBounds)
        {
            smoothPos.x = Mathf.Clamp(smoothPos.x, minBounds.x, maxBounds.x);
            smoothPos.y = Mathf.Clamp(smoothPos.y, minBounds.y, maxBounds.y);
            smoothPos.z = offset.z;
        }

        transform.position = smoothPos;
    }

    // Auto-assign si oublié
    private void Reset()
    {
        if (Camera.main != null)
            transform.position = Camera.main.transform.position;
    }
}
