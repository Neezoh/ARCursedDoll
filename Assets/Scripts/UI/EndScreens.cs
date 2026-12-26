using UnityEngine;
using UnityEngine.SceneManagement;

// Shows the win screen or the lose screen, and restarts the game.
public class EndScreens : MonoBehaviour
{
    // The two full-screen panels. Set these in the Inspector.
    [SerializeField] private GameObject winScreen;
    [SerializeField] private GameObject loseScreen;

    // How long to wait for the jump scare before the lose screen appears.
    [SerializeField] private float jumpScareSeconds = 2f;

    // How long to watch the finished ritual before the win screen appears.
    [SerializeField] private float ritualSeconds = 4f;

    // True once the player has won or lost, so the other ending cannot happen too.
    private bool gameOver = false;

    // Runs once when the scene starts. Both screens start hidden.
    private void Start()
    {
        winScreen.SetActive(false);
        loseScreen.SetActive(false);
    }

    // Call this when all the ritual items are placed.
    public void Win()
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;

        // Wait, so the player can see the circle before the screen covers it.
        Invoke(nameof(ShowWinScreen), ritualSeconds);
    }

    private void ShowWinScreen()
    {
        winScreen.SetActive(true);
    }

    // Call this when the doll reaches the player.
    public void Lose()
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;

        // Invoke runs ShowLoseScreen later, after the jump scare has finished.
        Invoke(nameof(ShowLoseScreen), jumpScareSeconds);
    }

    private void ShowLoseScreen()
    {
        loseScreen.SetActive(true);
    }

    // Called by both restart buttons. Loading the scene again resets everything.
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
