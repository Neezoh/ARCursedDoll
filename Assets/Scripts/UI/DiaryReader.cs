using TMPro;
using UnityEngine;

// Shows the text of a diary page when the player finds one.
public class DiaryReader : MonoBehaviour
{
    // The paper panel, and the text on it. Set these in the Inspector.
    [SerializeField] private GameObject diaryPanel;
    [SerializeField] private TMP_Text pageText;

    // Runs once when the scene starts. The diary starts closed.
    private void Start()
    {
        ClosePage();
    }

    // Call this when the player finds a diary page, and give it the words on that page.
    public void ShowPage(string text)
    {
        pageText.text = text;
        diaryPanel.SetActive(true);

        // A long page can be scrolled, so go back to the top each time.
        pageText.rectTransform.anchoredPosition = Vector2.zero;
    }

    // Called by the close button's On Click event.
    public void ClosePage()
    {
        diaryPanel.SetActive(false);
    }
}
