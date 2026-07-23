using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;


public class ParticleEffectCreator : MonoBehaviour
{
    [Header("Event")]
    [SerializedDictionary("Type", "Event")]
    public SerializedDictionary<ParticleType, ParticleEventSO> events;

    [Header("Prefab")]
    [SerializedDictionary("Type", "Prefab")]
    public SerializedDictionary<ParticleType, ParticleBase> prefabs;
    private readonly Dictionary<ParticleType, Stack<ParticleBase>> pool = new();

    [Header("Preallocate")]
    [SerializedDictionary("Type", "amount")]
    public SerializedDictionary<ParticleType, int> poolInitSize = new()
    {
        [ParticleType.Damage] = 200,
        [ParticleType.Coin] = 100,
        [ParticleType.CoinFall] = 100,
        [ParticleType.Soul] = 50,
    };

    private Action<ParticleBase> releaseCallback;

    private void Awake()
    {
        foreach (var (key, _) in prefabs)
        {
            pool[key] = new();

            int count = poolInitSize.TryGetValue(key, out int size) ? size : 0;

            for (int i = 0; i < count; i++)
            {
                ParticleBase particle = Instantiate(prefabs[key], transform);
                particle.gameObject.SetActive(false);
                pool[key].Push(particle);
            }
        }

    }

    void OnEnable()
    {
        for (int i = 0; i < (int)ParticleType.Count; i++)
        {
            events[(ParticleType)i].Register(SpawnParticle);
        }
        releaseCallback += Release;
    }

    void OnDisable()
    {
        for (int i = 0; i < (int)ParticleType.Count; i++)
        {
            events[(ParticleType)i].Unregister(SpawnParticle);
        }
        releaseCallback -= Release;
    }



    void SpawnParticle(ParticlePayload payload)
    {
        int spawnNo = UnityEngine.Random.Range(payload.amount.Item1, payload.amount.Item2);
        while (spawnNo > 0)
        {
            SpawnOne(payload);
            spawnNo--;
        }
    }

    void SpawnOne(ParticlePayload payload)
    {
        ParticleType type = payload.type;
        if (!pool.ContainsKey(type))
            pool[type] = new Stack<ParticleBase>();

        if (pool[type].Count == 0)
        {
            ParticleBase particle = Instantiate(prefabs[type], transform);
            particle.gameObject.SetActive(false);
            pool[type].Push(particle);
        }

        ParticleBase result = pool[type].Pop();
        result.transform.position = payload.pos;
        result.gameObject.SetActive(true);
        result.Init(type, payload, releaseCallback);
    }

    void Release(ParticleBase particle)
    {
        particle.gameObject.SetActive(false);
        pool[particle.type].Push(particle);
    }

}
