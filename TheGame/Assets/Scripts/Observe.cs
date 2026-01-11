using UnityEngine;

public class VisionConeRotateHorizontalOnly : MonoBehaviour
{
    [Header("FOV / Density")]
    public float horizontalFOV = 120f;
    public float verticalFOV = 60f;
    public int horizontalRayCount = 7;
    public int verticalRayCount = 3;

    [Header("Vision")]
    public float maxDistance = 20f;
    public Transform player;
    public string playerTag = "Player";

    [Header("Rotation")]
    public float rotateSpeed = 5f;

    // 👉 Parent that will rotate instead of this object
    private Transform parentToRotate;

    void Start()
    {
        Transform temp = transform;
        while (temp.parent != null)
        {
            parentToRotate = transform.parent;
            Debug.Log(temp.gameObject.name);
            temp = temp.parent;
        }

        if (parentToRotate == null)
        {
            Debug.LogWarning("This object has no parent! Rotation will do nothing.");
        }
    }

    void Update()
    {
        CastVisionConeAndRotate();
    }

    void CastVisionConeAndRotate()
    {
        if (horizontalRayCount < 1) horizontalRayCount = 1;
        if (verticalRayCount < 1) verticalRayCount = 1;

        float hStep = (horizontalRayCount == 1) ? 0f : horizontalFOV / (horizontalRayCount - 1);
        float vStep = (verticalRayCount == 1) ? 0f : verticalFOV / (verticalRayCount - 1);

        float hStart = -horizontalFOV / 2f;
        float vStart = -verticalFOV / 2f;

        bool playerSeen = false;
        float bestDist = Mathf.Infinity;

        for (int v = 0; v < verticalRayCount; v++)
        {
            float vAngle = vStart + v * vStep;

            for (int h = 0; h < horizontalRayCount; h++)
            {
                float hAngle = hStart + h * hStep;

                Vector3 dir = transform.forward;
                dir = Quaternion.AngleAxis(vAngle, transform.right) * dir;
                dir = Quaternion.AngleAxis(hAngle, transform.up) * dir;
                dir.Normalize();

                if (Physics.Raycast(transform.position, dir, out RaycastHit hit, maxDistance))
                {
                    if (hit.collider.CompareTag(playerTag))
                    {
                        Debug.DrawRay(transform.position, dir * hit.distance, Color.green);

                        if (hit.distance < bestDist)
                        {
                            bestDist = hit.distance;
                            playerSeen = true;
                        }
                    }
                    else
                        Debug.DrawRay(transform.position, dir * hit.distance, Color.red);
                }
                else
                {
                    Debug.DrawRay(transform.position, dir * maxDistance, Color.blue);
                }
            }
        }

        // --------------------------------
        // ROTATE PARENT ON HORIZONTAL AXIS
        // --------------------------------
        if (playerSeen && player != null && parentToRotate != null)
        {
            Vector3 flatDir = player.position - parentToRotate.position;
            flatDir.y = 0f;

            if (flatDir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot =
                    Quaternion.LookRotation(flatDir.normalized, Vector3.up);

                parentToRotate.rotation =
                    Quaternion.Slerp(parentToRotate.rotation, targetRot,
                                     Time.deltaTime * rotateSpeed);
            }
        }
    }
}
