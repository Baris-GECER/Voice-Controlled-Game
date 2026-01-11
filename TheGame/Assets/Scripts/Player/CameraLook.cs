using UnityEngine;

public class CameraLook : MonoBehaviour
{
    public PlayerContext ctx;
    public Transform playerBody;

    public float sensitivity = 1.3f;
    float xRot = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        Vector2 look = ctx.LookInput * sensitivity;

        xRot -= look.y;
        xRot = Mathf.Clamp(xRot, -80f, 80f);

        transform.localRotation = Quaternion.Euler(xRot, 0, 0);
        playerBody.Rotate(Vector3.up * look.x);
    }
}
