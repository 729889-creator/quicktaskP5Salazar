using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target & Offsets")]
    [SerializeField] private Transform target; // Drag your Ball GameObject here
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f);

    [Header("Movement Smoothing")]
    [SerializeField] private float smoothSpeed = 0.125f;

    private void LateUpdate()
    {
        if (target == null) return;

        // Calculate position without matching the ball's rotation (prevents dizzy camera roll)
        Vector3 desiredPosition = target.position + offset;

        // Smoothly interpolate between current position and desired position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // Keep looking at the ball
        transform.LookAt(target.position);
    }
}