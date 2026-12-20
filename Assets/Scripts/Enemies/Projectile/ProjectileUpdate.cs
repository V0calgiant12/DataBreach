using UnityEngine;

public class ProjectileUpdate : MonoBehaviour
{
    private Rigidbody2D projectileRb;
    private float projectileDir;
    void Start()
    {
        projectileRb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        
        // Calculate angle to face
        projectileDir = Mathf.Atan2(projectileRb.linearVelocityY, projectileRb.linearVelocityX) * Mathf.Rad2Deg-90;

        // Rotate to face the direction it's going.
        transform.rotation = Quaternion.AngleAxis(projectileDir,Vector3.forward);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        gameObject.SetActive(false);
    }
}