using System.Collections.Generic;
using TMPro;
using UnityEngine;

// One ritual item: its name, and what the player thinks when they tap it.
[System.Serializable]
public class RitualItem
{
    public string itemName;
    [TextArea] public string thought;
}

// Remembers which ritual items the player has collected and shows them in the slots.
public class Inventory : MonoBehaviour
{
    // The text under each slot, in order. Set these in the Inspector.
    [SerializeField] private TMP_Text[] slotLabels;

    // The solid frame and icon of each slot, in the same order. Hidden while the slot is empty.
    [SerializeField] private GameObject[] filledPictures;

    // Every ritual item in the game with its thought. Write the thoughts in the Inspector.
    [SerializeField] private RitualItem[] ritualItems;

    // The paper note above the inventory button, and the text on it.
    [SerializeField] private GameObject thoughtNote;
    [SerializeField] private TMP_Text thoughtText;

    // The names of the items collected so far.
    private readonly List<string> items = new List<string>();

    // Runs once when the scene starts. Every slot starts empty.
    private void Start()
    {
        for (int i = 0; i < slotLabels.Length; i++)
        {
            slotLabels[i].text = "empty";
            filledPictures[i].SetActive(false);
        }

        HideThought();
    }

    // Call this when the player collects a ritual item.
    public void AddItem(string itemName)
    {
        // Ignore an item we already have, or any item when the slots are full.
        if (items.Contains(itemName) || items.Count >= slotLabels.Length)
        {
            return;
        }

        // items.Count is the number of filled slots, so it is also the next empty slot.
        slotLabels[items.Count].text = itemName;
        filledPictures[items.Count].SetActive(true);
        items.Add(itemName);
    }

    // Called by each slot's On Click event. The slots are numbered 0, 1 and 2.
    public void ShowThought(int slot)
    {
        // Nothing happens when the player taps an empty slot.
        if (slot >= items.Count)
        {
            return;
        }

        // Find the item in this slot and show what the player thinks about it.
        foreach (RitualItem item in ritualItems)
        {
            if (item.itemName == items[slot])
            {
                thoughtText.text = item.thought;
                thoughtNote.SetActive(true);
            }
        }
    }

    // Also called by the inventory button, so an old thought is gone next time it opens.
    public void HideThought()
    {
        thoughtNote.SetActive(false);
    }
}
