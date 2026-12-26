using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Draws the ritual on the floor around the doll, one item at a time.
public class RitualCircle : MonoBehaviour
{
    private const float Radius = 0.35f;       // size of the chalk circle, in metres
    private const float DrawSeconds = 2.5f;   // how long the chalk takes to draw itself

    private readonly List<GameObject> flames = new List<GameObject>();
    private readonly List<Vector3> circlePath = new List<Vector3>();
    private readonly List<Vector3> starPath = new List<Vector3>();
    private Transform ritual;                 // holds everything drawn, apart from the doll
    private LineRenderer circle;
    private LineRenderer star;
    private Vector3 centre;
    private Vector3 front;                    // from the doll towards the player
    private Vector3 side;
    private int candles;
    private bool chalkDown;
    private bool matchDown;
    private float drawn;

    // True when the doll is down on the lowest surface found, not up on a table.
    public static bool IsOnFloor(CursedDollController doll)
    {
        ARPlaneManager planes = FindFirstObjectByType<ARPlaneManager>();
        if (planes == null) return true;

        float floor = float.PositiveInfinity;
        foreach (ARPlane plane in planes.trackables)
        {
            if (plane.alignment == PlaneAlignment.HorizontalUp)
                floor = Mathf.Min(floor, plane.transform.position.y);
        }
        return doll.transform.position.y < floor + 0.15f;
    }

    // Puts one item down. Returns true once that kind of item is complete.
    public bool Place(string itemName)
    {
        if (ritual == null) Begin();

        if (itemName == "Chalk" && !chalkDown)
        {
            chalkDown = true;
            circle = NewLine();
            star = NewLine();
        }

        // Each press sets down one candle: in front, then on the left, then on the right.
        if (itemName == "Candle" && candles < 3)
        {
            AddCandle(candles == 0 ? front : candles == 1 ? -side : side);
            candles++;
        }

        if (itemName == "Match" && !matchDown)
        {
            matchDown = true;
            AddMatch();
        }

        if (matchDown)
        {
            foreach (GameObject flame in flames) flame.SetActive(true);
        }

        return itemName != "Candle" || candles >= 3;
    }

    // Remembers where the doll is and which way it faces, and holds it there.
    private void Begin()
    {
        GetComponent<CursedDollController>().StopDoll();

        centre = transform.position + Vector3.up * 0.005f;
        front = Vector3.ProjectOnPlane(Camera.main.transform.position - transform.position, Vector3.up).normalized;
        side = Vector3.Cross(front, Vector3.up);   // the player's right
        ritual = new GameObject("Ritual").transform;

        // A circle, then a five-pointed star with one point towards the player.
        for (int i = 0; i <= 72; i++) circlePath.Add(OnRing(i * 5f));
        for (int i = 0; i < 5; i++)
        {
            Vector3 from = OnRing(i * 144f);
            Vector3 to = OnRing((i + 1) * 144f);
            for (int step = 0; step <= 20; step++) starPath.Add(Vector3.Lerp(from, to, step / 20f));
        }
    }

    private Vector3 OnRing(float degrees)
    {
        float angle = degrees * Mathf.Deg2Rad;
        return centre + (front * Mathf.Cos(angle) + side * Mathf.Sin(angle)) * Radius;
    }

    // The chalk draws the circle first and then the star.
    private void Update()
    {
        if (!chalkDown || drawn >= 1f) return;

        drawn = Mathf.Min(1f, drawn + Time.deltaTime / DrawSeconds);
        Trace(circle, circlePath, drawn * 2f);
        Trace(star, starPath, drawn * 2f - 1f);
    }

    private static void Trace(LineRenderer line, List<Vector3> path, float amount)
    {
        int count = Mathf.CeilToInt(Mathf.Clamp01(amount) * path.Count);
        line.positionCount = count;
        for (int i = 0; i < count; i++) line.SetPosition(i, path[i]);
    }

    private LineRenderer NewLine()
    {
        var holder = new GameObject("Chalk line");
        holder.transform.SetParent(ritual, false);
        holder.transform.rotation = Quaternion.Euler(90f, 0f, 0f);   // lie flat on the floor

        LineRenderer line = holder.AddComponent<LineRenderer>();
        line.alignment = LineAlignment.TransformZ;
        line.widthMultiplier = 0.014f;
        line.positionCount = 0;

        // Borrow the material of a spare shape, and colour it red.
        GameObject spare = Shape(PrimitiveType.Cube, centre, Vector3.zero, Color.red);
        line.sharedMaterial = spare.GetComponent<Renderer>().sharedMaterial;
        Destroy(spare);
        return line;
    }

    private void AddCandle(Vector3 direction)
    {
        Vector3 foot = centre + direction * Radius;
        var wax = new Color(0.9f, 0.82f, 0.66f);
        Shape(PrimitiveType.Cylinder, foot + Vector3.up * 0.05f, new Vector3(0.035f, 0.05f, 0.035f), wax);

        var orange = new Color(1f, 0.65f, 0.2f);
        GameObject flame = Shape(PrimitiveType.Sphere, foot + Vector3.up * 0.125f, new Vector3(0.018f, 0.038f, 0.018f), orange);
        Material glow = flame.GetComponent<Renderer>().sharedMaterial;
        glow.EnableKeyword("_EMISSION");
        glow.SetColor("_EmissionColor", orange * 2f);

        Light light = flame.AddComponent<Light>();
        light.color = orange;
        light.range = 0.7f;
        light.intensity = 0.6f;

        flame.SetActive(false);   // unlit until the match is placed
        flames.Add(flame);
    }

    // A dropped matchbox outside the ring: tray slid out, matches spilled from the open end.
    private void AddMatch()
    {
        // Spots are (to the player's right, towards the player), measured on a circle of radius 0.52.
        Vector3 box = Spot(0.43f, 0.62f);
        Vector3 along = Way(-0.85f, 0.527f);    // the way the tray points
        Vector3 across = Way(-0.527f, -0.85f);
        var card = new Color(0.62f, 0.45f, 0.26f);
        var dark = new Color(0.2f, 0.12f, 0.1f);

        Block(box, along, new Vector3(0.064f, 0.03f, 0.094f), card);
        Block(box - across * 0.033f, along, new Vector3(0.002f, 0.02f, 0.08f), dark);                      // striking strip
        Vector3 tray = box + along * 0.07f;
        Block(tray, along, new Vector3(0.054f, 0.004f, 0.047f), dark);
        Block(tray + across * 0.027f, along, new Vector3(0.005f, 0.02f, 0.047f), card);
        Block(tray - across * 0.027f, along, new Vector3(0.005f, 0.02f, 0.047f), card);
        Block(tray + along * 0.025f, along, new Vector3(0.059f, 0.02f, 0.005f), card);

        // Each match: right, towards the player, and the way its head points in degrees.
        float[,] matches =
        {
            { 0.325f, 0.682f, 148f }, { 0.305f, 0.700f, 172f }, { 0.278f, 0.655f, 108f },
            { 0.255f, 0.728f, 18f }, { 0.212f, 0.688f, 140f }, { 0.232f, 0.768f, 82f },
            { 0.158f, 0.734f, 205f }, { 0.345f, 0.762f, 55f }, { 0.090f, 0.795f, 8f }
        };
        for (int i = 0; i < matches.GetLength(0); i++)
        {
            float turn = matches[i, 2] * Mathf.Deg2Rad;
            Vector3 pointing = Way(Mathf.Cos(turn), Mathf.Sin(turn));
            Vector3 middle = Spot(matches[i, 0], matches[i, 1]) + Vector3.up * (0.002f + 0.0015f * (i % 3));

            GameObject stick = Shape(PrimitiveType.Cylinder, middle, new Vector3(0.0045f, 0.022f, 0.0045f),
                new Color(0.85f, 0.68f, 0.42f));
            stick.transform.rotation = Quaternion.FromToRotation(Vector3.up, pointing);
            Shape(PrimitiveType.Sphere, middle + pointing * 0.024f, Vector3.one * 0.008f, new Color(0.65f, 0.08f, 0.05f));
        }
    }

    private Vector3 Way(float right, float towards)
    {
        return side * right + front * towards;
    }

    private Vector3 Spot(float right, float towards)
    {
        return centre + Way(right, towards) * (Radius / 0.52f);
    }

    // A flat-bottomed block resting on the floor; size is (width, height, length).
    private void Block(Vector3 foot, Vector3 facing, Vector3 size, Color colour)
    {
        GameObject block = Shape(PrimitiveType.Cube, foot + Vector3.up * size.y / 2f, size, colour);
        block.transform.rotation = Quaternion.LookRotation(facing);
    }

    private GameObject Shape(PrimitiveType type, Vector3 position, Vector3 size, Color colour)
    {
        GameObject shape = GameObject.CreatePrimitive(type);
        Destroy(shape.GetComponent<Collider>());   // so nothing bumps into the doll
        shape.transform.SetParent(ritual, false);
        shape.transform.position = position;
        shape.transform.localScale = size;
        shape.GetComponent<Renderer>().material.color = colour;
        return shape;
    }

    // Reset placement removes the doll, so remove the drawing with it.
    private void OnDestroy()
    {
        if (ritual != null) Destroy(ritual.gameObject);
    }
}
