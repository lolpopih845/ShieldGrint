using System.Collections;
using UnityEngine;

public class PS_DownState : IState
{
    PlayerMain playerMain;
    float down_time = 0;
    float particle_retriggered = 0;
    public PS_DownState(PlayerMain player)
    {
        playerMain = player;
    }

    public void Enter()
    {
        // Sound
        down_time = 3;
        playerMain.SetIFrame(5);
        playerMain.animator.CrossFade("PlayerDown", 0f);
        particle_retriggered = 1.67f;
        SpawnDamageParticle();
    }

    public void Exit()
    {

    }

    public void Update()
    {
        down_time -= Time.deltaTime;
        if (down_time <= particle_retriggered)
        {
            particle_retriggered = -1;
            SpawnDamageParticle();
            playerMain.SpawnPulseRing();
        }
        if (down_time <= 0) playerMain.ChangeState<PS_IdleState>();
        playerMain.RB2.linearVelocity -= playerMain.stat.SlideDeacc * 2 * Time.deltaTime * playerMain.RB2.linearVelocity.normalized;
    }

    void SpawnDamageParticle()
    {
        playerMain.damageParticleEvent.Raise(new ParticlePayload(
            ParticleType.Damage,
            playerMain.transform.position,
            playerMain.damageParticleData.color,
            (playerMain.damageParticleData.amountMin, playerMain.damageParticleData.amountMax),
            (playerMain.damageParticleData.sizeMin, playerMain.damageParticleData.sizeMax)
        ));
    }


}