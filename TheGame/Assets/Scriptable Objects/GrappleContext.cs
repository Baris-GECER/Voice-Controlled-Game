using UnityEngine;

[CreateAssetMenu(fileName = "GrappleSpell", menuName = "Scriptable Objects/GrappleSpell")]
public class GrappleContext : SpellContext
{
    [Header("Targeting")]
    public float maxDistance = 30f;
    public LayerMask grappleLayers;

    [Header("Burst Movement")]
    public float impulseForce = 20f;
    public float upwardBias = 0.5f;
    public float maxVerticalSpeed = 15f;

    [Header("Rope (Visual Only)")]
    public bool drawRope = true;
    public Material ropeMaterial;
    public float ropeWidth = 0.05f;
    public float ropeDuration = 0.2f;
}
