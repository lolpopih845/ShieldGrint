using System;
using UnityEngine;

public class ParticleBase : MonoBehaviour
{
    public ParticleType type;
    protected Action<ParticleBase> callback;

    public virtual ParticleBase Init(ParticleType type, ParticlePayload payload, Action<ParticleBase> callback)
    {
        this.type = type;
        this.callback = callback;
        return this;
    }

    protected void ToRelease()
    {
        callback?.Invoke(this);
    }
}