using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// How the doll looks and behaves between moves: swaps poses, lets the player catch it
// creeping, and drops it to the floor when it goes past the edge of a table.
// The movement itself stays in CursedDollController.
[RequireComponent(typeof(CursedDollController))]
public class DollMotion : MonoBehaviour
{
    [SerializeField] private GameObject sittingModel;
    [SerializeField] private GameObject crawlingModel;
    [SerializeField] private GameObject walkingModel;

    // How many moves the doll crawls before it gets up and walks.
    [SerializeField] private int crawlMoves = 2;

    // How long the player sees it moving after looking back at it.
    [SerializeField] private float creepSeconds = 0.9f;

    // How long the player must have seen the fallen doll before it can move again.
    [SerializeField] private float lieSeconds = 1.5f;

    // On its side, with the face tipped up towards the player.
    private static readonly Quaternion LyingRotation = Quaternion.Euler(-25f, 0f, 90f);

    private CursedDollController controller;
    private ARPlaneManager planes;
    private Camera player;
    private Transform model;
    private Vector3 lastPosition;
    private Vector3 trail;          // from where the doll is now back to where the player last saw it
    private Vector3 lyingPosition;
    private float creepTime;
    private float fallTime;
    private float fallHeight;
    private float seenLying;
    private float nextTwitch;
    private bool falling;
    private bool lying;
    private int moves;

    private void Start()
    {
        controller = GetComponent<CursedDollController>();
        planes = FindFirstObjectByType<ARPlaneManager>();
        player = controller.playerCamera != null ? controller.playerCamera : Camera.main;
        lastPosition = transform.position;
        Show(sittingModel);
        controller.onDollMoved.AddListener(OnMoved);
    }

    // The controller has just jumped the doll closer while the player was looking away.
    private void OnMoved()
    {
        if (lying)
        {
            lying = false;
            moves = 0;
        }

        trail += lastPosition - transform.position;
        lastPosition = transform.position;
        creepTime = 0f;
        moves++;
        Show(moves <= crawlMoves ? crawlingModel : walkingModel);
    }

    private void Show(GameObject pose)
    {
        sittingModel.SetActive(pose == sittingModel);
        crawlingModel.SetActive(pose == crawlingModel);
        walkingModel.SetActive(pose == walkingModel);
        model = pose.transform;
    }

    private void LateUpdate()
    {
        if (player == null || model == null) return;

        if (falling) Fall();
        else if (lying) Lie();
        else if (trail != Vector3.zero) Creep();
        else Idle();
    }

    // Wait at the old spot until the player sees it, then scuttle to the new one.
    private void Creep()
    {
        if (creepTime > 0f || IsSeen(transform.position + trail)) creepTime += Time.deltaTime;

        float t = Mathf.Clamp01(creepTime / creepSeconds);
        Vector3 offset = trail * (1f - t);

        // Over the edge of the table: fall from here.
        if (creepTime > 0f && !HasSurface(transform.position + offset) && StartFall(transform.position + offset))
            return;

        float step = Mathf.Sin(t * Mathf.PI * 6f);
        Pose(offset + Vector3.up * (Mathf.Abs(step) * 0.015f), Quaternion.Euler(0f, 0f, step * 8f));
        if (t >= 1f) trail = Vector3.zero;
    }

    // Barely moving: a slow sway, and a sudden twitch every few seconds.
    private void Idle()
    {
        float roll = 0f;
        if (controller.isActive)
        {
            roll = Mathf.Sin(Time.time * 1.3f) * 1.2f;
            if (Time.time > nextTwitch) roll += Mathf.Sin(Time.time * 60f) * 5f;
            if (Time.time > nextTwitch + 0.2f) nextTwitch = Time.time + Random.Range(2f, 5f);
        }
        Pose(Vector3.zero, Quaternion.Euler(0f, 0f, roll));
    }

    private bool StartFall(Vector3 from)
    {
        if (!FindFloorBelow(from, out float floor)) return false;

        transform.position = new Vector3(from.x, floor, from.z);
        lastPosition = transform.position;
        trail = Vector3.zero;
        fallHeight = from.y - floor;
        fallTime = 0f;
        falling = true;
        Show(walkingModel);

        // ActivateDoll tells the controller the new floor height. Then hold it still.
        if (controller.isActive) controller.ActivateDoll();
        controller.enabled = false;

        Pose(Vector3.up * fallHeight, Quaternion.identity);
        return true;
    }

    private void Fall()
    {
        fallTime += Time.deltaTime;
        float height = fallHeight - 4.9f * fallTime * fallTime;
        if (height > 0f)
        {
            Pose(Vector3.up * height, Quaternion.Slerp(Quaternion.identity, LyingRotation, 1f - height / fallHeight));
            return;
        }

        falling = false;
        lying = true;
        seenLying = 0f;

        // Turn the doll on its side, then rest it on the floor, centred on its spot.
        Pose(Vector3.zero, LyingRotation);
        Renderer[] parts = model.GetComponentsInChildren<Renderer>();
        Bounds bounds = parts[0].bounds;
        foreach (Renderer part in parts) bounds.Encapsulate(part.bounds);
        Vector3 spot = transform.position;
        lyingPosition = new Vector3(spot.x - bounds.center.x, spot.y - bounds.min.y, spot.z - bounds.center.z);
        Pose(lyingPosition, LyingRotation);
    }

    // Completely still, staring. It can only move again after the player has had a look.
    private void Lie()
    {
        Pose(lyingPosition, LyingRotation);
        if (controller.enabled) return;

        if (IsSeen(transform.position)) seenLying += Time.deltaTime;
        if (seenLying >= lieSeconds) controller.enabled = true;
    }

    private void Pose(Vector3 worldOffset, Quaternion rotation)
    {
        model.localPosition = transform.InverseTransformVector(worldOffset);
        model.localRotation = rotation;
    }

    private bool IsSeen(Vector3 feet)
    {
        Vector3 point = player.WorldToViewportPoint(feet + controller.lookTargetOffset);
        return point.z > 0f && point.x > 0f && point.x < 1f && point.y > 0f && point.y < 1f;
    }

    // Is there a detected table or floor right under this point?
    private bool HasSurface(Vector3 point)
    {
        if (planes == null) return true;

        foreach (ARPlane plane in planes.trackables)
        {
            if (IsFlat(plane) && Mathf.Abs(plane.transform.position.y - point.y) < 0.1f && Covers(plane, point))
                return true;
        }
        return false;
    }

    // The highest surface under the point, or the lowest one found if none covers it.
    private bool FindFloorBelow(Vector3 point, out float height)
    {
        float under = float.NegativeInfinity;
        float lowest = float.PositiveInfinity;
        foreach (ARPlane plane in planes.trackables)
        {
            float y = plane.transform.position.y;
            if (!IsFlat(plane) || y > point.y - 0.1f) continue;

            lowest = Mathf.Min(lowest, y);
            if (Covers(plane, point)) under = Mathf.Max(under, y);
        }

        height = float.IsNegativeInfinity(under) ? lowest : under;
        return !float.IsPositiveInfinity(height);
    }

    private static bool IsFlat(ARPlane plane)
    {
        return plane.alignment == PlaneAlignment.HorizontalUp && plane.subsumedBy == null;
    }

    // Is the point inside the plane's outline, or within a few centimetres of it?
    private static bool Covers(ARPlane plane, Vector3 point)
    {
        Vector3 local = plane.transform.InverseTransformPoint(point);
        var p = new Vector2(local.x, local.z);
        var outline = plane.boundary;
        bool inside = false;

        for (int i = 0, j = outline.Length - 1; i < outline.Length; j = i++)
        {
            Vector2 a = outline[i];
            Vector2 b = outline[j];
            float along = Mathf.Clamp01(Vector2.Dot(p - a, b - a) / Mathf.Max((b - a).sqrMagnitude, 0.0001f));
            if (Vector2.Distance(p, a + (b - a) * along) < 0.05f) return true;
            if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x)
                inside = !inside;
        }
        return inside;
    }
}
