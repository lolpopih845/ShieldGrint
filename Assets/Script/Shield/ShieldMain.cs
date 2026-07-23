using System;
using System.Collections;
using UnityEngine;

public enum ShieldAction
{
    Bash, Spin, BigBash
}

[RequireComponent(typeof(Animator))]

public class ShieldMain : MonoBehaviour
{
    [SerializeField] private PlayerInput input;
    [SerializeField] private Transform playerSprT;
    [SerializeField] private ShieldStatSO shieldStat;
    [SerializeField] private ShieldActionEventSO shieldActionEvent;
    [SerializeField] private EventSO playerHitEvent;
    [SerializeField] private IntEventSO deflectEvent;
    [SerializeField] private ParticleSystem smallBashEffect;
    [SerializeField] private ParticleSystem bigBashEffect;
    [SerializeField] private ParticleSystem deflectEffect;

    public BoxCollider2D col { get; private set; }
    private Animator animator;
    public float angle { get; private set; }
    private float distance_offset = 0f;
    private bool onAction;
    private Coroutine currentAction = null;
    public bool Bashing { get; private set; } = false;
    public bool OnDamage { get; private set; } = false;

    void Awake()
    {
        GameState.Shield = this;
        animator = GetComponent<Animator>();
        col = GetComponent<BoxCollider2D>();
        col.size = shieldStat.normal_col_size;
    }

    void OnEnable()
    {
        shieldActionEvent.Register(HandleActionEvent);
        playerHitEvent.Register(OnHit);
        deflectEvent.Register(OnDeflect);
    }

    void OnDisable()
    {
        shieldActionEvent.Unregister(HandleActionEvent);
        playerHitEvent.Unregister(OnHit);
        deflectEvent.Unregister(OnDeflect);
    }


    void Update()
    {
        if (GameState.GameEnd) return;
        if (!OnDamage)
        {
            if (!onAction)
            {
                float new_angle = Mathf.Atan2(input.LookInput.y, input.LookInput.x) * Mathf.Rad2Deg;
                angle = Mathf.MoveTowardsAngle(angle, new_angle, shieldStat.RotateSpeed * Time.deltaTime);
            }

            transform.rotation = Quaternion.Euler(0, 0, angle);
            LerpingPlayer();
        }

    }

    void LerpingPlayer()
    {
        Vector2 targetPos = (Vector2)playerSprT.position + (Vector2)(Quaternion.Euler(0, 0, angle) * Vector2.right) * (shieldStat.ShieldDistance + distance_offset);
        transform.position = Vector2.Lerp(
            transform.position,
            targetPos,
            shieldStat.LerpSpeed * Time.deltaTime
        );
    }

    void HandleActionEvent(ShieldAction shieldAction)
    {
        onAction = true;
        switch (shieldAction)
        {
            case ShieldAction.Bash:
                currentAction = StartCoroutine(ShieldBash());
                break;
            case ShieldAction.Spin:
                currentAction = StartCoroutine(ShieldSpin());
                break;
            case ShieldAction.BigBash:
                currentAction = StartCoroutine(ShieldBigBash());
                break;
            default:
                break;
        }
    }

    IEnumerator ShieldBash()
    {
        distance_offset = -0.25f;
        smallBashEffect.Play();
        yield return new WaitForSeconds(0.25f);
        Bashing = true;
        distance_offset = 0.25f;
        yield return new WaitForSeconds(0.25f);
        distance_offset = 0;
        yield return new WaitForSeconds(0.15f);
        Bashing = false;
        onAction = false;
    }

    IEnumerator ShieldSpin()
    {
        float t = shieldStat.spinDuration;
        float speed = shieldStat.spinstartSpeed;
        while (t > 0)
        {
            angle += speed * Time.deltaTime;
            speed = Mathf.MoveTowards(speed, 0, shieldStat.spinDuration);
            t -= Time.deltaTime;
            transform.position = (Vector2)playerSprT.position + (Vector2)(Quaternion.Euler(0, 0, angle) * Vector2.right) * (shieldStat.ShieldDistance + distance_offset);
            yield return null;
        }
        angle = Mathf.Atan2(input.LookInput.y, input.LookInput.x) * Mathf.Rad2Deg;
        onAction = false;
    }

    IEnumerator ShieldBigBash()
    {
        distance_offset = -0.5f;
        yield return new WaitForSeconds(0.4f);
        col.size = shieldStat.enlarge_col_size;
        Bashing = true;
        bigBashEffect.Play();
        distance_offset = 0.5f;
        yield return new WaitForSeconds(0.4f);
        distance_offset = 0;
        yield return new WaitForSeconds(0.2f);
        col.size = shieldStat.normal_col_size;
        Bashing = false;
        onAction = false;
    }

    void OnHit()
    {
        if (currentAction != null)
        {
            StopCoroutine(currentAction);
            currentAction = null;
        }
        transform.SetPositionAndRotation(playerSprT.position + new Vector3(shieldStat.ShieldDistance, 0), Quaternion.identity);
        animator.CrossFade("PlayerDown", 0f);
        onAction = true;
        OnDamage = true;
        Invoke(nameof(BackToDefault), 3.2f);
    }

    void BackToDefault()
    {
        onAction = false;
        OnDamage = false;
        animator.CrossFade("Default", 0f);
    }

    void OnDeflect(int crit)
    {
        var emission = deflectEffect.emission;
        ParticleSystem.Burst burst = emission.GetBurst(0);
        if (crit > 0)
        {
            burst.count = 10;
        }
        else
        {
            burst.count = 5;
        }
        emission.SetBurst(0, burst);
        deflectEffect.Play();
    }

}
