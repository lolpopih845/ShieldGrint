using System.Collections.Generic;
using UnityEngine;

public enum InputActionType
{
    Jump,
    Dash,
    Skill1,
    Skill2
}

public struct BufferedInput
{
    public InputActionType Action;
    public Vector2 MoveDirection;
    public Vector2 AimDirection;
    public float Timestamp;
}

public class InputBuffer : MonoBehaviour
{
    [SerializeField]
    private float bufferTime = 0.2f;

    private readonly List<BufferedInput> buffer = new();

    public void Buffer(BufferedInput input)
    {
        buffer.Add(new BufferedInput
        {
            Action = input.Action,
            MoveDirection = input.MoveDirection,
            AimDirection = input.AimDirection,
            Timestamp = Time.time
        });
    }

    public bool Consume(InputActionType action, out BufferedInput result)
    {
        Cleanup();
        result = default;

        for (int i = 0; i < buffer.Count; i++)
        {
            if (buffer[i].Action != action)
                continue;

            result = buffer[i];
            buffer.RemoveAt(i);
            return true;
        }
        return false;
    }

    private void Cleanup()
    {
        float now = Time.time;

        for (int i = buffer.Count - 1; i >= 0; i--)
        {
            if (now - buffer[i].Timestamp > bufferTime) buffer.RemoveAt(i);
        }
    }

    public void Clear()
    {
        buffer.Clear();
    }
}