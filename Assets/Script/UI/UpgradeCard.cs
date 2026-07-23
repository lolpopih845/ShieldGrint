using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EnemyECS;
using System;
using AYellowpaper.SerializedCollections;
using System.Collections;
using DG.Tweening;

[RequireComponent(typeof(RectTransform))]
public class UpgradeCard : MonoBehaviour
{
    [Header("EnemyData")]
    [SerializedDictionary]
    public SerializedDictionary<EnemyType, EnemyLevelSO> enemyLevel;

    [SerializedDictionary]
    public SerializedDictionary<EnemyType, Sprite> enemySprite;

    [Header("UI Reference")]
    [SerializeField] private Image enemySpriteI;
    [SerializeField] private TMP_Text titleT;
    [SerializeField] private TMP_Text subtitleT;
    [SerializeField] private TMP_Text costT;

    [Header("Coin")]
    [SerializeField] private IntVariable Coin;

    [Header("Tween")]
    [SerializeField] private float TweenDuration = 0.5f;
    [SerializeField] private float ReorderDelay = 1.5f;
    private RectTransform rect;
    private bool buyable = false;
    private int cost = 999999;
    private EnemyType type;
    private EnemyStat stat;
    private Coroutine currentReorderCoroutine;
    private Tween currentReorderTween;

    private int order;
    private Action<int, EnemyType, EnemyStat> upgradeCallback;
    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    void OnEnable()
    {
        Coin.OnValueChanged += CoinCostColorCheck;
    }

    void OnDisable()
    {
        Coin.OnValueChanged -= CoinCostColorCheck;
    }

    public UpgradeCard Create(Action<int, EnemyType, EnemyStat> upgradeCallback)
    {
        this.upgradeCallback = upgradeCallback;
        return this;
    }
    public void Init(int order, EnemyType type, EnemyStat stat)
    {
        this.order = order;
        this.type = type;
        this.stat = stat;
        ChangeTextAndCost();
        // ResetPos and Transition (Change PivotY -2 + 1.25*order)
        StartCoroutine(SendingIn());

    }

    private IEnumerator SendingIn()
    {
        buyable = false;
        rect.pivot = new Vector2(-0.75f, -2 + 1.25f * order);
        yield return new WaitForSeconds(order * 0.1f);
        rect.DOPivotX(0.5f, TweenDuration);
        yield return new WaitForSeconds(TweenDuration);
        buyable = true;
    }

    private void ChangeTextAndCost()
    {
        enemySpriteI.sprite = enemySprite[type];
        if (!enemyLevel[type].Unlock)
        {
            titleT.text = $"Unlock {type}";
            subtitleT.text = "";
        }
        else
        {
            titleT.text = ShopUtils.AssignTitleText(stat, enemyLevel[type].level[stat]);
            subtitleT.text = ShopUtils.AssignSubtitleText(type, stat);
        }
        cost = ShopUtils.CalculateCost(type, stat, enemyLevel[type]);
        CoinCostColorCheck(Coin.Value);
        costT.text = $"{cost} Coins";
    }

    private void CoinCostColorCheck(int coin)
    {
        if (coin >= cost)
        {
            costT.color = Color.green;
            buyable = true;
        }
        else
        {
            costT.color = Color.red;
            buyable = false;
        }
    }

    public void TryBuy()
    {
        if (Coin.Value < cost || !buyable) return;
        upgradeCallback.Invoke(order, type, stat);
    }

    public void Reorder(int order)
    {
        this.order = order;
        ChangeTextAndCost();
        if (currentReorderCoroutine != null) StopCoroutine(currentReorderCoroutine);
        currentReorderCoroutine = StartCoroutine(ReorderTween());
    }

    private IEnumerator ReorderTween()
    {
        yield return new WaitForSeconds(ReorderDelay);
        if (currentReorderTween != null && currentReorderTween.IsActive()) currentReorderTween.Kill();
        currentReorderTween = rect.DOPivotY(-2 + 1.25f * order, TweenDuration);
    }
    public void Remove()
    {
        buyable = false;
        rect.DOPivotX(-0.75f, TweenDuration);
    }
}