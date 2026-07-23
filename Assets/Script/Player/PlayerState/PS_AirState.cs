using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class PS_AirState : IState
{
    float air_time = 0;
    PlayerMain playerMain;
    public PS_AirState(PlayerMain player)
    {
        playerMain = player;
    }

    public void Enter()
    {
        playerMain.ResetActionCD(InputActionType.Jump);

        playerMain.SetIFrame(1f);
        playerMain.input.inputEvent.Register(HandleInput);
        playerMain.animator.CrossFade("PlayerJump", 0.1f);
        air_time = 0.95f;
    }

    public void Exit()
    {

        playerMain.input.inputEvent.Unregister(HandleInput);
    }

    public void Update()
    {
        air_time -= Time.deltaTime;

        Vector2 move = playerMain.input.MoveInput;

        if (playerMain.RB2.linearVelocity.magnitude > 0.1f && move.magnitude > 0)
            playerMain.RB2.linearVelocity = Vector2.Lerp(playerMain.RB2.linearVelocity, move * playerMain.RB2.linearVelocity.magnitude, playerMain.stat.SlideDeacc * Time.fixedDeltaTime);

        if (air_time <= 0)
            playerMain.ChangeState<PS_MoveState>();
    }

    private void HandleInput(BufferedInput input)
    {
        if (input.Action == InputActionType.Dash && playerMain.GetActionCD(input.Action) <= 0 && air_time > 0.25f)
        {
            if (playerMain.input.MoveInput.magnitude > 0) playerMain.RB2.AddForce(playerMain.input.MoveInput * 5, ForceMode2D.Impulse);
            else playerMain.RB2.AddForce(playerMain.input.LookInput * playerMain.stat.Dashspeed, ForceMode2D.Impulse);
            playerMain.ChangeState<PS_SlideState>();
            playerMain.animator.CrossFade("Sliding Tree", 0.3f);
            playerMain.ResetActionCD(InputActionType.Dash);
        }
        else if (input.Action == InputActionType.Skill1 && playerMain.GetActionCD(input.Action) <= 0)
        {
            playerMain.shieldActionEvent.Raise(ShieldAction.Bash);
            playerMain.ResetActionCD(InputActionType.Skill1);
        }
        else if (input.Action == InputActionType.Skill2 && playerMain.GetActionCD(input.Action) <= 0)
        {
            playerMain.shieldActionEvent.Raise(ShieldAction.Spin);
            playerMain.ResetActionCD(InputActionType.Skill2);
        }
    }
}