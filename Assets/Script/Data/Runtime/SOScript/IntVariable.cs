using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/SO/Int")]

public class IntVariable : RuntimeScriptableObject
{
    [SerializeField] private int initValue;
    [SerializeField] private int value;

    public event Action<int> OnValueChanged;

    public int Value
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