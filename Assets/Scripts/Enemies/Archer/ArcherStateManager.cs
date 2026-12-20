using System;
using Unity.VisualScripting;
using UnityEngine;

public class ArcherStateManager : EnemyAbstract
{
    [Header("States")]
    public ArcherAbstract currentState;
    public ArcherAttacking AttackState = new ArcherAttacking();
    public ArcherUpdate GlobalUpdateState = new ArcherUpdate();
    public ArcherIdle IdleState = new ArcherIdle();
    //public GoblinHurt HurtState = new GoblinHurt();
    public ArcherDead DeadState = new ArcherDead();
    [Header("References")]
    public Rigidbody2D archerRb;
    public Animator anim;
    public GameObject spriteHolder;
    public EnemyHit enemyHit;
    public EffectSound audioSource;
    [Header("Projectiles")]
    public GameObject[] projectiles;
    public bool[] projectileStatus;
    public int currentProjectile = 0;
    public float projectileStrength = 20;
    public float arrowCd = 2f;
    public float currentArrowCd = 0f;
    [Header("Combat")]
    public bool aggro = false;
    [Header("Movement")]
    public Vector2 StartPos;
    [Header("Audio")]
    public AudioClip archerDeath;
    public AudioClip archerReady;
    public AudioClip archerAttack;
    public AudioClip archerAggro;
    public AudioClip archerDeaggro;
    private float audioCooldown = 0;
    
    void Start()
    {
        StartPos = transform.position;
        currentState = IdleState;
        Array.Resize(ref projectileStatus,projectiles.Length);
    }
    public void SwitchState(ArcherAbstract state)
    {
        if(currentState != state)
        {
            currentState = state;
            state.EnterState(this);
        }
    }

    void Update()
    {
        // Get the status of all projectiles.
        for(int i = 0; i < projectiles.Length; i++)
        {
            projectileStatus[i] = !projectiles[i].activeInHierarchy;
        }
        currentState.UpdateState(this);
        if(enemyHit.trackedHealth > 0)
        {
            GlobalUpdateState.UpdateState(this);
        }
        else
        {
            SwitchState(DeadState);
        }
        if(currentProjectile > projectiles.Length - 1)
        {
            currentProjectile = 0;
        }
        currentArrowCd -= Time.deltaTime;
    }
    public override void OnGroundTouch()
    {
    }
    public override void OnGroundLeave()
    {
    }
    public override void OnHit()
    {
        
    }
    public void Aggro()
    {
        SwitchState(AttackState);
    }
    public void Deaggro()
    {
        SwitchState(IdleState);
    }
    public void PlaySound(AudioClip audio, float vol)
    {
        if(audioCooldown <= 0)
        {
            audioSource.PlaySound(audio,vol,1,1,1,transform.position);
        }
        audioCooldown = 0.25f;
    }
    public void Kill()
    {
        Destroy(gameObject);
    }
    
    public void PlayAttackSound()
    {
        audioSource.PlaySound(archerAttack,1,1,1,1,transform.position);
    }
}