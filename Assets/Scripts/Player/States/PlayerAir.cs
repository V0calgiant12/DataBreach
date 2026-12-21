using UnityEngine;
using System.Collections;
using NUnit.Framework.Internal.Filters;
public class PlayerAir : PlayerAbstract
{
    private PlayerStateManager.AttackType currentAttack;
    private float yFallStart;
    private bool changeYStartNextFall = true;
    private bool pastFirstFrame = false;
    private float audioTimer = 0;
    public override void RunOnce(PlayerStateManager player)
    {
        Setup();
    }
    public override void EnterState(PlayerStateManager player)
    {
        //Debug.Log("Player is in the air / Air State");
        player.playerData.playerSpeed = player.comingFromDash ? 12:7;
        player.playerData.basePlayerSpeed = 7;
        shakeOnLand = false;
        pastFirstFrame = false;
        player.playerData.fastFallCounter = 0;
        yFallStart = player.transform.position.y;
        if (player.playerData.PlayerRb.linearVelocityY > 0) 
        {
            player.StartCoroutine(player.WaitUntilNotJumping());
            player.playerData.anim.SetBool(player.falling, false);
            player.playerData.anim.SetBool(player.jumping, true);
            changeYStartNextFall = true;
        }
        if (player.playerData.PlayerRb.linearVelocityY < 0) 
        {
            player.playerData.anim.SetBool(player.falling, true);
            player.playerData.anim.SetBool(player.jumping, false);
            player.playerData.anim.SetBool(player.superJumping,false);
        }
        
        if(player.playerData.jumpBufferCounter < -0.083)
        {
            player.playerData.coyoteTimeCounter = 0.25f;
        }
        player.ResetGravity();
    }
    public override void UpdateState(PlayerStateManager player)
    {
        if(player.playerData.playerSpeed > player.playerData.basePlayerSpeed && player.playerData.autoResetSpeed)
        {
            player.playerData.playerSpeed += player.playerData.playerSpeed > player.playerData.basePlayerSpeed ? -0.1f:0.1f;
            if(!player.playerData.resetVelocity)
            {
                player.playerData.PlayerRb.linearVelocityX -= player.playerData.leftOrRight? 0.05f : -0.05f;
            }
        }
        player.playerData.fastFallCounter -= Time.deltaTime;

        // Fast Falling
        if (UserInput.Instance.KeyDownCrouch && player.playerData.PlayerRb.linearVelocityY < 0)
        {
            player.playerData.resetVelocity = true;
            if (SettingsData.Instance._DoubleTapFastFall && player.playerData.fastFallCounter > 0)
            {
                player.playerData.PlayerRb.linearVelocity = new Vector2(player.playerData.PlayerRb.linearVelocityX, -jumpStrength * 1.5f);
                player.playerData.fastFallCounter = 0;
            }
            else if (!SettingsData.Instance._DoubleTapFastFall)
            {
                player.playerData.PlayerRb.linearVelocity = new Vector2(player.playerData.PlayerRb.linearVelocityX, -jumpStrength * 1.5f);
            }
        }
        if (SettingsData.Instance._DoubleTapFastFall && UserInput.Instance.KeyDownCrouch)
        {
            player.playerData.fastFallCounter = 0.75f;
        }
        
        // Default to Forward Air if nothing else is inputed. (If anything else is inputed, this will be overwritten.)
        currentAttack = PlayerStateManager.AttackType.forwardAir;
        
        // Movement left/right and sets attack.
        moving = false;
        if (UserInput.Instance.MovementInput.x > 0.25f) // Moving Right
        {
            if (player.playerData.leftOrRight)
            {
                currentAttack = PlayerStateManager.AttackType.forwardAir;
            }
            else
            {
                currentAttack = PlayerStateManager.AttackType.backAir;
            }
            
            PlayerVelocity = new Vector2(player.playerData.playerSpeed, player.playerData.PlayerRb.linearVelocityY);
            player.playerData.PlayerRb.linearVelocity = PlayerVelocity;// + OffsetVelocity;
            moving = true;
            player.playerData.resetVelocity = true;
            player.ricochetAvailable = false;
        }
        if (UserInput.Instance.MovementInput.x < -0.25f) // Moving left
        {
            if (player.playerData.leftOrRight)
            {
                currentAttack = PlayerStateManager.AttackType.backAir;
            }
            else
            {
                currentAttack = PlayerStateManager.AttackType.forwardAir;
            }
            PlayerVelocity = new Vector2(-player.playerData.playerSpeed, player.playerData.PlayerRb.linearVelocityY);
            player.playerData.PlayerRb.linearVelocity = PlayerVelocity;// + OffsetVelocity;
            moving = true;
            player.playerData.resetVelocity = true;
            player.ricochetAvailable = false;
        }
        if (UserInput.Instance.MovementInput.x < 0.25f && UserInput.Instance.MovementInput.x > -0.25f && player.playerData.resetVelocity) // If not moving, set x velocity to 0;
        {
            {
                player.playerData.PlayerRb.linearVelocityX = 0;
            }
        }
        if (player.playerData.PlayerRb.linearVelocityY < 0)
        {
            player.playerData.anim.SetBool(player.falling, true);
            player.playerData.anim.SetBool(player.jumping, false);
            player.playerData.anim.SetBool(player.superJumping,false);
            player.playerData.inAirGust = false;
            if (changeYStartNextFall)
            {
                yFallStart = player.transform.position.y;
                changeYStartNextFall = false;
            }
        }
        
        // Check for Down Air
        if (UserInput.Instance.MovementInput.y < -0.5f)
        {
            currentAttack = PlayerStateManager.AttackType.downAir;
        }
        else if (UserInput.Instance.MovementInput.y < 0 && UserInput.Instance.MovementInput.x > -0.5f && UserInput.Instance.MovementInput.x < 0.5f)
        {
            currentAttack = PlayerStateManager.AttackType.downAir;
        }
        // Check for Up Air
        if (UserInput.Instance.MovementInput.y > 0.5f)
        {
            currentAttack = PlayerStateManager.AttackType.upAir;
        }
        else if (UserInput.Instance.MovementInput.y > 0 && UserInput.Instance.MovementInput.x > -0.5f && UserInput.Instance.MovementInput.x < 0.5f)
        {
            currentAttack = PlayerStateManager.AttackType.upAir;
        }

        // Attacking
        if (player.playerData.bufferedAtk > 0) // Check for an attack.
        {
            // Button Press
            if(player.playerData.bufferedAtkDir == new Vector2(0, 0))
            {
                player.Attack(currentAttack,true);
            }
            // C-Stick Attacking
            if(player.playerData.bufferedAtkDir.y > 0.5f)
            {
                currentAttack = PlayerStateManager.AttackType.upAir;
                player.Attack(currentAttack,true);
            }
            if(player.playerData.bufferedAtkDir.y < -0.5f)
            {
                currentAttack = PlayerStateManager.AttackType.downAir;
                player.Attack(currentAttack,true);
            }
            if(player.playerData.bufferedAtkDir.x > 0.5f)
            {
                currentAttack = player.playerData.leftOrRight ? PlayerStateManager.AttackType.forwardAir : PlayerStateManager.AttackType.backAir;
                player.Attack(currentAttack,true);
            }
            if(player.playerData.bufferedAtkDir.x < -0.5f)
            {
                currentAttack = player.playerData.leftOrRight ? PlayerStateManager.AttackType.backAir :  PlayerStateManager.AttackType.forwardAir;
                player.Attack(currentAttack,true);
            }
        }

        // Short Jumping
        // If not attacking, enable short jumping.
        if(!(UserInput.Instance.KeyHeldDownJump || SettingsData.Instance._UpToJump && UserInput.Instance.MovementInput.y > 0.5f) && player.playerData.PlayerRb.linearVelocity.y > 0 && !player.playerData.inAirGust && player.isJumping && player.playerData.shortJumping)
        {
            player.playerData.PlayerRb.linearVelocity = new Vector2(player.playerData.PlayerRb.linearVelocityX, player.playerData.PlayerRb.linearVelocityY * 0.5f);
        }

        // Double Jumping
        if (player.playerData.jumpBufferCounter > 0 && player.playerData.doubleJumpAvailable && player.playerData.coyoteTimeCounter < 0) // NOTE: Doesn't buffer the jump because we don't want the player to instantly use their double jump.
        {
            player.playerData.jumpBufferCounter = 0;
            if (UserInput.Instance.MovementInput.x > 0.25f)
            {
                player.playerData.leftOrRight = true;
            }
            if (UserInput.Instance.MovementInput.x < -0.25f)
            {
                player.playerData.leftOrRight = false;
            }
            player.playerData.PlayerRb.linearVelocity = new Vector2(player.playerData.PlayerRb.linearVelocityX, jumpStrength * 0.8f);
            player.StartCoroutine(player.WaitUntilNotJumping());
            player.audioSource.PlaySound(player._AirJump,1,Random.Range(0.7f,1.4f),0,1,player.transform.position);
            if (player.playerData.anim.GetBool(player.jumping))
            {
                player.playerData.anim.SetTrigger("next");
            }
            player.playerData.anim.SetBool(player.jumping, true);
            player.QueueParticle("DoubleJump");
            player.playerData.doubleJumpAvailable = false;
            player.playerData.shortJumping = true;
            changeYStartNextFall = true;
            player.playerData.coyoteTimeCounter = 0;
            player.ricochetAvailable = false;
        }

        // Wall Check
        //if (WallCheck.Instance._IsClinging && moving)
        //{
        //    doubleJumpAvailable = true;
        //    player.SwitchState(player.WallClingState);
        //}

        // Heavy Fall
        float fallDistance = yFallStart - player.transform.position.y;
        if(fallDistance > 12.5 && !player.playerData.inLiquid)
        {
            shakeOnLand = true;
            shakeIntensityLvl = fallDistance/1.6f + Mathf.Abs(player.playerData.PlayerRb.linearVelocityY)/3.5f;
        }
        else
        {
            shakeOnLand = false;
        }
        // Audio
        if(audioTimer >= 0.3 && Mathf.Abs(player.playerData.PlayerRb.linearVelocityY) > 3)
        {
            if(player.playerData.inLiquid)
            {
                player.audioSource.PlaySound(player._WaterWalk[0],1f,Random.Range(0.8f,1.2f),0,1,player.transform.position);
                player.PlayFootstepParticle();
            }
            audioTimer = 0;
        }
        else
        {
            audioTimer += Time.deltaTime;
        }

        // Grounded Jump check for Coyote time.
        if (player.playerData.jumpBufferCounter > 0 && player.playerData.coyoteTimeCounter > 0)
        {
            player.playerData.anim.SetBool(player.falling, false);
            player.playerData.anim.SetBool(player.jumping, true);
            player.playerData.PlayerRb.linearVelocity = new Vector2(player.playerData.PlayerRb.linearVelocityX, jumpStrength * PlayerStateManager.Instance.playerData.liquidJumpMulti);
            player.playerData.jumpBufferCounter = 0;
            player.playerData.coyoteTimeCounter = 0;
            changeYStartNextFall = true;
            player.audioSource.PlaySound(player._NormalFall,1,Random.Range(0.6f,1.3f),0,1,player.transform.position);
            if (!CheckGroundInFront(player) && player.playerData.sprintBufferCounter > 0)
            {
                player.forceSuperJump = false;
                player.SwitchState(player.DashingState);
                player.angledJump.gameObject.transform.localScale = new Vector3(player.playerData.leftOrRight?1:-1,1,1);
                player.QueueParticle("AngledJump");
            }
            else
            {
                player.QueueParticle("GroundedJump");
            }
        }
        
        
    }
    public override void LateUpdateState(PlayerStateManager player)
    {
        // Grounded Check
        if (GroundCheck.Instance._IsGrounded && pastFirstFrame)
        {
            if(shakeOnLand)
            {
                TriggerShake.Instance.BurstShake(shakeIntensityLvl,1,true,0);
            }
            player.playerData.doubleJumpAvailable = true;
            player.audioSource.PlaySound(player._NormalFall,1,Random.Range(0.7f,1.4f),0,1,player.transform.position);
            player.audioSource.PlaySound(player._CurrentLand,player._CurrentVolume,Random.Range(player._CurrentPitch.x,player._CurrentPitch.y),0,1,player.transform.position);
            if((player.playerData.anim.GetInteger(player.attackId) == 2 || player.playerData.anim.GetInteger(player.attackId) == 4) && player.playerData.anim.GetBool(player.attacking))
            {
                player.playerData.anim.SetBool(player.attacking, false);
            }
            player.QueueParticle("Land");
            player.playerData.fastFallCounter = 0;
            player.SwitchState(player.IdleState);
            player.playerData.anim.SetBool(player.falling, false);
            player.playerData.anim.SetBool(player.jumping, false);
            player.playerData.anim.SetBool(player.superJumping,false);
            return;
        }
        pastFirstFrame = true;
    }
    public override void LeaveState(PlayerStateManager player)
    {
        player.comingFromDash = false;
        player.playerData.resetVelocity = true;
        player.playerData.anim.SetBool(player.currentlyFixed,false);
        player.playerData.anim.SetBool(player.jumping, false);
        player.playerData.anim.SetBool(player.falling, false);
    }
    private bool CheckGroundInFront(PlayerStateManager player)
    {
        RaycastHit2D forward = Physics2D.Raycast(new Vector2(player.transform.position.x,player.transform.position.y - 0.5f),player.playerData.leftOrRight ? Vector2.right:Vector2.left,1.5f,LayerMask.GetMask("Ground"));
        Debug.DrawRay(new Vector2(player.transform.position.x,player.transform.position.y - 0.5f),(player.playerData.leftOrRight ? Vector2.right:Vector2.left)*1.5f,Color.red);
        if (forward)
        {
            return forward;
        }
        RaycastHit2D down = Physics2D.Raycast(new Vector2(player.transform.position.x + (player.playerData.leftOrRight ? 1.5f:-1.5f),player.transform.position.y - 0.5f),Vector2.down,1,LayerMask.GetMask("Ground"));
        Debug.DrawRay(new Vector2(player.transform.position.x + (player.playerData.leftOrRight ? 1.5f:-1.5f),player.transform.position.y - 0.5f),Vector2.down*1f,Color.green);
        return down;
    }
}
