using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

public class PlayerWalkState : BaseState<PlayerContext>
{
    public PlayerWalkState(PlayerContext context) : base(context) { }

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

        ctx.Move(ctx.walkSpeed);

        if (ctx.MoveInput.magnitude < 0.1f)
            ctx.stateMachine.ChangeState(new PlayerIdleState(ctx));

        if (ctx.SprintHeld)
            ctx.stateMachine.ChangeState(new PlayerSprintState(ctx));

        if (ctx.CrouchHeld)
            ctx.stateMachine.ChangeState(new PlayerCrouchState(ctx));
    }
}
