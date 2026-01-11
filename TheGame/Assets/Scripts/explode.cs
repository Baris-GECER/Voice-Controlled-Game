using Unity.AppUI.UI;
using UnityEngine;

public class explode : MonoBehaviour
{
    public GameObject explosionEffect;

    public Spell spell;
    ProjectileContext spellctx;

    float explosionRadius = 5f;
    float explosionForce = 700f;
    float upwardsModifier = 1f;
    LayerMask affectedLayers;

    private void Awake()
    {
        spellctx = (ProjectileContext)spell.spellContext;

        explosionRadius = spellctx.impactRadius;
        explosionForce = spellctx.impactForce;
        upwardsModifier = spellctx.upwardModifier;
        affectedLayers = spellctx.affectedLayers;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
            return;

        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Explode(transform.position);

        Destroy(gameObject);
    }

    public void Explode(Vector3 position)
    {
        Collider[] colliders = Physics.OverlapSphere(
            position,
            explosionRadius,
            affectedLayers
        );

        foreach (Collider col in colliders)
        {
            EnemyHealth targetHealth = col.GetComponentInParent<EnemyHealth>();

            if (targetHealth != null)
            {
                targetHealth.TakeDamage(spellctx.damage);
            }

            Rigidbody rb = col.attachedRigidbody;
            if (rb == null) continue;

            rb.AddExplosionForce(
                explosionForce,
                position,
                explosionRadius,
                upwardsModifier,
                ForceMode.Impulse
            );
        }
    }
}
