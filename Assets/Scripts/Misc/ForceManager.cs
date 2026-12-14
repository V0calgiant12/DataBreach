using UnityEngine;

public class ForceManager : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    public void AddForce(float xForce, float yForce)
    {
        
        rb.linearVelocity = new Vector2(xForce + rb.linearVelocityX, yForce + rb.linearVelocityY);
        
        if (rb.linearVelocityY <= 0 && gameObject.CompareTag("Player"))
        {
            PlayerStateManager.Instance.playerData.inAirGust = false;
        }
    }
}