using System;
using Unity.VisualScripting;
using UnityEngine;

public class ArcherStateManager : MonoBehaviour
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
    public Camera maincam;
    [Header("Projectiles")]
    public GameObject[] projectiles;
    public bool[] projectileStatus;
    public int currentProjectile = 0;
    public float projectileStrength = 20;
    public float arrowCd = 2f;
    public float currentArrowCd = 0f;
    
    void Start()
    {
        currentState = IdleState;
        SwitchState(AttackState);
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
        if(currentProjectile > projectiles.Length - 1)
        {
            currentProjectile = 0;
        }
        currentArrowCd -= Time.deltaTime;
    }
}