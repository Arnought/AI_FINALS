using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public Transform[] patrolPoints;
    public Transform player;
    public float chaseDistance = 8f;
    public float attackDistance = 2.2f;

    private NavMeshAgent agent;
    private StateMachine sm;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        sm = new StateMachine();
    }

    private void Start()
    {
        if (patrolPoints != null && patrolPoints.Length > 0)
            sm.Initialize(new PatrolState(gameObject, sm, patrolPoints));
        else if (player != null)
            sm.Initialize(new ChaseState(gameObject, sm, player));
    }

    private void Update()
    {
        if (player == null) return;

        float d = Vector3.Distance(transform.position, player.position);

        if (d <= attackDistance)
        {
            if (!(sm.CurrentState is AttackState))
                sm.ChangeState(new AttackState(gameObject, sm, player));
        }
        else if (d <= chaseDistance)
        {
            if (!(sm.CurrentState is ChaseState))
                sm.ChangeState(new ChaseState(gameObject, sm, player));
        }
        else
        {
            if (!(sm.CurrentState is PatrolState))
                sm.ChangeState(new PatrolState(gameObject, sm, patrolPoints));
        }

        sm.Tick();
    }
}
