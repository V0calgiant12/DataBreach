using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ArcherAttacking : ArcherAbstract
{
    int directionGetCd = 0; 
    float direction;
    public override void EnterState(ArcherStateManager archer)
    {
    }
    public override void UpdateState(ArcherStateManager archer)
    {
        if (!archer.aggro)
        {
            archer.SwitchState(archer.IdleState);
        }
        if(archer.currentArrowCd <= 0.8f && archer.projectileStatus[archer.currentProjectile])
        {
            //if(!archer.anim.GetBool("Attacking"))
            //{
            //    archer.PlayAttackSound();
            //}
            //archer.anim.SetBool("Attacking",true);
        }
        if(archer.currentArrowCd < 0 && archer.projectileStatus[archer.currentProjectile])
        {
            ShootArrow(archer);
        }
        // Checks if the player is left (-1) or right (1) of the archer
        if(directionGetCd == 0)
        {
            direction = PlayerStateManager.Instance.transform.position.x > archer.transform.position.x ? 1 : -1;
            archer.spriteHolder.transform.localScale = new Vector3(direction,1,1);
            directionGetCd = 20;
        }
        else
        {
            directionGetCd -= 1;
        }
    }
    public void ShootArrow(ArcherStateManager archer)
    {
        // Initialize Arrow and set Variables
        GameObject arrow = archer.projectiles[archer.currentProjectile];
        Vector3 playerPos = PlayerStateManager.Instance.transform.position;
        arrow.transform.position = archer.transform.position;
        arrow.SetActive(true);
        archer.currentArrowCd = archer.arrowCd;
        archer.currentProjectile++;

        
        // Calculate distance in x relative to the arrow, then rotate the arrow in the direction of the player.
        float playerDist = playerPos.x - arrow.transform.position.x;
        arrow.transform.up = arrow.transform.position - new Vector3(playerPos.x,playerPos.y+Mathf.Abs(playerDist)/4,0);
        
        // Set Velocity to the direction the arrow is now facing.
        arrow.GetComponent<Rigidbody2D>().linearVelocity = -arrow.transform.up * archer.projectileStrength;
    }
}