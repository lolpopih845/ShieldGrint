using System;
using UnityEngine;

public enum ParticleType
{
    Damage, Coin, CoinFall, Soul, Count
}

public struct ParticlePayload
{
    public ParticleType type;
    public Vector3 pos;
    public Color color;
    public (int, int) amount;
    public (float, float) size;

    public ParticlePayload(ParticleType type, Vector3 pos, Color color, (int, int) amount, (float, float) size)
    {
        this.type = type;
        this.pos = pos;
        this.color = color;
        this.amount = amount;
        this.size = size;
    }
}

[CreateAssetMenu(menuName = "Data/Particle")]
public class ParticleSO : ScriptableObject
{
    public Color color;
    public int amountMin;
    public int amountMax;
    public float sizeMin;
    public float sizeMax;
}
