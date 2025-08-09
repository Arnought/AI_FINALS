using UnityEngine;

public class AttackState : State
{
    private float attackCooldown = 1.0f;
    private float lastAttack;

    private IDamageable targetDamageable;
    private Transform targetTransform;
    private float attackRange = 2.0f;
    private int damage = 10;

    public AttackState(GameObject owner, StateMachine sm, Transform target) : base(owner, sm)
    {
        targetTransform = target;
        targetDamageable = target?.GetComponent<IDamageable>();
    }

    public override void Tick()
    {
        if (targetTransform == null) return;

        float dist = Vector3.Distance(owner.transform.position, targetTransform.position);
        if (dist > attackRange)
        {
            stateMachine.ChangeState(new ChaseState(owner, stateMachine, targetTransform));
            return;
        }

        if (Time.time - lastAttack > attackCooldown)
        {
            lastAttack = Time.time;
            targetDamageable?.TakeDamage(damage);
        }
    }
}
