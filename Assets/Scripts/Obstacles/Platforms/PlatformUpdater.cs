using UnityEngine;

public class PlatformUpdater : MonoBehaviour
{
    [SerializeField] private BoxCollider2D hitbox;
    private float relativeOffset = 0.25f;
    void Update()
    {
        if(PlayerStateManager.Instance.transform.position.y-0.9f > transform.position.y + relativeOffset && PlayerStateManager.Instance.playerData.PlayerRb.linearVelocityY < 0.1f)
        {
            hitbox.isTrigger = false;
        }
        else
        {
            hitbox.isTrigger = true;
        }
    }
}