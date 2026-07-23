using UnityEngine;
using AYellowpaper.SerializedCollections;
using EnemyECS;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine.InputSystem;

public class ShopMain : MonoBehaviour
{
    [Header("Currency")]
    [SerializeField] private IntVariable Coin;
    [SerializeField] private FloatVariable Soul;

    [Header("Enemy/Shop SO")]
    [SerializeField] private ShopSO shopStat;
    [SerializedDictionary]
    public SerializedDictionary<EnemyType, EnemyStatSO> enemyStat;
    [SerializedDictionary]
    public SerializedDictionary<EnemyType, EnemyLevelSO> enemyLevel;
    [SerializedDictionary]
    public SerializedDictionary<EnemyType, EnemyGainSO> enemyGains;
    [SerializedDictionary]
    public SerializedDictionary<EnemyType, ShopRateSO> shopRate;

    [Header("UIReference")]
    [SerializeField] private UpgradeCard upgradeCard;
    [SerializeField] private TMP_Text rerollT;


    [Header("Coin Particle Stuff")]
    [SerializeField] private ParticleEventSO coinFallEvent;
    [SerializeField] private EventSO playerHitEvent;
    private readonly List<UpgradeCard> upgradeCardsList = new();
    private readonly List<UpgradeCard> upgradeCardsBins = new();

    private int rerollCost;
    private int currentRerollCost = 0;

    private Action<int, EnemyType, EnemyStat> upgradeCallback;

    void Awake()
    {
        ShopUtils.InformStat(enemyStat, enemyGains, shopRate, shopStat);
    }

    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            upgradeCardsList.Add(Instantiate(upgradeCard, transform).Create(upgradeCallback));
        }
        rerollCost = shopStat.startRerollCost;
        Reroll();
    }

    void OnEnable()
    {
        upgradeCallback += OnUpgrade;
        playerHitEvent.Register(LoseCoinHit);
    }

    void OnDisable()
    {
        upgradeCallback -= OnUpgrade;
        playerHitEvent.Unregister(LoseCoinHit);
    }

    private void OnUpgrade(int order, EnemyType type, EnemyStat stat)
    {
        int cost;
        if (enemyLevel[type].Unlock) cost = ShopUtils.CalculateCost(type, stat, enemyLevel[type]);
        else cost = shopStat.UnlockCost;

        if (Coin.Value < cost) return;
        Coin.Value -= cost;

        // Check Unlock
        if (!enemyLevel[type].Unlock)
        {
            enemyLevel[type].Unlock = true;
            return;
        }

        // Stat Upgrade
        enemyLevel[type].level[stat]++;
        if (stat == EnemyStat.SpawnRate) enemyLevel[type].level[stat + 1]++;

        enemyLevel[type].CoinDropMin += enemyGains[type].Coin_per_level[stat] * shopStat.coinMinPerc;
        enemyLevel[type].CoinDropMax += enemyGains[type].Coin_per_level[stat] * shopStat.coinMaxPerc;
        enemyLevel[type].Soul += enemyGains[type].Soul_per_level[stat] / 100;

        // Remove Card
        upgradeCardsList[order].Remove();
        upgradeCardsBins.Add(upgradeCardsList[order]);
        upgradeCardsList.RemoveAt(order);
        for (int i = 0; i < upgradeCardsList.Count; i++) upgradeCardsList[i].Reorder(i);

        // Check Bonus
        if (upgradeCardsList.Count == 0)
        {
            for (int i = 0; i < (int)EnemyType.Count; i++)
            {
                enemyLevel[(EnemyType)i].CoinDropMin += shopStat.coinBonus * shopStat.coinMinPerc;
                enemyLevel[(EnemyType)i].CoinDropMax += shopStat.coinBonus * shopStat.coinMaxPerc;
                currentRerollCost = 0;
                rerollT.text = $"{currentRerollCost} Coins";
            }
        }
        else if (upgradeCardsList.Count == 2)
        {
            for (int i = 0; i < (int)EnemyType.Count; i++)
            {
                enemyLevel[(EnemyType)i].Soul += 0.1f;
            }
        }

        GameState.UpgradeBought++;
    }

    private void RestockUpgradeCard()
    {
        for (int i = 0; i < upgradeCardsList.Count; i++) upgradeCardsList[i].Remove();
        upgradeCardsList.AddRange(upgradeCardsBins);
        upgradeCardsBins.Clear();

        for (int i = 0; i < 5; i++)
        {
            (EnemyType, EnemyStat) pick = ShopUtils.ChooseUpgrade(enemyLevel);
            upgradeCardsList[i].Init(i, pick.Item1, pick.Item2);
        }
    }

    public void Reroll()
    {
        if (Coin.Value < currentRerollCost) return;
        RestockUpgradeCard();
        Coin.Value -= currentRerollCost;
        if (currentRerollCost != 0) rerollCost += shopStat.RerollInflation;
        currentRerollCost = rerollCost;
        rerollT.text = $"{currentRerollCost} Coins";
    }

    private void LoseCoinHit()
    {
        int particle_coin = Mathf.Max(Mathf.Min(Coin.Value / 10, 50), 1);
        Coin.Value /= 2;
        coinFallEvent.Raise(new ParticlePayload(
            ParticleType.CoinFall, GameState.Player.transform.position,
            Color.yellow, (particle_coin, particle_coin), (1, 1)
        ));
    }
}