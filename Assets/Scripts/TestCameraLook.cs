using UnityEngine;
using UnityEngine.InputSystem;

public class TestCameraLook : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float keyLookSpeed = 100f;
    public float mouseSensitivity = 0.2f;

    private float yaw = 0f;
    private float pitch = 0f;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    void Update()
    {
        if (Keyboard.current != null)
        {
            // WASD to walk around the room (stays at eye level)
            Vector3 move = Vector3.zero;
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            flatForward.Normalize();

            Vector3 flatRight = transform.right;
            flatRight.y = 0f;
            flatRight.Normalize();

            if (Keyboard.current.wKey.isPressed) move += flatForward;
            if (Keyboard.current.sKey.isPressed) move -= flatForward;
            if (Keyboard.current.dKey.isPressed) move += flatRight;
            if (Keyboard.current.aKey.isPressed) move -= flatRight;

            transform.position += move.normalized * moveSpeed * Time.deltaTime;

            // Arrow keys to look left, right, up, and down
            if (Keyboard.current.rightArrowKey.isPressed) yaw += keyLookSpeed * Time.deltaTime;
            if (Keyboard.current.leftArrowKey.isPressed)  yaw -= keyLookSpeed * Time.deltaTime;
            if (Keyboard.current.upArrowKey.isPressed)    pitch -= keyLookSpeed * Time.deltaTime;
            if (Keyboard.current.downArrowKey.isPressed)  pitch += keyLookSpeed * Time.deltaTime;
        }

        // Hold Right-Click + drag mouse to look around freely
        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            yaw += delta.x * mouseSensitivity;
            pitch -= delta.y * mouseSensitivity;
        }

        pitch = Mathf.Clamp(pitch, -80f, 80f);
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}