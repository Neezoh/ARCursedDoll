using UnityEngine;

// Opens and closes the inventory panel when the inventory button is pressed.
public class InventoryToggle : MonoBehaviour
{
    // The panel to show and hide. Set this in the Inspector.
    [SerializeField] private GameObject inventoryPanel;

    // Runs once when the scene starts. The inventory starts closed.
    private void Start()
    {
        inventoryPanel.SetActive(false);
    }

    // Called by the inventory button's On Click event.
    public void ToggleInventory()
    {
        // activeSelf is true when the panel is open, so "!" switches it.
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }
}
