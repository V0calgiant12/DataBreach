using UnityEngine;

public class PlayerDashing : PlayerAbstract
{
    float dashTimer = 0;
    float storedGrav;
    bool superJump = false;
    bool attacked = false;
    public override void RunOnce(PlayerStateManager player)
    {
    }
    public override void EnterState(PlayerStateManager player) // Start Function
    {
        storedGrav = player.playerData.PlayerRb.gravityScale;
        player.playerData.anim.SetBool(player.dashing,true);
        player.playerData.anim.SetBool(player.superJumping,false);
        player.playerData.anim.SetBool(player.attacking,false);
        player.playerData.playerSpeed = 12;
        player.playerData.basePlayerSpeed = 12;
        player.playerData.PlayerRb.gravityScale = 0;
        dashTimer = 0.33f;
        player.playerData.resetVelocity = false;
        player.comingFromDash = true;
        player.playerData.shortJumping = false;
        attacked = false;
        player.playerData.PlayerRb.linearVelocity = new Vector2(20 * (player.playerData.leftOrRight? 1 : -1), jumpStrength/2);
        if(UserInput.Instance.MovementInput.y > 0.5f || player.forceSuperJump)
        {
            player.playerData.anim.SetBool(player.dashing,false);
            player.playerData.anim.SetBool(player.superJumping,true);
            superJump = true;
        }
        else
        {
            superJump = false;
        }
    }
    public override void UpdateState(PlayerStateManager player) // Update Function
    {
        if (superJump)
        {
            JumpUpdate(player);
        }
        else
        {
            DashUpdate(player);
        }
    }
    private void DashUpdate(PlayerStateManager player)
    {
        dashTimer -= Time.deltaTime;
        // End of Dash
        if(dashTimer <= 0 && !player.playerData.anim.GetBool(player.attacking))
        {
            player.playerData.anim.SetBool(player.currentlyFixed,true);
            if(player.playerData.jumpBufferCounter < -0.083)
            {
                player.playerData.jumpBufferCounter = 0;
            }
            player.playerData.coyoteTimeCounter = 0;
            player.SwitchState(player.AirState);
            if (!attacked)
            {
                player.playerData.PlayerRb.linearVelocityX = player.playerData.playerSpeed * (player.playerData.leftOrRight? 1 : -1);
            }
            else
            {
                player.playerData.anim.SetBool(player.currentlyFixed,false);
            }
        }

        // Switch to Super Jump if 12 or less frames in.
        if(UserInput.Instance.MovementInput.y > 0.5f && dashTimer >= 0.2f)
        {
            player.playerData.anim.SetBool(player.dashing,false);
            player.playerData.anim.SetBool(player.superJumping,true);
            superJump = true;
        }

        // Air Dash Attack
        if(player.playerData.bufferedAtk > 0 && !player.playerData.anim.GetBool(player.attacking) && !attacked)
        {
            attacked = true;
            player.playerData.iFrames = 0.3f;
            player.Attack(PlayerStateManager.AttackType.dashAir,true);
        }
        if (player.playerData.anim.GetBool(player.attacking))
        {
            player.playerData.anim.SetBool(player.dashing,false);
            player.playerData.anim.SetBool(player.falling,true);
            player.playerData.PlayerRb.linearVelocityX -= Time.deltaTime * 0.3f*(player.playerData.leftOrRight? 1 : -1) * 50;
            player.playerData.PlayerRb.linearVelocityY -= Time.deltaTime * 0.4625f * 50;
        }

        // Early Cancel (from external factors)
        {
            // Hit a wall, starts moving the other direction, or in a liquid
            if((player.playerData.ricochet > 0 && dashTimer < 0.25)|| (player.playerData.leftOrRight? player.playerData.PlayerRb.linearVelocityX < 0 : player.playerData.PlayerRb.linearVelocityX > 0) || player.playerData.inLiquid)
            {
                Debug.Log("Early Cancel");
                player.SwitchState(player.AirState);
                player.playerData.anim.SetTrigger(player.next);
                //player.playerData.PlayerRb.linearVelocityX = player.playerData.playerSpeed ;
            }
            // Ground Check
            if (GroundCheck.Instance._IsGrounded && dashTimer < 0.25)
            {
                Debug.Log("Hit Ground");
                player.audioSource.PlaySound(player._NormalFall,1,Random.Range(0.7f,1.4f),0,1,player.transform.position);
                player.audioSource.PlaySound(player._CurrentLand,player._CurrentVolume,Random.Range(player._CurrentPitch.x,player._CurrentPitch.y),0,1,player.transform.position);
                if((player.playerData.anim.GetInteger(player.attackId) == 2 || player.playerData.anim.GetInteger(player.attackId) == 4) && player.playerData.anim.GetBool(player.attacking))
                {
                    player.playerData.anim.SetBool(player.attacking, false);
                }
                player.SwitchState(player.IdleState);
                player.land.Play();
                player.playerData.anim.SetBool(player.falling, false);
                player.playerData.anim.SetBool(player.jumping, false);
                player.playerData.anim.SetTrigger(player.next);
                return;
            }
        }
    }
    private void JumpUpdate(PlayerStateManager player)
    {
        player.playerData.PlayerRb.gravityScale = storedGrav;
        player.playerData.PlayerRb.linearVelocity = new Vector2(4.5f * (player.playerData.leftOrRight? 1 : -1),jumpStrength*1.2f);
        player.comingFromDash = false;
        player.playerData.shortJumping = true;
        player.playerData.anim.SetBool(player.currentlyFixed,false);
        player.SwitchState(player.SuperJumpState);
    }
    public override void LateUpdateState(PlayerStateManager player)
    {
        
    }
    public override void LeaveState(PlayerStateManager player)
    {
        if(dashTimer > 0)
        {
            player.playerData.anim.SetTrigger(player.next);
        }
        player.playerData.PlayerRb.gravityScale = storedGrav;
        player.playerData.anim.SetBool(player.dashing,false);
    }
}