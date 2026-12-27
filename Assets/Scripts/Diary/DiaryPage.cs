using UnityEngine;

// One diary page floating in the room. It holds a short story, a riddle and three answers.
public class DiaryPage : MonoBehaviour
{
    // 0, 1 or 2. DiaryHunt sets this when it makes the page.
    public int number;

    private static readonly string[] stories =
    {
        "Day 1. Grandmother's doll was sitting in the hall. I never put it there.",
        "Day 4. It only moves when nobody is watching. Keep your eyes on it.",
        "Day 9. Draw the red star. Set down three candles. Light them. Then she will sleep."
    };

    private static readonly string[] riddles =
    {
        "I get smaller every time I draw. What am I?",
        "I am tall when I am young and short when I am old. What am I?",
        "I have a head but no face. Strike me and I burn. What am I?"
    };

    private static readonly string[][] answers =
    {
        new[] { "Chalk", "Mirror", "Key" },
        new[] { "Clock", "Candle", "Shadow" },
        new[] { "Coin", "Nail", "Match" }
    };

    // The correct answer is also the exact item name that the Inventory uses.
    private static readonly string[] rewards = { "Chalk", "Candle", "Match" };

    public string Story { get { return stories[number]; } }
    public string Riddle { get { return riddles[number]; } }
    public string[] Answers { get { return answers[number]; } }
    public string Reward { get { return rewards[number]; } }

    // The player has to find three candles, but only one chalk and one match.
    public int RewardCount { get { return Reward == "Candle" ? 3 : 1; } }

    // Builds a sheet of paper with a few lines of writing on it.
    public static DiaryPage Create(int number, Vector3 position)
    {
        GameObject holder = new GameObject("Diary Page " + (number + 1));
        holder.transform.position = position;

        // Bigger than the paper, so it is easy to tap on a phone.
        BoxCollider area = holder.AddComponent<BoxCollider>();
        area.size = new Vector3(0.3f, 0.38f, 0.1f);
        area.isTrigger = true;

        DiaryHunt.AddShape(holder.transform, PrimitiveType.Cube, Vector3.zero,
            new Vector3(0.2f, 0.28f, 0.004f), new Color(0.95f, 0.88f, 0.7f));

        // Writing on both sides, so it looks right from anywhere.
        for (int line = 0; line < 5; line++)
        {
            DiaryHunt.AddShape(holder.transform, PrimitiveType.Cube, new Vector3(0f, 0.09f - line * 0.04f, 0f),
                new Vector3(0.14f, 0.006f, 0.008f), new Color(0.25f, 0.1f, 0.08f));
        }

        DiaryPage page = holder.AddComponent<DiaryPage>();
        page.number = number;
        return page;
    }

    // Turn slowly, so the player notices the page.
    private void Update()
    {
        transform.Rotate(0f, 40f * Time.deltaTime, 0f);
    }
}
