using System;
using Unity.VisualScripting;
using UnityEngine;

public class ArcherStateManager : EnemyAbstract
{
    [Header("States")]
    public ArcherAbstract currentState;
    public ArcherAttacking AttackState = new ArcherAttacking();
    public ArcherHurt HurtState = new ArcherHurt();
    public ArcherUpdate GlobalUpdateState = new ArcherUpdate();
    public ArcherIdle IdleState = new ArcherIdle();
    //public GoblinHurt HurtState = new GoblinHurt();
    public ArcherDead DeadState = new ArcherDead();
    [Header("References")]
    public Rigidbody2D archerRb;
    public Animator anim;
    public GameObject spriteHolder;
    public Transform ArrowLaunchPoint;
    public EnemyHit enemyHit;
    [Header("Projectiles")]
    public GameObject[] projectiles;
    public bool[] projectileStatus;
    public int currentProjectile = 0;
    public float projectileStrength = 20;
    public float arrowCd = 2f;
    public float currentArrowCd = 0f;
    [Header("Combat")]
    public bool aggro = false;
    public LayerMask layerMask;
    [Header("Movement")]
    public Vector2 StartPos;
    public Vector2 TargetPos;
    public float WanderDistance = 2;
    [Header("Audio")]
    public EffectSound audioSource;
    public AudioSource wingsAS;
    public AudioClip archerDeath;
    public AudioClip archerReady;
    public AudioClip archerAttack;
    public AudioClip archerAggro;
    public AudioClip archerDeaggro;
    private float audioCooldown = 0;
    
    void Start()
    {
        StartPos = transform.position;
        TargetPos = StartPos;
        currentState = IdleState;
        Array.Resize(ref projectileStatus,projectiles.Length);
        GlobalUpdateState.EnterState(this);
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
        if(currentProjectile > projectiles.Length - 1)
        {
            currentProjectile = 0;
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
        anim.SetBool("Reload",projectileStatus[currentProjectile]);
        currentArrowCd -= Time.deltaTime;
        audioCooldown -= Time.deltaTime;
    }
    public override void OnGroundTouch()
    {
    }
    public override void OnGroundLeave()
    {
    }
    public override void OnHit()
    {
        SwitchState(HurtState);
    }
    public void Aggro()
    {
        SwitchState(AttackState);
        PlayArcherSound(archerAggro);
    }
    public void Deaggro()
    {
        SwitchState(IdleState);
        arrowCd = 0;
        PlayArcherSound(archerDeaggro);
    }
    public void PlayWingSound(AudioClip audio)
    {
        wingsAS.pitch = UnityEngine.Random.Range(0.7f,1.3f);
        wingsAS.PlayOneShot(audio);
    }
    public void PlayArcherSound(AudioClip audio)
    {
        if(audioCooldown <= 0)
        {
            audioSource.PlaySound(audio,1,1,1,1,transform.position);
        }
        audioCooldown = 0.25f;
    }
    public void Kill()
    {
        Destroy(gameObject);
    }
    public void ShootArrow()
    {
        AttackState.ShootArrow(this);
    }
}