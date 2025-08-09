using UnityEngine;

public abstract class State
{
    protected readonly StateMachine stateMachine;
    protected readonly GameObject owner;

    protected State(GameObject owner, StateMachine stateMachine)
    {
        this.owner = owner;
        this.stateMachine = stateMachine;
    }

    public virtual void Enter() { }
    public virtual void Tick() { }
    public virtual void Exit() { }
}
