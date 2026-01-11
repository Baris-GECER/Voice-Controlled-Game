using UnityEngine;

public abstract class EnemyAttack : MonoBehaviour
{
    public float attackCooldown = 1.2f;
    protected float lastAttackTime;

    protected EnemyAnimator enemyAnimator;

    protected virtual void Awake()
    {
        enemyAnimator = GetComponent<EnemyAnimator>();
    }

    public void TryAttack()
    {
        if (Time.time - lastAttackTime < attackCooldown)
            return;

        lastAttackTime = Time.time;

        // Play animation (visual only)
        enemyAnimator?.TriggerAttack();

        //  ACTUAL ATTACK HAPPENS HERE
        PerformAttack();
    }

    protected abstract void PerformAttack();
}
