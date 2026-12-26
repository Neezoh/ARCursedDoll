using UnityEngine;
using UnityEngine.Events;

// The first screen the player sees, with a start button and a quit button.
public class MainMenu : MonoBehaviour
{
    // The full-screen menu to show and hide. Set this in the Inspector.
    [SerializeField] private GameObject menuScreen;

    // Runs when the player presses Start. Connect the AR floor scan here in the Inspector.
    [SerializeField] private UnityEvent onGameStarted;

    // Runs once when the scene starts. The menu starts open.
    private void Start()
    {
        menuScreen.SetActive(true);
    }

    // Called by the start button's On Click event.
    public void StartGame()
    {
        menuScreen.SetActive(false);
        onGameStarted.Invoke();
    }

    // Called by the quit button's On Click event. Only closes the built app, not the Unity editor.
    public void QuitGame()
    {
        Debug.Log("Quit pressed.");
        Application.Quit();
    }
}
