using Unity.VisualScripting;
using UnityEngine;

public class ProjectileUpdate : MonoBehaviour
{
    private Rigidbody2D projectileRb;
    private float projectileDir;
    [SerializeField] private string particleId;
    [SerializeField] private ParticleSpawner particleSpawner;
    [SerializeField] private EffectSound audioSource;
    [SerializeField] private AudioClip projectileLand;
    [SerializeField] private float aliveTime;
    void Start()
    {
        projectileRb = GetComponent<Rigidbody2D>();
    }
    void OnEnable()
    {
        aliveTime = 0;
    }
    void Update()
    {
        aliveTime += Time.deltaTime;
        // Calculate angle to face
        projectileDir = Mathf.Atan2(projectileRb.linearVelocityY, projectileRb.linearVelocityX) * Mathf.Rad2Deg-90;

        // Rotate to face the direction it's going.
        transform.rotation = Quaternion.AngleAxis(projectileDir,Vector3.forward);
        if(aliveTime > 5)
        {
            gameObject.SetActive(false);
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        audioSource.PlaySound(projectileLand,1,Random.Range(0.8f,1.2f),1,1,transform.position);
        particleSpawner.SpawnParticle(particleId, transform.position);
        gameObject.SetActive(false);
    }
}