using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(LineRenderer))]
public class GolfBallScript : MonoBehaviour
{
    [Header("Shot Settings")]
    [Tooltip("Multiplier applied to drag distance to produce launch velocity.")]
    public float forceMultiplier = 6f;

    [Tooltip("Maximum drag distance (in world units) before the shot caps out.")]
    public float maxDragDistance = 5f;

    [Tooltip("Ball is considered at rest (and draggable) below this speed.")]
    public float restSpeedThreshold = 0.2f;

    [Tooltip("Click radius around the ball in world units.")]
    public float clickRadius = 2f;

    [Header("Friction")]
    [Tooltip("Air/rolling resistance. Higher = stops sooner.")]
    public float linearDrag = 0.8f;

    [Tooltip("Rotational resistance.")]
    public float angularDrag = 1f;

    [Tooltip("Snap velocity to zero below this speed (prevents endless tiny sliding).")]
    public float sleepSpeed = 0.15f;

    [Header("Aim Line")]
    public Color aimLineColor = new Color(1f, 1f, 1f, 0.85f);
    public float aimLineWidth = 0.15f;

    private Rigidbody2D rb;
    private Camera cam;
    private LineRenderer aimLine;
    private bool isDragging;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearDamping = linearDrag;
        rb.angularDamping = angularDrag;
        cam = Camera.main;

        aimLine = GetComponent<LineRenderer>();

        aimLine.material = new Material(Shader.Find("Sprites/Default"));
        aimLine.startColor = aimLineColor;
        aimLine.endColor = aimLineColor;
        aimLine.startWidth = aimLineWidth;
        aimLine.endWidth = aimLineWidth;
        aimLine.positionCount = 0;
        aimLine.sortingOrder = 10;
        aimLine.useWorldSpace = true;
    }

    void Update()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        if (Input.GetMouseButtonDown(0) && IsAtRest())
        {
            Vector2 mouseWorld = GetMouseWorld();
            if (Vector2.Distance(mouseWorld, transform.position) <= clickRadius)
            {
                isDragging = true;
            }
        }

        if (isDragging)
        {
            Vector2 mouseWorld = GetMouseWorld();
            // Slingshot: pull in one direction, ball flies the opposite way.
            Vector2 pull = (Vector2)transform.position - mouseWorld;
            Vector2 launch = Vector2.ClampMagnitude(pull, maxDragDistance);

            aimLine.positionCount = 2;
            aimLine.SetPosition(0, transform.position);
            aimLine.SetPosition(1, (Vector2)transform.position + launch);

            if (Input.GetMouseButtonUp(0))
            {
                rb.linearVelocity = launch * forceMultiplier;
                isDragging = false;
                aimLine.positionCount = 0;
            }
        }
    }

    bool IsAtRest()
    {
        return rb.linearVelocity.magnitude < restSpeedThreshold;
    }

    void FixedUpdate()
    {
        // Once the ball has slowed below sleepSpeed and is resting on something,
        // zero it out so it doesn't creep.
        if (rb.linearVelocity.magnitude < sleepSpeed && Mathf.Abs(rb.angularVelocity) < 10f)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    Vector2 GetMouseWorld()
    {
        Vector3 m = Input.mousePosition;
        m.z = -cam.transform.position.z;
        return cam.ScreenToWorldPoint(m);
    }
}