using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

public class PlayerIdleState : BaseState<PlayerContext>
{
    public PlayerIdleState(PlayerContext context) : base(context) { }

    public override void Enter() { }

    public override void Exit() { }

    public override void Update()
    {
        if (!ctx.IsGrounded)
        {
            ctx.stateMachine.ChangeState(new PlayerAirState(ctx));
            return;
        }

        if (ctx.JumpPressed && ctx.IsGrounded)
        {
            ctx.Jump();
            return;
        }

        if (ctx.MoveInput.magnitude > 0.1f)
        {
            if (ctx.SprintHeld)
                ctx.stateMachine.ChangeState(new PlayerSprintState(ctx));
            else
                ctx.stateMachine.ChangeState(new PlayerWalkState(ctx));
            return;
        }

        if (ctx.CrouchHeld)
        {
            ctx.stateMachine.ChangeState(new PlayerCrouchState(ctx));
        }
    }
}
