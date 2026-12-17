using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ContactDamage : MonoBehaviour
{
    [SerializeField] private bool StopAtOneHp = false;
    [SerializeField] private Vector2 knockback;
    private Vector2 appliedKnockback;
    [SerializeField] private bool rotationDependant = false;
    [SerializeField] private bool ignoreIFrames = false;
    [SerializeField] private bool damageEnemies = false;
    [SerializeField] private bool breakBreakables = false;
    [SerializeField] private Vector2 enemyKnockbackMult;
    private bool damagedPlayer = false;

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !damagedPlayer)
        {
            if(!StopAtOneHp || StopAtOneHp && PlayerStateManager.Instance.playerData.playerHealth != 1)
            {
                appliedKnockback = knockback;
                if (rotationDependant)
                {
                    //Debug.Log(transform.eulerAngles.z);
                    switch (transform.eulerAngles.z)
                    {
                        case (0):
                            // Nothing changes.
                            break;
                        case(90):
                            appliedKnockback = new Vector2(knockback.x*1.5f, knockback.y*0.5f);
                            break;
                        case(180):
                            appliedKnockback = new Vector2(knockback.x*0.5f, knockback.y*-1);
                            break;
                        case(270):
                            appliedKnockback = new Vector2(knockback.x*1.5f, knockback.y*0.5f);
                            break;
                    }
                }
                if (ignoreIFrames)
                {
                    damagedPlayer = true;
                }
                PlayerStateManager.Instance.DamagePlayer(appliedKnockback.x, appliedKnockback.y, 0.5f, ignoreIFrames, transform.position.x, false);
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && damageEnemies)
        {
            if(!StopAtOneHp || StopAtOneHp && collision.GetComponentInChildren<EnemyHit>().trackedHealth != 1)
            {
                appliedKnockback = knockback;
                if (rotationDependant)
                {
                    //Debug.Log(transform.eulerAngles.z);
                    switch (transform.eulerAngles.z)
                    {
                        case (0):
                            // Nothing changes.
                            break;
                        case(90):
                            appliedKnockback = new Vector2(knockback.x*1.5f, knockback.y*0.5f);
                            break;
                        case(180):
                            appliedKnockback = new Vector2(knockback.x*0.5f, knockback.y*-1);
                            break;
                        case(270):
                            appliedKnockback = new Vector2(knockback.x*1.5f, knockback.y*0.5f);
                            break;
                    }
                }
                collision.GetComponentInChildren<EnemyHit>().DamageEnemy(1, appliedKnockback.x * enemyKnockbackMult.x, appliedKnockback.y * enemyKnockbackMult.y, transform.position.x);
            }
        }
        if (collision.gameObject.CompareTag("Breakable") && breakBreakables)
        {
            appliedKnockback = knockback;
            if (rotationDependant)
            {
                //Debug.Log(transform.eulerAngles.z);
                switch (transform.eulerAngles.z)
                {
                    case (0):
                        // Nothing changes.
                        break;
                    case(90):
                        appliedKnockback = new Vector2(knockback.x*1.5f, knockback.y*0.5f);
                        break;
                    case(180):
                        appliedKnockback = new Vector2(knockback.x*0.5f, knockback.y*-1);
                        break;
                    case(270):
                        appliedKnockback = new Vector2(knockback.x*1.5f, knockback.y*0.5f);
                        break;
                }
            }
            collision.GetComponentInChildren<EnemyHit>().DamageEnemy(1, appliedKnockback.x, appliedKnockback.y, transform.position.x);
        
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player") && ignoreIFrames)
        {
            damagedPlayer = false;
        }
    }
}
