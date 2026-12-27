using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Adds three answer buttons to the diary paper made in Task C.
// DiaryReader still shows the words and the Close button.
public class RiddlePanel : MonoBehaviour
{
    // How many wrong answers so far. Useful for user testing.
    public int wrongAnswers;

    private DiaryReader reader;
    private GameObject panel;
    private RectTransform scroll;
    private Vector2 scrollSize;
    private Vector2 scrollPosition;
    private readonly GameObject[] buttons = new GameObject[3];
    private readonly TMP_Text[] labels = new TMP_Text[3];

    private DiaryPage page;
    private Action<DiaryPage> onSolved;
    private Action onWrong;

    // True while the player is reading a page that has a riddle.
    public bool IsOpen { get { return page != null; } }

    // DiaryHunt calls this once. Finds the diary paper and copies its Close button three times.
    public bool Setup(DiaryReader diaryReader)
    {
        reader = diaryReader;
        Transform panelTransform = reader.transform.Find("DiaryPanel");
        Transform close = panelTransform != null ? panelTransform.Find("CloseButton") : null;
        Transform scrollTransform = panelTransform != null ? panelTransform.Find("Paper/PageScroll") : null;
        if (close == null || scrollTransform == null)
        {
            Debug.LogError("RiddlePanel cannot find DiaryPanel, CloseButton or Paper/PageScroll in GameUI.");
            return false;
        }

        panel = panelTransform.gameObject;
        scroll = (RectTransform)scrollTransform;
        scrollSize = scroll.sizeDelta;
        scrollPosition = scroll.anchoredPosition;

        for (int i = 0; i < buttons.Length; i++)
        {
            GameObject copy = Instantiate(close.gameObject, panelTransform);
            copy.name = "Answer " + (i + 1);

            RectTransform shape = (RectTransform)copy.transform;
            shape.sizeDelta = new Vector2(275f, 130f);
            shape.anchoredPosition = new Vector2((i - 1) * 285f, -360f);

            int choice = i;   // each button needs to remember its own number
            Button button = copy.GetComponent<Button>();
            button.onClick = new Button.ButtonClickedEvent();   // forget the Close action
            button.onClick.AddListener(() => Answer(choice));

            labels[i] = copy.GetComponentInChildren<TMP_Text>(true);
            labels[i].enableAutoSizing = true;
            labels[i].fontSizeMin = 20f;
            labels[i].fontSizeMax = 46f;

            buttons[i] = copy;
            copy.SetActive(false);
        }

        return true;
    }

    public void Open(DiaryPage newPage, Action<DiaryPage> solved, Action wrong)
    {
        page = newPage;
        onSolved = solved;
        onWrong = wrong;

        // Make the text area shorter, so the words do not go behind the buttons.
        scroll.sizeDelta = scrollSize - new Vector2(0f, 190f);
        scroll.anchoredPosition = scrollPosition + new Vector2(0f, 95f);

        for (int i = 0; i < buttons.Length; i++)
        {
            labels[i].text = (i + 1) + ". " + page.Answers[i];
            buttons[i].SetActive(true);
        }

        reader.ShowPage(page.Story + "\n\n" + page.Riddle);
    }

    private void Update()
    {
        if (page == null) return;

        // The player pressed Close without solving the riddle.
        if (!panel.activeInHierarchy)
        {
            Finish();
            return;
        }

        // On a laptop the keys 1, 2 and 3 also work.
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.digit1Key.wasPressedThisFrame) Answer(0);
        else if (keyboard.digit2Key.wasPressedThisFrame) Answer(1);
        else if (keyboard.digit3Key.wasPressedThisFrame) Answer(2);
    }

    private void Answer(int choice)
    {
        if (page == null) return;

        if (page.Answers[choice] != page.Reward)
        {
            wrongAnswers++;
            onWrong();
            reader.ShowPage("No... that is not it.\n\n" + page.Riddle);
            return;
        }

        DiaryPage solvedPage = page;
        reader.ClosePage();
        Finish();
        onSolved(solvedPage);
    }

    // Puts the diary paper back to normal.
    private void Finish()
    {
        page = null;
        scroll.sizeDelta = scrollSize;
        scroll.anchoredPosition = scrollPosition;
        foreach (GameObject button in buttons) button.SetActive(false);
    }
}
