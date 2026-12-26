using UnityEngine;

// Connects the menus to AR placement and the doll in the combined scene.
public class GameFlow : MonoBehaviour
{
    // The floor placement script. Set this in the Inspector.
    [SerializeField] private ARFloorPlacement placement;

    // Runs before the first frame. No floor scanning while the main menu is open.
    private void Awake()
    {
        placement.enabled = false;
    }

    // Called by the main menu's On Game Started event.
    public void BeginScan()
    {
        placement.enabled = true;
    }

    // Called by the ritual check's On All Items Placed event.
    public void EndRitual()
    {
        // Stop a doll being placed after the game is already won.
        placement.enabled = false;

        // The doll only exists once the player has placed it, so look for it now.
        CursedDollController doll = FindFirstObjectByType<CursedDollController>();
        if (doll != null)
        {
            doll.StopDoll();
        }
    }
}
