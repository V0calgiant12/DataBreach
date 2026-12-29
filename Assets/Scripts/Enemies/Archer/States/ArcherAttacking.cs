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
            archer.Deaggro();
        }
        if(archer.currentArrowCd <= 1.25f && archer.projectileStatus[archer.currentProjectile] && LOSCheck(archer.ArrowLaunchPoint.position,archer.layerMask))
        {
            archer.anim.SetBool("Attacking",true);
        }
        if(archer.currentArrowCd < 0 && archer.projectileStatus[archer.currentProjectile])
        {
            archer.anim.SetTrigger("Shoot");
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
        arrow.transform.position = archer.ArrowLaunchPoint.position;
        arrow.SetActive(true);
        archer.currentArrowCd = archer.arrowCd;
        archer.currentProjectile++;
        archer.anim.SetBool("Attacking",false);
        archer.anim.SetBool("ArrowAvailable",false);
        archer.audioSource.PlaySound(archer.archerAttack,1,1,1,1,archer.transform.position);

        
        // Calculate distance in x relative to the arrow, then rotate the arrow in the direction of the player.
        float playerDist = playerPos.x - arrow.transform.position.x;
        arrow.transform.up = arrow.transform.position - new Vector3(playerPos.x,playerPos.y+Mathf.Abs(playerDist)/4,0);
        
        // Set Velocity to the direction the arrow is now facing.
        arrow.GetComponent<Rigidbody2D>().linearVelocity = -arrow.transform.up * archer.projectileStrength;
    }
    private bool LOSCheck(Vector2 start,LayerMask layerMask)
    {
        RaycastHit2D hit = Physics2D.Linecast(start, PlayerStateManager.Instance.transform.position,layerMask);
        Debug.DrawLine(start, PlayerStateManager.Instance.transform.position,Color.darkTurquoise);
        //Debug.Log(hit.collider,hit.collider);
        if(hit.collider == null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}