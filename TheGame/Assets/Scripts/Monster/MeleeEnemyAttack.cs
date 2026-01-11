using UnityEngine;

public class MeleeEnemyAttack : EnemyAttack
{
    public float damage = 20f;
    public float hitRadius = 1.2f;
    public float hitDistance = 1.5f;
    public LayerMask playerMask;

    protected override void PerformAttack()
    {
        //Debug.Log("I performed and attack");
        Vector3 center =
            transform.position +
            transform.forward * hitDistance;

        Collider[] hits = Physics.OverlapSphere(
            center,
            hitRadius,
            playerMask
        );

        foreach (var hit in hits)
        {
            hit.GetComponent<PlayerHealth>()?.TakeDamage(damage);
        }
    }
}
