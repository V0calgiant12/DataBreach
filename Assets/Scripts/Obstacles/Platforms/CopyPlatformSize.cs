using UnityEngine;

public class CopyPlatformSize : MonoBehaviour
{
    [SerializeField] private BoxCollider2D from;
    [SerializeField] private BoxCollider2D to;
    void OnEnable()
    {
        to.size = from.size;
    }
}