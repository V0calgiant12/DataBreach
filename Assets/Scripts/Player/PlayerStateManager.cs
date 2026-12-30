using System.Collections;
using UnityEngine;
using System;
using Unity.Collections;
public class PlayerStateManager : MonoBehaviour
{
    [Header("Player State Manager References:")]
    public PlayerAbstract currentState;
    public PlayerAir AirState = new PlayerAir();
    public PlayerUpdate GlobalUpdateState = new PlayerUpdate();
    public PlayerCrouching CrouchingState = new PlayerCrouching();
    public PlayerIdle IdleState = new PlayerIdle();
    public PlayerSprinting SprintingState = new PlayerSprinting();
    public PlayerWalking WalkingState = new PlayerWalking();
    public PlayerDead DeadState = new PlayerDead();
    public PlayerInteracting InteractingState = new PlayerInteracting();
    public PlayerDashing DashingState = new PlayerDashing();
    public PlayerSuperJump SuperJumpState = new PlayerSuperJump();
    public static PlayerStateManager Instance;
    public PlayerData playerData;
    public GameObject playerSprite;
    public GameObject MainCamera;
    public GameObject Barrier;
    public Animator ScreenCanvas;
    public Material pixelationMat;
    public float storedXRicochet = 0;
    public float dashAttackCd = 0;
    public bool isJumping;
    public bool comingFromDash = false;
    public bool forceSuperJump = false;
    public bool ricochetAvailable = false;
    private float baseGravity;
    private float baseLinearDamp;
    private float baseAngularDamp;
    [Header("Particles")]
    public string[] queuedParticles;
    public ParticleSystem[] grassKickup;
    public ParticleSystem[] rockKickup;
    public ParticleSystem waterTrailUpper;
    public ParticleSystem waterTrailLower;
    public ParticleSystem land;
    public ParticleSystem doubleJump;
    public ParticleSystem groundedJump;
    public ParticleSystem angledJump;
    public ParticleSystem superJump;
    [Header("HashedStrings")]
    public int next = Animator.StringToHash("next");
    public int attacking = Animator.StringToHash("attacking");
    public int jumping = Animator.StringToHash("jumping");
    public int falling = Animator.StringToHash("falling");
    public int hit = Animator.StringToHash("hit");
    public int attackId = Animator.StringToHash("attackId");
    public int moving = Animator.StringToHash("moving");
    public int sprinting = Animator.StringToHash("sprinting");
    public int walking = Animator.StringToHash("walking");
    public int crouching = Animator.StringToHash("crouching");
    public int dashing = Animator.StringToHash("dashing");
    public int superJumping = Animator.StringToHash("superJumping");
    public int currentlyFixed = Animator.StringToHash("currentlyFixed");
    [Header("Audio")]
    public AudioClip[] _CurrentFootstep;
    public AudioClip _CurrentJump;
    public AudioClip _CurrentLand;
    public Vector2 _CurrentPitch;
    public float _CurrentVolume;
    public EffectSound audioSource;
    public AudioClip _GrassWalk;
    public AudioClip _GrassFall;
    public AudioClip _GrassJump;
    public AudioClip _StoneWalk;
    public AudioClip _StoneFall;
    public AudioClip _StoneJump;
    public AudioClip _NormalFall;
    public AudioClip _NormalJump;
    public AudioClip _AirJump;
    public AudioClip _PlayerHit;
    public AudioClip _PlayerDeath;
    public AudioClip _PlayerAttack;
    public AudioClip _PlayerSpinAttack;
    public AudioClip[] _WaterWalk;
    public AudioClip[] _WoodWalk;
    public AudioClip _WoodJump;
    public AudioClip _WoodLand;
    public enum AttackType
    {
        forward,
        up,
        down,
        dash,
        forwardAir,
        backAir,
        downAir,
        upAir,
        dashAir,
        jumpAttack
    }
    public enum InteractControls
    {
        WalkRight,
        WalkLeft,
        SprintRight,
        SprintLeft,
        FullJump,
        FullJumpRight,
        FullJumpLeft,
        ShortJump,
        ShortJumpRight,
        ShortJumpLeft,
        Stop
    }
    void Awake()
    {
        Instance = this;
        GoToCheckpoint();
    }
    public void Interact(InteractControls action, float distance)
    {
        playerData.interacting = true;
        InteractingState.firstInteractFrame = true;
        InteractingState.state = action;
        InteractingState.distance = distance;
    }
    void Start()
    {
        playerData.sprinting = false;
        playerData.leftOrRight = true;
        playerData.crouching = false;
        playerData.movementAllowed = true;
        playerData.playerDead = false;
        if(playerData.maxHealth < 1)
        {
            playerData.maxHealth = 5;
        }
        if(playerData.playerHealth <= 0)
        {
            playerData.playerHealth = playerData.maxHealth;
        }
        playerData.OffsetVelocity = new Vector2(0,0);
        playerData.interacting = false;
        FindPlayerObject();
        baseGravity = playerData.PlayerRb.gravityScale;
        baseLinearDamp = playerData.PlayerRb.linearDamping;
        baseAngularDamp = playerData.PlayerRb.angularDamping;
        currentState = IdleState;
        currentState.RunOnce(this);
        GlobalUpdateState.EnterState(this);
        currentState.EnterState(this);
        
        playerData.anim.SetBool(attacking, false);
        playerData.anim.SetBool(moving, false);
        playerData.anim.SetBool(sprinting, false);

        pixelationMat.SetFloat("_Pixelation", 550);

        if(ScreenCanvas == null)
        {
            ScreenCanvas = GameObject.Find("Screen").GetComponent<Animator>();
        }
    }
    private void GoToCheckpoint()
    {
        playerData.hasHeartCoin = playerData.heartCoinSaved;
        if(playerData.lastCheckpoint != new Vector2(0,0))
        {
            transform.position = new Vector2(playerData.lastCheckpoint.x,playerData.lastCheckpoint.y+0.1f);
            //playerData.PlayerRb.transform.position = playerData.lastCheckpoint;
        }
    }
    void LateUpdate()
    {
        if ((playerData.movementAllowed || playerData.playerDead) && Time.timeScale == 1)
        {
            currentState.LateUpdateState(this); // Late Update function for current active state.
        }
        if (playerData.interacting && currentState != InteractingState && Time.timeScale == 1)
        {
            SwitchState(InteractingState);
        }
    }
    void Update()
    {
        if ((playerData.movementAllowed || playerData.playerDead) && currentState != InteractingState && Time.timeScale == 1)
        {
            currentState.UpdateState(this); // Update function for current active state.
            playerData.interactingCooldown -= Time.deltaTime;
        }
        if (!playerData.playerDead && currentState != InteractingState && Time.timeScale == 1)
        {
            GlobalUpdateState.UpdateState(this); // Update function for the Update state.
        }
        if(currentState == InteractingState && Time.timeScale == 1)
        {
            currentState.UpdateState(this); // Update function for Interact State
        }

        FindPlayerObject();
        playerSprite.transform.localScale = new Vector3(playerData.leftOrRight ? 1:-1,1,1);
        // Counter countdowns
        dashAttackCd -= Time.deltaTime;
        playerData.jumpBufferCounter -= Time.deltaTime;
        playerData.coyoteTimeCounter -= Time.deltaTime;
        playerData.sprintBufferCounter -= Time.deltaTime;
        playerData.bufferedAtk -= Time.deltaTime;
        playerData.iFrames -= Time.deltaTime;

        InvincibleUpdate(true);

        #if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.F3))
        {
            Debug.Log(currentState);
        }
        #endif
    }
    void FixedUpdate()
    {
        PlayQueuedParticles();
    }
    public void UpdateSounds()
    {
        if (GroundCheck.Instance._IsStone)
        {
            Array.Resize(ref _CurrentFootstep,1);
            _CurrentFootstep[0] = _StoneWalk;
            _CurrentJump = _StoneJump;
            _CurrentLand = _StoneFall;
            _CurrentVolume = 1;
            _CurrentPitch = new Vector2(0.6f, 1.3f);
        }
        else if (playerData.inLiquid)
        {
            Array.Resize(ref _CurrentFootstep,_WaterWalk.Length);
            _CurrentFootstep = _WaterWalk;
            _CurrentJump = null;
            _CurrentLand = null;
            _CurrentVolume = 1;
            _CurrentPitch = new Vector2(0.8f, 1.2f);
        }
        else if (GroundCheck.Instance._IsLeaves)
        {
            Array.Resize(ref _CurrentFootstep,1);
            _CurrentFootstep[0] = _GrassWalk;
            _CurrentJump = _GrassJump;
            _CurrentLand = _GrassFall;
            _CurrentVolume = 0.8f;
            _CurrentPitch = new Vector2(0.8f, 1.5f);
        }
        else if(GroundCheck.Instance._IsWood)
        {
            Array.Resize(ref _CurrentFootstep,_WoodWalk.Length);
            _CurrentFootstep = _WoodWalk;
            _CurrentJump = _StoneJump;
            _CurrentLand = _StoneFall;
            _CurrentVolume = 1;
            _CurrentPitch = new Vector2(0.7f, 1.4f);
        }
        else if (GroundCheck.Instance._IsComputer)
        {
            Array.Resize(ref _CurrentFootstep,1);
            _CurrentFootstep[0] = _StoneWalk;
            _CurrentJump = _StoneJump;
            _CurrentLand = _StoneFall;
            _CurrentVolume = 1;
            _CurrentPitch = new Vector2(0.6f, 1.3f);
        }
        else
        {
            Array.Resize(ref _CurrentFootstep,1);
            _CurrentFootstep[0] = _GrassWalk;
            _CurrentJump = _GrassJump;
            _CurrentLand = _GrassFall;
            _CurrentVolume = 0.8f;
            _CurrentPitch = new Vector2(0.8f, 1.5f);
        }
    }
    public void PlayFootstepParticle()
    {
        if (GroundCheck.Instance._IsStone)
        {
            rockKickup[playerData.leftOrRight?0:1].Play();
        }
        else if (playerData.inLiquid)
        {
            //waterTrailLower.Play();
            if (WaterHeadDetect._Submerged)
            {
                //waterTrailUpper.Play();
            }
        }
        else if(GroundCheck.Instance._IsWood)
        {
        }
        else if(GroundCheck.Instance._IsComputer)
        {
        }
        else
        {
            grassKickup[playerData.leftOrRight?0:1].Play();
        }
    }
    public void QueueParticle(string particleId)
    {
        Array.Resize(ref queuedParticles,queuedParticles.Length+1);
        queuedParticles[queuedParticles.Length-1] = particleId; 
    }
    public void PlayQueuedParticles()
    {
        if(queuedParticles.Length == 0)
        {
            return;
        }
        for(int i = 0; i < queuedParticles.Length;i++)
        {
            switch(queuedParticles[i])
            {
                case("GroundedJump"):
                    groundedJump.Emit(1);
                    break;
                case("DoubleJump"):
                    doubleJump.Emit(1);
                    break;
                case("Land"):
                    land.Emit(1);
                    break;
                case("SuperJump"):
                    superJump.Play();
                    break;
                case("AngledJump"):
                    angledJump.Emit(1);
                    break;
            }
        }
        Array.Resize(ref queuedParticles,0);
    }
    public void ResetGravity()
    {
        if (!playerData.inLiquid)
        {
            playerData.PlayerRb.gravityScale = baseGravity;
            playerData.PlayerRb.linearDamping = baseLinearDamp;
            playerData.PlayerRb.angularDamping = baseAngularDamp;
            playerData.liquidSpeedMulti = 1f;
            playerData.liquidJumpMulti = 1f;
        }
    }
    public void SwitchState(PlayerAbstract state)
    {
        if(currentState != state)
        {
            currentState.LeaveState(this);
            currentState = state;
            state.EnterState(this);
        }
    }
    public void FindPlayerObject()
    {
        playerData.anim = GetComponent<Animator>(); 
        playerData.PlayerRb = gameObject.GetComponent<Rigidbody2D>();
        MainCamera = GameObject.Find("Main Camera");
    }
    public void DamagePlayer(float xLaunch, float yLaunch, float timer, bool overrideIFrames, float damageSourceX, bool nonDirectional)
    {
        if ((playerData.iFrames < 0 || overrideIFrames) && !playerData.invincible)
        {
            //PlayerFlash(1);
            playerData.anim.SetBool(hit, true);
            TriggerShake.Instance.BurstShake(3,2,false,0f);
            if(playerData.iFrames < 0)
            {
                playerData.playerHealth = playerData.playerHealth - 1;
            }
            audioSource.PlaySound(_PlayerHit,1,UnityEngine.Random.Range(0.6f,1.3f),0,1,transform.position);
            //Debug.Log(playerData.playerHealth);
            if (nonDirectional) // Non-Directional (based on player direction)
            {
                StartCoroutine(StunPlayer((xLaunch+0)*(playerData.leftOrRight ? -1 : 1), yLaunch+0,timer,playerData.leftOrRight ? -1 : 1,yLaunch<0 ? -1 : 1));
            }
            else // Directional (based on where the hit came from)
            {
                StartCoroutine(StunPlayer((xLaunch+0)*(transform.position.x <= damageSourceX ? -1 : 1), yLaunch+0,timer,transform.position.x <= damageSourceX ? -1 : 1,yLaunch<0 ? -1 : 1));
            }
            playerData.iFrames = overrideIFrames ? 0.75f : 2;
            PlayerFlash(1,0);
            PlayerFlash(2,0);
        }
    }
    public void Attack(AttackType attackType, bool handleSound)
    {
        if(playerData.anim.GetBool(attacking) != true && playerData.movementAllowed)
        {
            playerData.bufferedAtk = 0;
            playerData.bufferedAtkDir = new Vector2(0,0);
            playerData.anim.SetBool(attacking, true);
            if (handleSound)
            {
                
                audioSource.PlaySound(_PlayerAttack,1,UnityEngine.Random.Range(0.6f,1.3f),0,1,transform.position);
            }
            switch (attackType)
            {
                case(AttackType.forward):
                    playerData.anim.SetInteger(attackId,0);
                    break;
                case(AttackType.up):
                    playerData.anim.SetInteger(attackId,1);
                    break;
                case(AttackType.down):
                    playerData.anim.SetInteger(attackId,3);
                    break;
                case(AttackType.forwardAir):
                    playerData.anim.SetInteger(attackId,0);
                    break;
                case(AttackType.backAir):
                    playerData.anim.SetInteger(attackId,2);
                    break;
                case(AttackType.upAir):
                    playerData.anim.SetInteger(attackId,1);
                    break;
                case(AttackType.downAir):
                    if(playerData.PlayerRb.linearVelocityY < -5)
                    {
                        playerData.PlayerRb.linearVelocity = new Vector2(playerData.PlayerRb.linearVelocityX, -5f);
                    }
                    playerData.anim.SetInteger(attackId,4);
                    break;
                case(AttackType.dash):
                    playerData.movementAllowed = false;
                    playerData.anim.SetInteger(attackId,5);
                    StartCoroutine(NoMovingWhileAttack());
                    break;
                case(AttackType.dashAir):
                    Debug.Log(currentState);
                    playerData.anim.SetInteger(attackId,6);
                    break;
                case(AttackType.jumpAttack):
                    playerData.anim.SetInteger(attackId,7);
                    break;
            }
            //Debug.Log(attackType);
        }
    }
    public void PlayerFlash(int type,float overrideTime)
    {
        GameObject[] playerSprites = GameObject.FindGameObjectsWithTag("PlayerSprite"); // Puts all player sprite objects in a list.
        int index = 0;
        switch (type)
        {
            case(1): // White Flash
                while (index <= playerSprites.Length - 1) // Repeats for every game object.
                {
                    playerSprites[index].SendMessage("WhiteFlash");
                    index += 1;
                }
                return;
            case(2): // Invulnerable Flash
                while (index <= playerSprites.Length - 1) // Repeats for every game object.
                {
                    playerSprites[index].SendMessage("InvulnerableFlash", overrideTime == 0 ? playerData.iFrames : overrideTime);
                    index += 1;
                }
                return;
            case(3): // Invisible
                while (index <= playerSprites.Length - 1) // Repeats for every game object.
                {
                    playerSprites[index].SendMessage("SetInvisible", overrideTime == 0 ? playerData.iFrames : overrideTime);
                    index += 1;
                }
                return;
        }
    }
    public void Ricochet()
    {
        if(ricochetAvailable)
        {
            //-playerData.PlayerRb.linearVelocity.x + ((playerData.ricochet == 1 ? -1.1f : 1.1f) * xLaunch)
            //Mathf.Abs(playerData.PlayerRb.linearVelocity.x) * (playerData.ricochet == 1 ? -0.9f : 0.9f)
            playerData.PlayerRb.linearVelocityX = Mathf.Abs(storedXRicochet) * (playerData.ricochet == 2 ? -0.9f : 0.9f);
            TriggerShake.Instance.BurstShake(storedXRicochet/2,2,true,0.8f);
            PlayerFlash(1,0);
        }
    }
    public void InvincibleUpdate(bool rainbow)
    {
        if (!playerData.invincible)
        {
            PlayerColor.rainbow = false;
            Barrier.SetActive(false);
        }
        else
        {
            if (rainbow)
            {
                PlayerColor.rainbow = true;
                Barrier.SetActive(true);
            }
        }
    }
    public IEnumerator StunPlayer(float xLaunch, float yLaunch, float timer, int directionx, int directiony)
    {
        if (currentState == DashingState)
        {
            SwitchState(AirState);
        }
        playerData.resetVelocity = false;
        playerData.movementAllowed = false;
        ricochetAvailable = true;
        float elapsed = 0;
        float healthRatio = playerData.playerHealth * 1f/playerData.maxHealth;
        float m = 1.5f*(healthRatio*healthRatio)-2.75f*healthRatio+2;
        //Debug.Log(healthRatio + ", " + m  + ", " + playerData.knockbackReduction);
        playerData.PlayerRb.linearVelocity = new Vector2(xLaunch*m/playerData.knockbackReduction.x, yLaunch*m/playerData.knockbackReduction.y);
        // Lower Limit
        if(playerData.PlayerRb.linearVelocityY < 5 && directiony == 1|| playerData.PlayerRb.linearVelocityY > -5 && directiony == -1)
        {
            playerData.PlayerRb.linearVelocityY = directiony * 5f;
        }
        if(playerData.PlayerRb.linearVelocityX < 4 && directionx == 1|| playerData.PlayerRb.linearVelocityX > -4 && directionx == -1)
        {
            playerData.PlayerRb.linearVelocityX = directionx * 4f;
        }
        // Upper limit
        if(playerData.PlayerRb.linearVelocityY > 20 && directiony == 1|| playerData.PlayerRb.linearVelocityY < -20 && directiony == -1)
        {
            playerData.PlayerRb.linearVelocityY = directiony * 20f;
        }
        if(playerData.PlayerRb.linearVelocityX > 20 && directionx == 1|| playerData.PlayerRb.linearVelocityX < -20 && directionx == -1)
        {
            playerData.PlayerRb.linearVelocityX = directionx * 20f;
        }
        // Loop while in the air.
        while(GroundCheck.Instance._IsGrounded == false && timer > elapsed || elapsed < 0.25)
        {
            elapsed += Time.deltaTime;
            currentState = AirState;
            playerData.resetVelocity = false;
            if(playerData.ricochet > 0)
            {
                playerData.PlayerRb.linearVelocityY = playerData.PlayerRb.linearVelocity.y + yLaunch * 0.25f;
                playerData.ricochet = 0;
                timer += 15;
            }
            if(playerData.pickUpHeart)
            {
                playerData.PlayerRb.linearVelocity = new Vector2(0, 0);
                playerData.resetVelocity = true;
                playerData.pickUpHeart = false;
            }
            yield return null;
        }
        playerData.anim.SetBool(hit, false);
        playerData.movementAllowed = true;
    }
    public IEnumerator NoMovingWhileAttack()
    {
        float elapsed = 0.001f;
        playerData.PlayerRb.linearVelocityX = 25 * ((playerData.PlayerRb.linearVelocityX > 0) ? 1 : -1);
        playerData.iFrames = 0.4f; // t=d/r, t=velocity/0.8f since velocity is multiplied by 0.8f every frame
        while ((playerData.leftOrRight ? playerData.PlayerRb.linearVelocityX > 3f:playerData.PlayerRb.linearVelocityX < -3f) || elapsed > 0.6f)
        {
            elapsed += Time.deltaTime;
            playerData.PlayerRb.linearVelocityX -= Time.deltaTime * (playerData.leftOrRight ? 1:-1) * 60;
            //Debug.Log(Time.deltaTime * (playerData.leftOrRight ? 1:-1) * 60 + ", " + elapsed + ", " + playerData.PlayerRb.linearVelocityX);
            yield return null;
        }
        playerData.PlayerRb.linearVelocityX = 0;
        elapsed = 0;
        while(elapsed > 0.16)
        {
            elapsed += Time.deltaTime;
        }
        playerData.anim.SetBool(attacking, false);
        playerData.jumpBufferCounter = 0;
        playerData.movementAllowed = true;
        dashAttackCd = 0.4f;
    }
    public IEnumerator WaitUntilNotJumping()
    {
        isJumping = true;
        yield return new WaitUntil(() => playerData.PlayerRb.linearVelocityY < 0);
        isJumping = false;
    }
}