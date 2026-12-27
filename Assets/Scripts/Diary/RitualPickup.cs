using UnityEngine;

// A chalk, candle or match lying in the room. The player taps it to collect it.
public class RitualPickup : MonoBehaviour
{
    // Must be exactly Candle, Match or Chalk, the names the Inventory knows.
    public string itemName;

    // Builds a simple model of the item from basic shapes.
    public static RitualPickup Create(string itemName, Vector3 position)
    {
        GameObject holder = new GameObject("Pickup " + itemName);
        holder.transform.position = position;

        // Bigger than the model, so it is easy to tap on a phone.
        BoxCollider area = holder.AddComponent<BoxCollider>();
        area.size = new Vector3(0.2f, 0.3f, 0.2f);
        area.isTrigger = true;

        Transform parent = holder.transform;
        if (itemName == "Candle")
        {
            DiaryHunt.AddShape(parent, PrimitiveType.Cylinder, Vector3.zero,
                new Vector3(0.06f, 0.08f, 0.06f), new Color(0.9f, 0.82f, 0.66f));
            DiaryHunt.AddShape(parent, PrimitiveType.Cylinder, Vector3.up * 0.09f,
                new Vector3(0.008f, 0.015f, 0.008f), Color.black);
        }
        else if (itemName == "Match")
        {
            DiaryHunt.AddShape(parent, PrimitiveType.Cube, Vector3.zero,
                new Vector3(0.01f, 0.16f, 0.01f), new Color(0.85f, 0.68f, 0.42f));
            DiaryHunt.AddShape(parent, PrimitiveType.Sphere, Vector3.up * 0.085f,
                Vector3.one * 0.025f, new Color(0.75f, 0.08f, 0.05f));
        }
        else
        {
            GameObject chalk = DiaryHunt.AddShape(parent, PrimitiveType.Cylinder, Vector3.zero,
                new Vector3(0.035f, 0.07f, 0.035f), new Color(0.8f, 0.1f, 0.1f));
            chalk.transform.localRotation = Quaternion.Euler(0f, 0f, 60f);
        }

        RitualPickup pickup = holder.AddComponent<RitualPickup>();
        pickup.itemName = itemName;
        return pickup;
    }

    private void Update()
    {
        transform.Rotate(0f, 60f * Time.deltaTime, 0f);
    }
}
