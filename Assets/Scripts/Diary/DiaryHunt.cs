using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Task A. Put this on one empty object in the Game scene.
// 1. When the doll is placed, three diary pages appear around the player.
// 2. Tapping a page opens its riddle. A correct answer makes the ritual item appear.
// 3. Tapping an item puts it in the inventory.
// 4. With all five items, tapping the doll starts the ritual.
[RequireComponent(typeof(RiddlePanel))]
public class DiaryHunt : MonoBehaviour
{
    [Header("Settings")]
    public float pageDistance = 1.2f;            // metres from the player to each page
    public float pageHeight = 0.4f;              // metres above the floor
    public bool pauseDollWhileReading = true;
    public bool hideTestButtons = true;          // hides the Test: and Place: buttons

    [Header("Sounds (optional)")]
    public AudioClip pageSound;
    public AudioClip wrongSound;
    public AudioClip collectSound;

    private const int ItemsNeeded = 5;           // one chalk, three candles, one match

    // Where the pages go, in degrees away from the doll, as seen by the player.
    private static readonly float[] pageAngles = { -100f, 100f, 180f };

    private readonly bool[] solved = new bool[3];
    private readonly List<DiaryPage> pages = new List<DiaryPage>();
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    private RiddlePanel riddles;
    private Inventory inventory;
    private RitualCheck ritual;
    private TMP_Text hint;
    private CursedDollController doll;
    private bool dollPaused;
    private bool ritualStarted;
    private int collected;

    private void Start()
    {
        riddles = GetComponent<RiddlePanel>();
        inventory = FindFirstObjectByType<Inventory>();
        ritual = FindFirstObjectByType<RitualCheck>();
        DiaryReader reader = FindFirstObjectByType<DiaryReader>();

        if (inventory == null || ritual == null || reader == null || !riddles.Setup(reader))
        {
            Debug.LogError("DiaryHunt needs the GameUI prefab in this scene.");
            enabled = false;
            return;
        }

        MakeHint(reader.transform);

        GameObject testButtons = GameObject.Find("TestButtons");
        if (testButtons != null && hideTestButtons) testButtons.SetActive(false);
    }

    // The hint copies the font of the Inventory button. It sits behind every panel.
    private void MakeHint(Transform gameUI)
    {
        TMP_Text label = gameUI.Find("InventoryButton").GetComponentInChildren<TMP_Text>(true);
        hint = Instantiate(label, gameUI);
        hint.name = "Diary Hint";
        hint.transform.SetAsFirstSibling();
        hint.color = Color.white;
        hint.enableAutoSizing = true;
        hint.fontSizeMin = 24f;
        hint.fontSizeMax = 46f;
        hint.text = "";

        RectTransform area = hint.rectTransform;
        area.anchorMin = new Vector2(0.08f, 0.77f);
        area.anchorMax = new Vector2(0.92f, 0.85f);
        area.offsetMin = Vector2.zero;
        area.offsetMax = Vector2.zero;
    }

    // LateUpdate runs after the buttons, so the tap that opens a page cannot also press an answer.
    private void LateUpdate()
    {
        FindDoll();
        PauseDoll();
        ShowHint();

        if (doll == null || ritualStarted || riddles.IsOpen || !doll.isActive) return;
        if (TryGetTap(out Vector2 position) && !IsOverUI(position)) Tap(position);
    }

    // The doll only exists after the player places it. Reset placement makes a new one.
    private void FindDoll()
    {
        if (doll != null) return;

        // The old doll was removed, so remove its pages too.
        ClearPages();
        dollPaused = false;

        doll = FindFirstObjectByType<CursedDollController>();
        if (doll == null) return;

        ritualStarted = false;
        PlacePages();
    }

    private void ClearPages()
    {
        foreach (DiaryPage page in pages)
        {
            if (page != null) Destroy(page.gameObject);
        }
        pages.Clear();
    }

    private void PlacePages()
    {
        Vector3 player = Camera.main.transform.position;
        Vector3 toDoll = doll.transform.position - player;
        toDoll.y = 0f;
        if (toDoll.sqrMagnitude < 0.001f) toDoll = Vector3.forward;

        float height = FloorHeight() + pageHeight;
        for (int i = 0; i < pageAngles.Length; i++)
        {
            if (solved[i]) continue;

            Vector3 direction = Quaternion.Euler(0f, pageAngles[i], 0f) * toDoll.normalized;
            Vector3 spot = player + direction * pageDistance;
            spot.y = height;
            pages.Add(DiaryPage.Create(i, spot));
        }
    }

    // The lowest flat surface found by AR. The doll itself might be up on a table.
    private float FloorHeight()
    {
        float floor = doll.transform.position.y;
        ARPlaneManager planes = FindFirstObjectByType<ARPlaneManager>();
        if (planes == null) return floor;

        foreach (ARPlane plane in planes.trackables)
        {
            if (plane.alignment == PlaneAlignment.HorizontalUp)
                floor = Mathf.Min(floor, plane.transform.position.y);
        }
        return floor;
    }

    // The doll waits while the player reads a riddle.
    private void PauseDoll()
    {
        if (doll == null) return;

        if (riddles.IsOpen && pauseDollWhileReading && doll.isActive)
        {
            doll.isActive = false;
            dollPaused = true;
        }
        else if (!riddles.IsOpen && dollPaused)
        {
            doll.isActive = true;
            dollPaused = false;
        }
    }

    private void ShowHint()
    {
        if (doll == null || ritualStarted || (!doll.isActive && !dollPaused)) hint.text = "";
        else if (collected >= ItemsNeeded) hint.text = "You have everything. Tap the doll to begin the ritual.";
        else if (FindFirstObjectByType<RitualPickup>() != null) hint.text = "Something appeared. Tap it to collect it.";
        else hint.text = "Find the diary pages. Look around you... but not for too long.";
    }

    // Finds the nearest page, item or doll under the finger.
    private void Tap(Vector2 position)
    {
        Ray ray = Camera.main.ScreenPointToRay(position);
        RaycastHit[] hits = Physics.RaycastAll(ray, 20f, Physics.AllLayers, QueryTriggerInteraction.Collide);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            DiaryPage page = hit.collider.GetComponent<DiaryPage>();
            if (page != null)
            {
                Play(pageSound);
                riddles.Open(page, OnRiddleSolved, OnRiddleWrong);
                return;
            }

            RitualPickup pickup = hit.collider.GetComponent<RitualPickup>();
            if (pickup != null)
            {
                Collect(pickup);
                return;
            }

            if (collected >= ItemsNeeded && hit.collider.GetComponentInParent<CursedDollController>() == doll)
            {
                StartCoroutine(PerformRitual());
                return;
            }
        }
    }

    private void OnRiddleWrong()
    {
        Play(wrongSound);
    }

    // The page disappears and its item appears in the same place. Candles come in a row of three.
    private void OnRiddleSolved(DiaryPage page)
    {
        solved[page.number] = true;

        Vector3 toPage = page.transform.position - Camera.main.transform.position;
        toPage.y = 0f;
        Vector3 side = Vector3.Cross(Vector3.up, toPage.normalized);

        for (int i = 0; i < page.RewardCount; i++)
        {
            float shift = (i - (page.RewardCount - 1) / 2f) * 0.3f;
            RitualPickup.Create(page.Reward, page.transform.position + side * shift);
        }

        pages.Remove(page);
        Destroy(page.gameObject);
    }

    private void Collect(RitualPickup pickup)
    {
        inventory.AddItem(pickup.itemName);
        collected++;
        Play(collectSound);
        Destroy(pickup.gameObject);
    }

    // Puts everything around the doll: the chalk star, three candles, then the match.
    private IEnumerator PerformRitual()
    {
        CursedDollController ritualDoll = doll;
        ritualStarted = true;
        ritual.PlaceItem("Chalk");

        // RitualCheck refuses when the doll is up on a table, and tells the player why.
        if (ritualDoll.GetComponent<RitualCircle>() == null)
        {
            ritualStarted = false;
            yield break;
        }

        yield return new WaitForSeconds(2.7f);   // the chalk takes 2.5 seconds to draw

        string[] rest = { "Candle", "Candle", "Candle", "Match" };
        foreach (string item in rest)
        {
            if (ritualDoll == null) yield break;   // the player pressed Reset placement
            ritual.PlaceItem(item);
            yield return new WaitForSeconds(0.7f);
        }
    }

    // A tap on a phone, or a left click on a laptop.
    private static bool TryGetTap(out Vector2 position)
    {
        position = Vector2.zero;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            position = Touchscreen.current.primaryTouch.position.ReadValue();
            return true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            position = Mouse.current.position.ReadValue();
            return true;
        }

        return false;
    }

    // True when the tap is on a button or panel, not on the room.
    private bool IsOverUI(Vector2 position)
    {
        if (EventSystem.current == null) return false;

        uiHits.Clear();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = position }, uiHits);
        foreach (RaycastResult hit in uiHits)
        {
            if (hit.module is GraphicRaycaster) return true;
        }
        return false;
    }

    private static void Play(AudioClip clip)
    {
        if (clip != null) AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
    }

    // Makes one coloured shape. The pages and items are built from these.
    public static GameObject AddShape(Transform parent, PrimitiveType type, Vector3 position, Vector3 size, Color colour)
    {
        GameObject shape = GameObject.CreatePrimitive(type);
        Destroy(shape.GetComponent<Collider>());   // the parent already has a bigger one
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = position;
        shape.transform.localScale = size;
        shape.GetComponent<Renderer>().material.color = colour;
        return shape;
    }
}
