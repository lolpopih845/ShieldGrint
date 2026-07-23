using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]

[RequireComponent(typeof(PlayerInput))]
public class PlayerMain : MonoBehaviour
{
    [SerializeField] private GameObject PulseRing;

    [Header("Stat")]
    public PlayerStatSO stat;
    public ParticleSO damageParticleData;

    [Header("Event")]
    [SerializeField] private EventSO playerHitEvent;
    public ParticleEventSO damageParticleEvent;
    public ShieldActionEventSO shieldActionEvent;
    public BoxCollider2D col { get; private set; }
    public Rigidbody2D RB2 { get; private set; }
    public Animator animator { get; private set; }
    public PlayerInput input { get; private set; }
    private StateMachine SM;
    private Dictionary<Type, IState> states;
    private float IFrameTime = 0;

    // Runtime CD
    private Dictionary<InputActionType, float> actionCD;
    private void Awake()
    {
        GameState.Player = this;
        actionCD = new()
        {
            [InputActionType.Jump] = 0,
            [InputActionType.Dash] = 0,
            [InputActionType.Skill1] = 0,
            [InputActionType.Skill2] = 0
        };

        SM = new StateMachine();
        input = GetComponent<PlayerInput>();
        col = GetComponent<BoxCollider2D>();
        RB2 = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        states = new()
        {
            { typeof(PS_IdleState), new PS_IdleState(this) },
            { typeof(PS_MoveState), new PS_MoveState(this) },
            { typeof(PS_AirState), new PS_AirState(this) },
            { typeof(PS_DashState), new PS_DashState(this) },
            { typeof(PS_SlideState), new PS_SlideState(this) },
            { typeof(PS_DownState), new PS_DownState(this) },
        };

        ChangeState<PS_IdleState>();
    }

    void OnEnable()
    {
        playerHitEvent.Register(OnHit);
    }
    void OnDisable()
    {
        playerHitEvent.Unregister(OnHit);
    }

    private void Update()
    {
        if (GameState.GameEnd) return;
        IFrameTime -= Time.deltaTime;
        ReduceCooldown();
        SM.Update();

    }

    public void ChangeState<T>() where T : IState
    {
        if (states.TryGetValue(typeof(T), out var state))
            SM.ChangeState(state);
    }

    private void ReduceCooldown()
    {
        for (int i = 0; i < actionCD.Count; i++)
        {
            actionCD[(InputActionType)i] -= Time.deltaTime;
        }
    }

    public float GetActionCD(InputActionType type)
    {
        return actionCD[type];
    }

    public void ResetActionCD(InputActionType type)
    {
        actionCD[type] = stat.ActionCD[type];
    }

    private void OnHit()
    {
        ChangeState<PS_DownState>();
        GameState.HitCount++;
    }

    public bool IsHitable()
    {
        return IFrameTime <= 0;
    }

    public void SetIFrame(float time)
    {
        IFrameTime = time;
    }

    public void SpawnPulseRing()
    {
        Instantiate(PulseRing, transform);
    }

}

