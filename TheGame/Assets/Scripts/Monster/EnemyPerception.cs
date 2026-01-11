using UnityEngine;

public class EnemyPerception : MonoBehaviour
{
    public Transform player;
    public float viewDistance = 20f;
    public float viewAngle = 120f;
    public LayerMask obstacleMask;

    public bool CanSeePlayer { get; private set; }
    public float DistanceToPlayer { get; private set; }
    public Vector3 DirectionToPlayer { get; private set; }

    void Update()
    {
        Vector3 toPlayer = player.position - transform.position;
        DistanceToPlayer = toPlayer.magnitude;
        DirectionToPlayer = toPlayer.normalized;

        CanSeePlayer = false;

        if (DistanceToPlayer > viewDistance)
            return;

        float angle = Vector3.Angle(transform.forward, DirectionToPlayer);
        if (angle > viewAngle * 0.5f)
            return;

        if (!Physics.Raycast(transform.position + Vector3.up,
                              DirectionToPlayer,
                              DistanceToPlayer,
                              obstacleMask))
        {
            CanSeePlayer = true;
        }
    }
}
