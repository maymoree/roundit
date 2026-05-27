using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Tooltip("Target to follow. If empty, will look for a GameObject named 'GolfBall'.")]
    public Transform target;

    [Tooltip("How smoothly the camera catches up to the target. 0 = instant.")]
    public float smoothTime = 0.15f;

    private Vector3 initialOffset;
    private Vector3 velocity;
    private bool ready;

    void Start()
    {
        if (target == null)
        {
            var go = GameObject.Find("GolfBall");
            if (go != null) target = go.transform;
        }

        if (target == null)
        {
            Debug.LogWarning("CameraFollow: no target found.");
            return;
        }

        // Preserve offset
        initialOffset = transform.position - target.position;
        ready = true;
    }

    void LateUpdate()
    {
        if (!ready) return;

        // Only follow X, keep Y and Z fixed
        float desiredX = target.position.x + initialOffset.x;

        Vector3 desired = new Vector3(
            desiredX,
            transform.position.y,   // lock Y
            transform.position.z    // lock Z
        );

        if (smoothTime <= 0f)
            transform.position = desired;
        else
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}