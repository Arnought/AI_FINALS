using UnityEngine;
using UnityEngine.AI;

public class PatrolState : State
{
    private NavMeshAgent agent;
    private Transform[] patrolPoints;
    private int idx = 0;

    public PatrolState(GameObject owner, StateMachine sm, Transform[] patrolPoints) : base(owner, sm)
    {
        this.agent = owner.GetComponent<NavMeshAgent>();
        this.patrolPoints = patrolPoints;
    }

    public override void Enter()
    {
        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            idx = 0;
            agent.SetDestination(patrolPoints[idx].position);
        }
    }

    public override void Tick()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            idx = (idx + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[idx].position);
        }
    }

    public override void Exit()
    {
        agent.ResetPath();
    }
}
