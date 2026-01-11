using UnityEngine;

public class PlayerSprintState : BaseState<PlayerContext>
{
    public PlayerSprintState(PlayerContext context) : base(context) { }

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
        ctx.Move(ctx.sprintSpeed);

        if (!ctx.SprintHeld)
            ctx.stateMachine.ChangeState(new PlayerWalkState(ctx));

        if (ctx.CrouchHeld && ctx.ShouldSlide())
            ctx.stateMachine.ChangeState(new PlayerSlideState(ctx));
    }
}
