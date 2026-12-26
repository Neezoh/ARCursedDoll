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
}
