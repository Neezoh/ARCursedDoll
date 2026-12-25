using UnityEngine;
using UnityEngine.InputSystem;

public class TestCameraLook : MonoBehaviour
{
    public float turnSpeed = 120f;

    void Update()
    {
        if (Keyboard.current == null) return;

        float horizontal = 0f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            horizontal = 1f;
        else if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            horizontal = -1f;

        transform.Rotate(0f, horizontal * turnSpeed * Time.deltaTime, 0f);
    }
}
