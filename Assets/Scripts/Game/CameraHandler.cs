using UnityEngine;
using UnityEngine.InputSystem;

public class CameraHandler : MonoBehaviour
{
    public float sensitivity = 0.1f;
    public float maxTurn = 100f;
    public float maxUp = 30f;
    public float maxDown = 45f;

    float startPitch;
    float startYaw;
    float pitch = 0f;
    float yaw = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPitch = Mathf.DeltaAngle(0f, transform.eulerAngles.x);
        startYaw = transform.eulerAngles.y;
    }

    // Update is called once per frame
    void Update()
    {
        bool looking = false;
        Vector2 mouse = Vector2.zero;

        if(Mouse.current != null)
        {
            looking = Mouse.current.rightButton.isPressed;
            mouse = Mouse.current.delta.ReadValue();
        }

        Cursor.lockState = looking ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !looking;

        if(!looking)
        {
            return;
        }

        yaw = Mathf.Clamp(yaw + mouse.x * sensitivity, -maxTurn, maxTurn);
        pitch = Mathf.Clamp(pitch - mouse.y * sensitivity, -maxUp, maxDown);

        transform.rotation = Quaternion.Euler(startPitch + pitch, startYaw + yaw, 0f);
    }
}
