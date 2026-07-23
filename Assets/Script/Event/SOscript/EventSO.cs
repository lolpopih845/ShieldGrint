using System;
using UnityEngine;

public class EventSO<T1, T2> : ScriptableObject
{
    private event Action<T1, T2> Listeners;
    public void Raise(T1 data, T2 data2) => Listeners?.Invoke(data, data2);
    public void Register(Action<T1, T2> action) => Listeners += action;
    public void Unregister(Action<T1, T2> action) => Listeners -= action;
}

public class EventSO<T> : ScriptableObject
{
    private event Action<T> Listeners;
    public void Raise(T data) => Listeners?.Invoke(data);
    public void Register(Action<T> action) => Listeners += action;
    public void Unregister(Action<T> action) => Listeners -= action;
}

[CreateAssetMenu(menuName = "Event/Event")]
public class EventSO : ScriptableObject
{
    private event Action Listeners;
    [ContextMenu("Raise Event")]
    public void Raise() => Listeners?.Invoke();
    public void Register(Action action) => Listeners += action;
    public void Unregister(Action action) => Listeners -= action;
}
