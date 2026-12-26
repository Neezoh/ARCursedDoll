using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Makes the screen look like an old tape recording. It does not record anything.
public class VcrOverlay : MonoBehaviour
{
    [SerializeField] private RawImage noise;
    [SerializeField] private RectTransform trackingLine;
    [SerializeField] private Graphic recordDot;
    [SerializeField] private TMP_Text clock;

    private float startTime;
    private int shownSeconds = -1;

    private void OnEnable()
    {
        startTime = Time.unscaledTime;
    }

    private void Update()
    {
        float now = Time.unscaledTime;

        // The clock counts up from when the screen appeared.
        int seconds = (int)(now - startTime);
        if (seconds != shownSeconds)
        {
            shownSeconds = seconds;
            clock.text = string.Format("REC {0:00}:{1:00}:{2:00}", seconds / 3600, seconds / 60 % 60, seconds % 60);
        }

        recordDot.enabled = now % 1f < 0.6f;

        // Moving the noise picture around each frame makes it look like static.
        Rect area = noise.uvRect;
        area.x = Random.value;
        area.y = Random.value;
        noise.uvRect = area;

        // A faint band that rolls down the screen.
        float height = 1.15f - now * 0.17f % 1.3f;
        trackingLine.anchorMin = new Vector2(0f, height);
        trackingLine.anchorMax = new Vector2(1f, height);
    }
}
