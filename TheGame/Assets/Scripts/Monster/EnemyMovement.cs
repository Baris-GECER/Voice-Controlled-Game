using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 4.5f;
    public float acceleration = 20f;
    public float rotationSpeed = 10f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true;          // physics cannot rotate us
        rb.useGravity = true;
    }

    public void Move(Vector3 worldDirection)
    {
        // 1️⃣ Flatten direction (XZ plane only)
        worldDirection.y = 0f;

        if (worldDirection.sqrMagnitude < 0.001f)
            return;

        worldDirection.Normalize();

        // 2️⃣ Compute desired velocity (XZ only)
        Vector3 desiredVelocity = worldDirection * moveSpeed;

        Vector3 currentVelocity = rb.linearVelocity;
        currentVelocity.y = rb.linearVelocity.y; // preserve gravity

        // 3️⃣ Acceleration towards desired velocity
        Vector3 velocityChange =
            desiredVelocity - new Vector3(currentVelocity.x, 0f, currentVelocity.z);

        velocityChange = Vector3.ClampMagnitude(velocityChange, acceleration * Time.fixedDeltaTime);

        rb.AddForce(velocityChange, ForceMode.VelocityChange);

        // 4️⃣ Rotate only around Y axis
        Quaternion targetRot =
            Quaternion.LookRotation(worldDirection, Vector3.up);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            rotationSpeed * Time.fixedDeltaTime
        );
    }

    public void Stop()
    {
        Vector3 v = rb.linearVelocity;
        v.x *= 0.85f;
        v.z *= 0.85f;
        rb.linearVelocity = v;
    }
}