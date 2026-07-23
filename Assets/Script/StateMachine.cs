using System;
using UnityEngine;
public class StateMachine
{
    public IState CurrentState { get; private set; }
    public event Action<IState> OnStateEntered;
    public event Action<IState> OnStateExited;

    public void ChangeState(IState newState)
    {
        if (CurrentState != null)
        {
            CurrentState.Exit();
            OnStateExited?.Invoke(CurrentState);
        }

        CurrentState = newState;

        if (CurrentState != null)
        {
            CurrentState.Enter();
            OnStateEntered?.Invoke(CurrentState);
        }
    }

    public void Update()
    {
        CurrentState?.Update();
    }
    public bool IsInState<T>() where T : IState
    {
        return CurrentState is T;
    }

}
