using UnityEngine;
using UnityEngine.InputSystem;

public class PCMovement : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 2f;

    private Camera cam;
    private float rotX = 0f;

    void Start()
    {
        cam = GetComponentInChildren<Camera>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Mouse look
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        rotX -= mouseDelta.y * mouseSensitivity * Time.deltaTime * 30f;
        rotX = Mathf.Clamp(rotX, -90f, 90f);
        cam.transform.localRotation = Quaternion.Euler(rotX, 0f, 0f);
        transform.Rotate(Vector3.up * mouseDelta.x * mouseSensitivity * Time.deltaTime * 30f);

        // WASD movement
        Vector2 move = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) move.y += 1;
        if (Keyboard.current.sKey.isPressed) move.y -= 1;
        if (Keyboard.current.aKey.isPressed) move.x -= 1;
        if (Keyboard.current.dKey.isPressed) move.x += 1;

        Vector3 direction = transform.right * move.x + transform.forward * move.y;
        transform.position += direction * speed * Time.deltaTime;
    }
}