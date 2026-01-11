using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileSpell", menuName = "Scriptable Objects/ProjectileSpell")]
public class ProjectileContext : SpellContext
{

    [Header("Movement")]
    public float initialSpeed;
    [Min(0f)]
    public AnimationCurve speed;
    public float gravityScale;

    [Header("Impact")]

    public float impactRadius;
    public float impactForce;
    public float upwardModifier;
    public LayerMask affectedLayers;

    [Header("Projectile Prefab")]
    public GameObject projectile;


    [Header("Other")]
    [Min(0f)]
    public float maxRange;
    [Min(0f)]
    public float damage;

}
