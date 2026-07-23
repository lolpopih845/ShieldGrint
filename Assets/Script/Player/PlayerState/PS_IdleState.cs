using System;
using UnityEngine;

public class PS_IdleState : IState
{
    PlayerMain playerMain;
    public PS_IdleState(PlayerMain player)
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
        playerMain.animator.SetFloat("Horizon", 0);
        if (playerMain.input.MoveInput != Vector2.zero)
            playerMain.ChangeState<PS_MoveState>();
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