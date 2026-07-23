using System;
using UnityEngine;

public class CoinParticle : ParticleBase
{
    [SerializeField] private float Speed;
    [SerializeField] private float SpinSpeed;
    [SerializeField] private IntVariable Coin;
    [SerializeField] private float CoinSpread;
    [SerializeField] private float gravity = 0.4f;
    [SerializeField] private bool FollowPlayer = true;
    [SerializeField] private float air_time = 2;

    private PlayerMain playerMain;
    private float angle = 0;
    private Vector3 velos;
    private bool isFalling = false;

    void Start()
    {
        playerMain = GameState.Player;
    }

    public override ParticleBase Init(ParticleType type, ParticlePayload payload, Action<ParticleBase> callback)
    {
        base.Init(type, payload, callback);
        isFalling = true;
        velos = Vector3.zero;
        velos = new Vector3(UnityEngine.Random.Range(-CoinSpread, CoinSpread), UnityEngine.Random.Range(2f, 2.5f));
        angle = 0;
        air_time = UnityEngine.Random.Range(0.75f, 1.25f);
        return this;
    }

    void Update()
    {
        if (isFalling)
        {
            air_time -= Time.deltaTime;
            transform.position += velos * Time.deltaTime;
            velos.y -= Time.deltaTime * gravity;
            velos.x = Mathf.MoveTowards(velos.x, 0, 1f * Time.deltaTime);

            if (air_time <= 0)
            {
                isFalling = false;
                if (!FollowPlayer) ToRelease();
            }
        }
        else if (FollowPlayer)
        {
            if (Vector2.Distance(transform.position, playerMain.transform.position) < 0.5f)
            {
                Coin.Value++;
                ToRelease();
            }
            else
            {
                // I give up
                transform.position = Vector2.MoveTowards(transform.position, playerMain.transform.position, Speed * Time.deltaTime);
            }
        }

        angle += Time.deltaTime * SpinSpeed;
        transform.rotation = Quaternion.Euler(0, angle, 0);

    }

}
