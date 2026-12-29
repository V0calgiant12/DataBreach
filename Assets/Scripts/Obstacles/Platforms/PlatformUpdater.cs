using UnityEngine;

public class PlatformUpdater : MonoBehaviour
{
    [SerializeField] private BoxCollider2D hitbox;
    private float relativeOffset = 0.25f;
    void Update()
    {
        #if UNITY_EDITOR
        Debug.DrawLine(new Vector3(transform.position.x -hitbox.size.x/2,transform.position.y + relativeOffset,0),new Vector3(transform.position.x +hitbox.size.x/2,transform.position.y + relativeOffset,0));
        #endif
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