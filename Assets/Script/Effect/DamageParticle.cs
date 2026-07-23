using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DamageParticle : ParticleBase
{
    [SerializeField] private float gravity = 0.4f;
    private SpriteRenderer sprRen;
    private float air_time = 2;
    private float dry_time = 3;
    private Vector3 velos;
    private bool isStain = false;

    void Awake()
    {
        sprRen = GetComponent<SpriteRenderer>();
    }

    public override ParticleBase Init(ParticleType type, ParticlePayload payload, Action<ParticleBase> callback)
    {
        base.Init(type, payload, callback);
        isStain = false;
        velos = Vector3.zero;

        velos = new Vector3(UnityEngine.Random.Range(-2f, 2f), UnityEngine.Random.Range(2f, 2.5f));
        sprRen.color = payload.color;

        float size = UnityEngine.Random.Range(payload.size.Item1, payload.size.Item2);
        transform.localScale = new Vector3(size, size, 1f);
        air_time = UnityEngine.Random.Range(0.75f, 1.25f);
        dry_time = UnityEngine.Random.Range(5f, 10f);
        return this;
    }

    void Update()
    {
        air_time -= Time.deltaTime;
        if (!isStain)
        {
            transform.position += velos * Time.deltaTime;
            velos.y -= Time.deltaTime * gravity;
            velos.x = Mathf.MoveTowards(velos.x, 0, 1f * Time.deltaTime);

            if (air_time <= 0)
            {
                isStain = true;
                transform.localScale = new Vector2(transform.localScale.x * 2.5f, transform.localScale.y * 2.5f);
            }
        }
        else
        {
            if (air_time < -dry_time * 2 / 3) transform.localScale = Vector2.MoveTowards(transform.localScale, Vector2.zero, dry_time * 1 / 3 * Time.deltaTime);
            if (air_time < -dry_time * 1 / 3) sprRen.color = Color.Lerp(sprRen.color, new Color(0.1f, 0.1f, 0.1f, 0f), dry_time * Time.deltaTime);
            if (air_time < -dry_time) ToRelease();
        }
    }

}
