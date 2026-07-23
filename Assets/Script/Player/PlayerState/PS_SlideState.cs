using UnityEngine;

public class PS_SlideState : IState
{
    PlayerMain playerMain;
    public PS_SlideState(PlayerMain player)
    {
        playerMain = player;
    }

    public void Enter()
    {
        playerMain.col.offset = new Vector2(0f, 0f);
        playerMain.col.size = new Vector2(0.6f, 0.3f);
        playerMain.input.inputEvent.Register(HandleInput);

    }

    public void Exit()
    {
        playerMain.col.offset = new Vector2(0f, 0f);
        playerMain.col.size = new Vector2(0.6f, 0.6f);
        playerMain.input.inputEvent.Unregister(HandleInput);
    }

    public void Update()
    {
        Vector2 move = playerMain.input.MoveInput;
        playerMain.animator.SetFloat("Horizon", playerMain.input.MoveInput.x);
        playerMain.animator.SetFloat("Vertical", playerMain.input.MoveInput.y);

        if (playerMain.input.isDashHeld)
        {
            if (playerMain.RB2.linearVelocity.magnitude > 0.1f && move.magnitude > 0)
            {
                playerMain.RB2.linearVelocity = Vector2.Lerp(playerMain.RB2.linearVelocity, move * playerMain.RB2.linearVelocity.magnitude, 5 * Time.fixedDeltaTime);
                playerMain.RB2.linearVelocity -= playerMain.stat.SlideDeacc * Time.deltaTime * playerMain.RB2.linearVelocity.normalized;
            }
            else playerMain.ChangeState<PS_MoveState>();
        }
        else
        {
            playerMain.ChangeState<PS_MoveState>();
        }
    }

    private void HandleInput(BufferedInput input)
    {
        if (input.Action == InputActionType.Jump && playerMain.GetActionCD(input.Action) <= 0)
        {
            playerMain.ChangeState<PS_AirState>();
            playerMain.ResetActionCD(InputActionType.Jump);
            playerMain.ResetActionCD(InputActionType.Dash);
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