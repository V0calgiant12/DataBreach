using UnityEngine;

public class ArcherGoblinDetect : MonoBehaviour
{
    [SerializeField] private ArcherStateManager archer;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            archer.aggro = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            archer.aggro = false;
        }
    }
    
}