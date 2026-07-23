using System;
using UnityEngine;

public class PS_DashState : IState
{
    PlayerMain playerMain;
    float dash_time = 0;
    public PS_DashState(PlayerMain player)
    {
        playerMain = player;
    }

    public void Enter()
    {
        playerMain.animator.CrossFade("PlayerDodge2", 0.1f);
        playerMain.ResetActionCD(InputActionType.Dash);
        // Add stat
        playerMain.input.inputEvent.Register(HandleInput);
        dash_time = 1.05f;
        playerMain.SetIFrame(1f);
        if (playerMain.input.MoveInput.magnitude > 0) playerMain.RB2.AddForce(playerMain.input.MoveInput * 5, ForceMode2D.Impulse);
        else playerMain.RB2.AddForce(playerMain.input.LookInput * playerMain.stat.Dashspeed, ForceMode2D.Impulse);
    }

    public void Exit()
    {
        playerMain.input.inputEvent.Unregister(HandleInput);
    }

    public void Update()
    {
        dash_time -= Time.deltaTime;
        playerMain.RB2.linearVelocity -= 1.5f * playerMain.stat.Dashspeed * Time.deltaTime * playerMain.RB2.linearVelocity.normalized;
        if (dash_time <= 0.75f && playerMain.input.isDashHeld)
        {
            playerMain.animator.CrossFade("Sliding Tree", 0.3f);
            playerMain.ChangeState<PS_SlideState>();
        }
        else if (dash_time <= 0)
            playerMain.ChangeState<PS_MoveState>();
    }
    private void HandleInput(BufferedInput input)
    {
        if (input.Action == InputActionType.Jump && playerMain.GetActionCD(input.Action) <= 0)
        {
            playerMain.ChangeState<PS_AirState>();
            playerMain.ResetActionCD(InputActionType.Jump);
        }
        else if (input.Action == InputActionType.Skill1 && playerMain.GetActionCD(input.Action) <= 0)
        {
            playerMain.shieldActionEvent.Raise(ShieldAction.BigBash);
            playerMain.ResetActionCD(InputActionType.Skill1);
        }
        else if (input.Action == InputActionType.Skill2 && playerMain.GetActionCD(input.Action) <= 0)
        {
            playerMain.shieldActionEvent.Raise(ShieldAction.Spin);
            playerMain.ResetActionCD(InputActionType.Skill2);
        }
    }
}