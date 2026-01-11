using UnityEngine;

public abstract class BaseState<Tcontext>
{
    protected Tcontext ctx;

    public BaseState(Tcontext context)
    {
        ctx = context;
    }

    public abstract void Enter();
    public abstract void Exit();
    public abstract void Update();

}
