using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/SO/Float")]

public class FloatVariable : RuntimeScriptableObject
{
    [SerializeField] private float initValue;
    [SerializeField] private float value;

    public event Action<float> OnValueChanged;

    public float Value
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