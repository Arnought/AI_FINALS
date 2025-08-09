using UnityEngine;
using UnityEngine.AI;

public class ChaseState : State
{
    private NavMeshAgent agent;
    private Transform target;

    public ChaseState(GameObject owner, StateMachine sm, Transform target) : base(owner, sm)
    {
        this.agent = owner.GetComponent<NavMeshAgent>();
        this.target = target;
    }

    public override void Enter()
    {
        agent.isStopped = false;
    }

    public override void Tick()
    {
        if (target != null)
        {
            agent.SetDestination(target.position);
        }
    }

    public override void Exit()
    {
        agent.ResetPath();
    }
}
