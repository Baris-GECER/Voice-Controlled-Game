using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class PlayerAirState : BaseState<PlayerContext>
{
    public PlayerAirState(PlayerContext context) : base(context) { }

    public override void Enter()
    {
        // If jump was pressed the moment we entered
        if (ctx.JumpPressed && ctx.IsGrounded)
        {
            ctx.Jump();
        }
    }

    public override void Exit() { }

    public override void Update()
    {
        // Air movement
        ctx.Move(ctx.walkSpeed);

        // Landed?
        if (ctx.IsGrounded)
        {
            if (ctx.CrouchHeld)
                ctx.stateMachine.ChangeState(new PlayerCrouchState(ctx));
            else if (ctx.MoveInput.magnitude > 0.1f)
                ctx.stateMachine.ChangeState(new PlayerWalkState(ctx));
            else
                ctx.stateMachine.ChangeState(new PlayerIdleState(ctx));
        }
    }
}
