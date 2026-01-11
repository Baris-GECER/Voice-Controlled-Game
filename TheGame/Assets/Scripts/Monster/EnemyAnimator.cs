using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))]
public class EnemyAnimator : MonoBehaviour
{
    Animator animator;
    Rigidbody rb;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        animator.applyRootMotion = false;
    }

    void Update()
    {
        // Horizontal speed only (no jumping noise)
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;

        animator.SetFloat("Speed", speed);
    }

    public void TriggerAttack()
    {
        animator.SetTrigger("AttackTrigger");
    }

    public void SetAttacking(bool value)
    {
        animator.SetBool("IsAttacking", value);
    }

    public void Die()
    {
        animator.SetBool("IsDead", true);
    }
}
