using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/SO/Vector")]

public class VectorVariable : RuntimeScriptableObject
{
    [SerializeField] private Vector3 initValue;
    [SerializeField] private Vector3 value;

    public event Action<Vector3> OnValueChanged;

    public Vector3 Value
    {
        get => value;
        set
        {
            if (this.value == value) return;
            this.value = value;
            OnValueChanged?.Invoke(value);
        }
    }

    protected override void OnReset()
    {
        Value = initValue;
    }
}