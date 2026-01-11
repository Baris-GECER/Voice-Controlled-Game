using UnityEngine;

public class RangedEnemyAttack : EnemyAttack
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 25f;

    protected override void PerformAttack()
    {
        GameObject proj = Instantiate(
            projectilePrefab,
            firePoint.position,
            firePoint.rotation
        );

        Rigidbody rb = proj.GetComponent<Rigidbody>();
        rb.linearVelocity = firePoint.forward * projectileSpeed;
    }
}
