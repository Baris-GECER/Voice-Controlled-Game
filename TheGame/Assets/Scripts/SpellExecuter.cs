using UnityEngine;
using UnityEngine.InputSystem;

public class SpellExecuter : MonoBehaviour
{
    [Header("Spell Data")]
    public Spell[] spells;

    [Header("Casting Transforms")]
    public Transform Camera;
    public Transform spawnPoint;

    [Header("Player Physics")]
    public Rigidbody playerRb;

    private InputAction fire;
    private InputAction change;

    private int currentIndex;
    private bool perform;

    private void Awake()
    {
        currentIndex = 0;
        perform = false;

        fire = InputSystem.actions.FindAction("FireSpell");
        change = InputSystem.actions.FindAction("ChangeSpell");

        if (fire == null)
            Debug.LogError("FireSpell action not found!");

        if (change == null)
            Debug.LogError("ChangeSpell action not found!");
    }

    private void OnEnable()
    {
        fire?.Enable();
        change?.Enable();
    }

    private void OnDisable()
    {
        fire?.Disable();
        change?.Disable();
    }

    private void Update()
    {
        if (change != null && change.WasPerformedThisFrame())
            CycleSpell();

        if (fire != null && fire.WasPerformedThisFrame())
            perform = true;
    }

    private void FixedUpdate()
    {
        if (!perform)
            return;

        ExecuteSpell(GetCurrentSpell());
        perform = false;
    }

    /* ───────────────── Spell Handling ───────────────── */

    public Spell GetCurrentSpell()
    {
        if (spells == null || spells.Length == 0)
            return null;

        return spells[currentIndex];
    }

    public void ExecuteSpell(Spell spell)
    {
        if (spell == null) return;

        if (spell.spellContext is ProjectileContext projectile)
        {
            ExecuteProjectile(projectile);
        }
        else if (spell.spellContext is GrappleContext grapple)
        {
            ExecuteGrapple(grapple);
        }
    }

    private void CycleSpell()
    {
        currentIndex++;
        if (currentIndex >= spells.Length)
            currentIndex = 0;
    }

    /* ───────────────── Projectile ───────────────── */

    private void ExecuteProjectile(ProjectileContext proj)
    {
        GameObject obj = Instantiate(
            proj.projectile,
            spawnPoint.position,
            Quaternion.Euler(Camera.rotation.eulerAngles + new Vector3(0, 0, -90))
        );

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        rb.linearVelocity = Camera.forward * proj.initialSpeed;
    }

    /* ───────────────── Burst Grapple ───────────────── */

    private void ExecuteGrapple(GrappleContext ctx)
    {
        if (!Physics.Raycast(
            Camera.position,
            Camera.forward,
            out RaycastHit hit,
            ctx.maxDistance,
            ctx.grappleLayers))
            return;

        Vector3 direction = (hit.point - playerRb.position).normalized;
        direction.y += ctx.upwardBias;
        direction.Normalize();

        Vector3 vel = playerRb.linearVelocity;
        if (vel.y > ctx.maxVerticalSpeed)
            vel.y = ctx.maxVerticalSpeed;

        playerRb.linearVelocity = vel;
        playerRb.AddForce(direction * ctx.impulseForce, ForceMode.Impulse);

        if (ctx.drawRope)
            DrawRope(hit.point, ctx);
    }

    /* ───────────────── Rope (Visual) ───────────────── */

    private void DrawRope(Vector3 target, GrappleContext ctx)
    {
        GameObject ropeObj = new GameObject("GrappleRope");
        LineRenderer lr = ropeObj.AddComponent<LineRenderer>();

        lr.material = ctx.ropeMaterial;
        lr.startWidth = ctx.ropeWidth;
        lr.endWidth = ctx.ropeWidth;
        lr.positionCount = 2;

        lr.SetPosition(0, spawnPoint.position);
        lr.SetPosition(1, target);

        Destroy(ropeObj, ctx.ropeDuration);
    }
}
