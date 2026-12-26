using UnityEngine;
using UnityEngine.Events;

public class CursedDollController : MonoBehaviour
{
    [Header("Camera Reference")]
    [Tooltip("Leave empty to automatically use Camera.main (works with AR Camera).")]
    public Camera playerCamera;

    [Header("Look-Away Detection")]
    [Tooltip("Offset from the doll's feet to its chest/head for visibility checks.")]
    public Vector3 lookTargetOffset = new Vector3(0f, 0.4f, 0f);
    [Range(0f, 0.2f)] public float viewportMargin = 0.05f;
    public float lookAwayDelay = 1.2f;     // Seconds looking away before doll moves
    public float moveCooldown = 2.0f;      // Pause between consecutive moves

    [Header("Doll Movement")]
    public float stepDistance = 0.5f;      // Meters closer per move
    public float maxSideOffset = 0.35f;    // Slight sideways shift for eeriness
    public float catchDistance = 0.75f;    // Distance that triggers jump scare
    public bool isActive = true;           // Set false if B activates after AR placement

    [Header("Teammate Hooks (Wire in Inspector)")]
    public UnityEvent onDollMoved;         // D: attach creepy footstep/whisper audio
    public UnityEvent onDollReachedPlayer; // D: attach jump scare | C: show Lose screen

    private float lookAwayTimer = 0f;
    private float cooldownTimer = 0f;
    private bool hasCaughtPlayer = false;
    private float floorY;

    void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        floorY = transform.position.y;
        FacePlayer();
    }

    void Update()
    {
        if (!isActive || hasCaughtPlayer || playerCamera == null) return;

        if (GetFlatDistanceToPlayer() <= catchDistance)
        {
            TriggerCatch();
            return;
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (IsDollVisible())
        {
            // Doll freezes completely while the player looks at it
            lookAwayTimer = 0f;
        }
        else if (cooldownTimer <= 0f)
        {
            lookAwayTimer += Time.deltaTime;
            if (lookAwayTimer >= lookAwayDelay)
            {
                MoveCloserToPlayer();
                lookAwayTimer = 0f;
                cooldownTimer = moveCooldown;
            }
        }
    }

    private bool IsDollVisible()
    {
        Vector3 checkPoint = transform.position + lookTargetOffset;
        Vector3 vp = playerCamera.WorldToViewportPoint(checkPoint);

        bool inFront = vp.z > 0f;
        bool inHorizontal = vp.x >= -viewportMargin && vp.x <= 1f + viewportMargin;
        bool inVertical = vp.y >= -viewportMargin && vp.y <= 1f + viewportMargin;

        return inFront && inHorizontal && inVertical;
    }

    private void MoveCloserToPlayer()
    {
        Vector3 toPlayer = playerCamera.transform.position - transform.position;
        toPlayer.y = 0f;

        float currentDist = toPlayer.magnitude;
        if (currentDist <= catchDistance)
        {
            TriggerCatch();
            return;
        }

        Vector3 forwardDir = toPlayer.normalized;
        Vector3 rightDir = Vector3.Cross(Vector3.up, forwardDir).normalized;

        Vector3 nextPos = transform.position + forwardDir * stepDistance;

        // Add subtle sideways shift so it changes position while closing in
        if (currentDist - stepDistance > catchDistance)
        {
            nextPos += rightDir * Random.Range(-maxSideOffset, maxSideOffset);
        }

        nextPos.y = floorY; // Stay locked to the AR floor height
        transform.position = nextPos;
        FacePlayer();

        onDollMoved?.Invoke();

        if (GetFlatDistanceToPlayer() <= catchDistance)
        {
            TriggerCatch();
        }
    }

    private void FacePlayer()
    {
        if (playerCamera == null) return;
        Vector3 lookDir = playerCamera.transform.position - transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(lookDir);
        }
    }

    private float GetFlatDistanceToPlayer()
    {
        Vector3 flatDiff = playerCamera.transform.position - transform.position;
        flatDiff.y = 0f;
        return flatDiff.magnitude;
    }

    // Rubric collision check (add a Trigger Collider on the doll & tag camera as MainCamera)
    private void OnTriggerEnter(Collider other)
    {
        if (!isActive || hasCaughtPlayer) return;

        if (other.CompareTag("MainCamera") || other.CompareTag("Player"))
        {
            TriggerCatch();
        }
    }

    private void TriggerCatch()
    {
        hasCaughtPlayer = true;
        isActive = false;
        Debug.Log("Doll reached the player! Triggering jump scare.");
        onDollReachedPlayer?.Invoke();
    }

    // --- Public methods for teammates to call ---

    // Call from Task B right after placing the doll on the scanned AR floor
    public void ActivateDoll()
    {
        floorY = transform.position.y;
        hasCaughtPlayer = false;
        isActive = true;
        lookAwayTimer = 0f;
        cooldownTimer = 0f;
        FacePlayer();
    }

    // Call from Task C when all 3 ritual items are placed (Win state)
    public void StopDoll()
    {
        isActive = false;
    }
}