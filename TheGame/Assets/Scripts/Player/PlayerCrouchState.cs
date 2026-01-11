using UnityEngine;

public class PlayerCrouchState : BaseState<PlayerContext>
{
    public PlayerCrouchState(PlayerContext context) : base(context) { }

    public override void Enter()
    {
        ctx.StartCrouch();
    }

    public override void Exit()
    {
        ctx.StopCrouch();
    }

    public override void Update()
    {
        if (!ctx.IsGrounded)
        {
            ctx.stateMachine.ChangeState(new PlayerAirState(ctx));
            return;
        }

        ctx.Move(ctx.crouchSpeed);

        if (!ctx.CrouchHeld)
        {
            ctx.stateMachine.ChangeState(new PlayerIdleState(ctx));
        }

        if (ctx.CrouchHeld && ctx.ShouldSlide())
        {
            ctx.stateMachine.ChangeState(new PlayerSlideState(ctx));
        }
    }
}
