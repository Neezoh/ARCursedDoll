using UnityEngine;

// Makes the doll on the menu sit almost still, then jerk its head now and then.
public class DollTwitch : MonoBehaviour
{
    // The shortest and longest pause between twitches, in seconds.
    [SerializeField] private float minWait = 1.5f;
    [SerializeField] private float maxWait = 4f;

    // How far the head snaps to the side, in degrees.
    [SerializeField] private float angle = 15f;

    private float nextTwitch;
    private float twitchEnd;
    private float jerk;

    private void OnEnable()
    {
        nextTwitch = Time.unscaledTime + 1f;
    }

    private void Update()
    {
        float now = Time.unscaledTime;
        if (now >= nextTwitch)
        {
            twitchEnd = now + Random.Range(0.15f, 0.4f);
            jerk = Random.value < 0.5f ? -angle : angle * Random.Range(0.4f, 0.9f);
            nextTwitch = now + Random.Range(minWait, maxWait);
        }

        // Shaking while twitching, otherwise only a very slow sway.
        float turn = now < twitchEnd ? jerk + Mathf.Sin(now * 70f) * 3f : Mathf.Sin(now * 0.8f);
        transform.localRotation = Quaternion.Euler(0f, 0f, turn);
    }
}
