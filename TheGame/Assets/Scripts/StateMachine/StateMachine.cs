using UnityEngine;

public class StateMachine<TContext>
{
    private BaseState<TContext> currentState;
    private TContext context;

    public StateMachine(TContext ctx)
    {
        this.context = ctx;
    }


    public void ChangeState(BaseState<TContext> nextState)
    {
        currentState?.Exit();
        currentState = nextState;
        currentState.Enter();
    }

    public void UpdateState()
    {
        currentState?.Update();
    }

    public TContext GetContext() => context;



}
