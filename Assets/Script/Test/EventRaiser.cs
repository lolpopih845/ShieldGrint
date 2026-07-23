using UnityEngine;

public class EventRaiser : MonoBehaviour
{
    [SerializeField] private EventSO channel;
    // [SerializeField] private Vector3 pos;
    // [SerializeField] private Color color;
    // [SerializeField] private int amountMin;
    // [SerializeField] private int amountMax;
    // [SerializeField] private float sizeMin;
    // [SerializeField] private float sizeMax;

    public void Raise()
    {
        // channel.Raise(new DamageParticlePayload(pos, color, (amountMin, amountMax), (sizeMin, sizeMax)));
        channel.Raise();
    }
}