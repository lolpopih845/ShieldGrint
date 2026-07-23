using System;
using UnityEngine;

public class PS_MoveState : IState
{
    PlayerMain playerMain;
    public PS_MoveState(PlayerMain player)
    {
        playerMain = player;
    }

    public void Enter()
    {
        playerMain.animator.CrossFade("Walking Tree", 0.1f);
        playerMain.input.inputEvent.Register(HandleInput);
    }

    public void Exit()
    {
        playerMain.input.inputEvent.Unregister(HandleInput);
    }

    public void Update()
    {
        Vector2 move = playerMain.input.MoveInput;


        playerMain.RB2.linearVelocity = move * Mathf.Max(playerMain.stat.Movespeed, playerMain.RB2.linearVelocity.magnitude);
        if (playerMain.RB2.linearVelocity.magnitude > playerMain.stat.Movespeed)
            playerMain.RB2.linearVelocity -= 2.5f * Time.deltaTime * playerMain.RB2.linearVelocity.normalized;
        playerMain.animator.SetFloat("Horizon", 1);

        if (move == Vector2.zero)
        {
            playerMain.ChangeState<PS_IdleState>();
        }
    }

    private void HandleInput(BufferedInput input)
    {
        if (input.Action == InputActionType.Jump && playerMain.GetActionCD(input.Action) <= 0)
        {
            playerMain.ChangeState<PS_AirState>();
            playerMain.ResetActionCD(InputActionType.Jump);
        }
        else if (input.Action == InputActionType.Dash && playerMain.GetActionCD(input.Action) <= 0)
        {
            playerMain.ChangeState<PS_DashState>();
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