using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class PlayerSlideState : BaseState<PlayerContext>
{
    public PlayerSlideState(PlayerContext context) : base(context) { }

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

        ctx.Move(ctx.slideSpeed);

        // End slide when slowing down
        if (ctx.rb.linearVelocity.magnitude < ctx.sprintSpeed * 0.6f)
            ctx.stateMachine.ChangeState(new PlayerCrouchState(ctx));

        // Stop sliding if you release crouch
        if (!ctx.CrouchHeld)
            ctx.stateMachine.ChangeState(new PlayerIdleState(ctx));
    }
}
