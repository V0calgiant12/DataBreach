using UnityEngine;

public class PlatformFallThrough : MonoBehaviour
{
    [SerializeField] private BoxCollider2D hitbox;
    float downCounter = 0f;
    void Update()
    {
        if(UserInput.Instance.MovementInput.y < -0.5f && PlayerStateManager.Instance.playerData.PlayerRb.linearVelocityY < -0.1f)
        {
            hitbox.isTrigger = true;
            downCounter = 0f;
        }
        if (UserInput.Instance.KeyDownCrouch)
        {
            if(downCounter > 0)
            {
                hitbox.isTrigger = true;
                downCounter = 0f;
            }
            downCounter = 0.75f;
        }
        downCounter -= Time.deltaTime;
    }
}