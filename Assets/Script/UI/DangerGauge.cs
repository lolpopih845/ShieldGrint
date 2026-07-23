using UnityEngine;
using UnityEngine.UI;

public class DangerGauge : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private FloatVariable soul;
    [SerializeField] private EventSO playerHitEvent;
    [SerializeField] private GameObject WinScreen;
    // TODO : Hardcode
    private float SoulDepleteSpeed = 2.5f;
    private float SoulDepleteAddOnHit = 10f;
    private float SoulCurrentDepleteAdd = 0f;

    void OnEnable()
    {
        playerHitEvent.Register(OnPlayerHit);
    }

    void OnDisable()
    {
        playerHitEvent.Unregister(OnPlayerHit);
    }

    void Update()
    {
        if (SoulCurrentDepleteAdd > 0) SoulCurrentDepleteAdd = Mathf.MoveTowards(SoulCurrentDepleteAdd, 0, 5 * Time.deltaTime);
        if (soul.Value > 0) soul.Value -= Time.deltaTime * (SoulDepleteSpeed + SoulCurrentDepleteAdd);
        slider.value = soul.Value / 100;
        if (soul.Value >= 100)
        {
            FinishGame();
            enabled = false;
        }
    }
    void FinishGame()
    {
        GameState.GameEnd = true;
        WinScreen.SetActive(true);
    }

    void OnPlayerHit()
    {
        SoulCurrentDepleteAdd = SoulDepleteAddOnHit;
    }
}
