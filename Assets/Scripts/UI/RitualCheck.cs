using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// Counts the ritual items placed around the doll. When all of them are placed, the player wins.
public class RitualCheck : MonoBehaviour
{
    // How many different items must be placed to break the curse.
    [SerializeField] private int itemsNeeded = 3;

    // Runs once when every item is placed. Connect the win screen and the doll's StopDoll here.
    [SerializeField] private UnityEvent onAllItemsPlaced;

    // The names of the items placed so far.
    private readonly List<string> placedItems = new List<string>();

    // Call this when the player places a ritual item near the doll.
    public void PlaceItem(string itemName)
    {
        // In the AR game the item has to go down around the doll. UITest has no AR, so it just counts.
        if (FindFirstObjectByType<ARFloorPlacement>() != null && !PutAroundDoll(itemName))
        {
            return;
        }

        // Placing the same item twice only counts once.
        if (placedItems.Contains(itemName))
        {
            return;
        }

        placedItems.Add(itemName);

        if (placedItems.Count == itemsNeeded)
        {
            onAllItemsPlaced.Invoke();
        }
    }

    // Draws the item on the floor. Returns true once that item is completely in place.
    private bool PutAroundDoll(string itemName)
    {
        CursedDollController doll = FindFirstObjectByType<CursedDollController>();
        if (doll == null || !RitualCircle.IsOnFloor(doll))
        {
            // The diary paper doubles as a message to the player.
            GetComponent<DiaryReader>().ShowPage("Not here. She has to be on the floor, with space around her.");
            return false;
        }

        RitualCircle circle = doll.GetComponent<RitualCircle>();
        if (circle == null)
        {
            // A newly placed doll has nothing around it yet, so start the count again.
            circle = doll.gameObject.AddComponent<RitualCircle>();
            placedItems.Clear();
        }

        return circle.Place(itemName);
    }
}
