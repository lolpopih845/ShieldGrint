using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(InputBuffer))]
public class PlayerInput : MonoBehaviour
{
    public InputEventSO inputEvent;
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    private InputBuffer inputBuffer;
    private PlayerInputActions inputActions;
    public bool isDashHeld { get; private set; }

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        inputBuffer = GetComponent<InputBuffer>();
    }

    private void OnEnable()
    {
        inputActions.Enable();

        inputActions.Player.Move.performed += c => MoveInput = c.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += _ => MoveInput = Vector2.zero;
        inputActions.Player.Jump.performed += _ => BufferAction(InputActionType.Jump);
        inputActions.Player.Dash.performed += _ =>
        {
            isDashHeld = true;
            BufferAction(InputActionType.Dash);
        };
        inputActions.Player.Dash.canceled += _ => isDashHeld = false;
        inputActions.Player.Skill1.performed += _ => BufferAction(InputActionType.Skill1);
        inputActions.Player.Skill2.performed += _ => BufferAction(InputActionType.Skill2);
    }

    private void OnDisable()
    {
        inputActions.Player.Move.performed -= c => MoveInput = c.ReadValue<Vector2>();
        inputActions.Player.Move.canceled -= _ => MoveInput = Vector2.zero;
        inputActions.Player.Jump.performed -= _ => BufferAction(InputActionType.Jump);
        inputActions.Player.Dash.performed -= _ =>
        {
            isDashHeld = false;
            BufferAction(InputActionType.Dash);
        };
        inputActions.Player.Skill1.performed -= _ => BufferAction(InputActionType.Skill1);
        inputActions.Player.Skill2.performed -= _ => BufferAction(InputActionType.Skill2);

        inputActions.Disable();
    }

    private void BufferAction(InputActionType action)
    {
        inputBuffer.Buffer(new BufferedInput
        {
            Action = action,
            MoveDirection = MoveInput.normalized,
            AimDirection = LookInput.normalized,
            Timestamp = Time.time,
        });
    }

    void Update()
    {
        LookInput = (Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - transform.position).normalized;
        if (inputBuffer.Consume(InputActionType.Jump, out BufferedInput jump))
            inputEvent.Raise(jump);
        if (inputBuffer.Consume(InputActionType.Dash, out BufferedInput dash))
            inputEvent.Raise(dash);
        if (inputBuffer.Consume(InputActionType.Skill1, out BufferedInput skill1))
            inputEvent.Raise(skill1);
        if (inputBuffer.Consume(InputActionType.Skill2, out BufferedInput skill2))
            inputEvent.Raise(skill2);
    }
}