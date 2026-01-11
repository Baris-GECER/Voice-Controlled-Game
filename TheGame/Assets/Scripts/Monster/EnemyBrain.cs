using UnityEngine;

public class EnemyBrain : MonoBehaviour
{
    public float preferredDistance = 2f;
    public float retreatDistance = 1f;

    EnemyPerception perception;
    EnemyMovement movement;
    EnemyAttack attack;
    EnemyAnimator enemyAnimator;

    void Awake()
    {
        perception = GetComponent<EnemyPerception>();
        movement = GetComponent<EnemyMovement>();
        attack = GetComponent<EnemyAttack>();
        enemyAnimator = GetComponent<EnemyAnimator>();
    }

    void FixedUpdate()
    {
        if (!perception.CanSeePlayer)
        {
            movement.Stop();
            enemyAnimator.SetAttacking(false);
            return;
        }

        float d = perception.DistanceToPlayer;
        Vector3 dir = perception.DirectionToPlayer;

        if (d > preferredDistance)
        {
            enemyAnimator.SetAttacking(false);
            movement.Move(dir);
        }
        else if (d < retreatDistance)
        {
            enemyAnimator.SetAttacking(false);
            movement.Move(-dir);
        }
        else
        {
            movement.Stop();
            enemyAnimator.SetAttacking(true);
            attack.TryAttack();
        }
    }
}
