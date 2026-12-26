using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One ritual item: its name, its picture, and what the player thinks when they tap it.
[System.Serializable]
public class RitualItem
{
    public string itemName;
    public Sprite picture;
    [Min(1)] public int needed = 1;   // how many the player has to find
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

    // How many of each collected item the player has found, in the same order as items.
    private readonly List<int> found = new List<int>();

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
        // Look up how many of this item are needed, and its picture.
        int needed = 1;
        Sprite picture = null;
        foreach (RitualItem item in ritualItems)
        {
            if (item.itemName == itemName)
            {
                needed = item.needed;
                picture = item.picture;
            }
        }

        // Another one of an item we already have, such as the second candle.
        int slot = items.IndexOf(itemName);
        if (slot >= 0)
        {
            if (found[slot] < needed)
            {
                found[slot]++;
                ShowCount(slot, needed);
            }

            return;
        }

        // Ignore any new item when the slots are full.
        if (items.Count >= slotLabels.Length)
        {
            return;
        }

        // items.Count is the number of filled slots, so it is also the next empty slot.
        slot = items.Count;
        items.Add(itemName);
        found.Add(1);
        slotLabels[slot].text = itemName;
        filledPictures[slot].SetActive(true);

        // Swap the slot's icon for this item's own picture.
        if (picture != null)
        {
            filledPictures[slot].transform.Find("Icon").GetComponent<Image>().sprite = picture;
        }

        ShowCount(slot, needed);
    }

    // Writes "1/3" and so on at the bottom of a slot. Items needed only once show nothing.
    private void ShowCount(int slot, int needed)
    {
        TMP_Text count = filledPictures[slot].transform.Find("Count").GetComponent<TMP_Text>();
        count.text = needed > 1 ? found[slot] + "/" + needed : "";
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
