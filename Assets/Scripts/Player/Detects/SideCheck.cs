using UnityEngine;

public class SideCheck : MonoBehaviour
{
    [Header("Ground Check References:")]
    
    [SerializeField] private PlayerData playerData;
    public bool _IsStone;
    public bool _IsWood;
    public static SideCheck Instance;
    public GameObject collided;
    void Start()
    {
        Instance = this;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        collided = other.gameObject;
        if (other.gameObject.CompareTag("Ground")||other.gameObject.CompareTag("MovingPlatform")||other.gameObject.CompareTag("Stone")||other.gameObject.CompareTag("Wood"))
        {
            playerData.ricochet = gameObject.name== "LeftSide" ? 1:2;
            if(Mathf.Abs(playerData.PlayerRb.linearVelocityX) > 1)
            {
                PlayerStateManager.Instance.storedXRicochet = playerData.PlayerRb.linearVelocityX;
            }
            PlayerStateManager.Instance.Ricochet();
        }
        if (other.gameObject.CompareTag("Stone"))
        {
            _IsStone = true;
        }
        else
        {
            _IsStone = false;
        }
        if (other.gameObject.CompareTag("Wood"))
        {
            _IsWood = true;
        }
        else
        {
            _IsWood = false;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        collided = other.gameObject;
        if (other.gameObject.CompareTag("Ground")||other.gameObject.CompareTag("MovingPlatform")||other.gameObject.CompareTag("Stone")||other.gameObject.CompareTag("Wood"))
        {
            playerData.ricochet = 0;
        }
    }
}