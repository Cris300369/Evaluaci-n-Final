using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class MouseLook : MonoBehaviour
{
    public float sensitivity = 0.15f;

    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
#if UNITY_EDITOR || UNITY_STANDALONE

        TrackedPoseDriver tracking =
            GetComponent<TrackedPoseDriver>();

        if (tracking != null)
        {
            tracking.enabled = false;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

#else
        enabled = false;
#endif
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        rotationY += mouseDelta.x * sensitivity;
        rotationX -= mouseDelta.y * sensitivity;

        rotationX = Mathf.Clamp(rotationX, -85f, 85f);

        transform.localRotation = Quaternion.Euler(
            rotationX, rotationY, 0f
        );
    }
}