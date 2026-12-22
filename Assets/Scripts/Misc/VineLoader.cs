using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(VineCreator))]
public class VineLoader : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoxCollider2D triggerArea;
    private VineCreator vineCreator;
    [SerializeField] private GameObject[] vines;
    void Start()
    {
        vineCreator = GetComponent<VineCreator>();
        Refresh();
        ChangeState(false);
    }
    public void Refresh()
    {
        vineCreator = GetComponent<VineCreator>();
        triggerArea.size = new Vector2(5, vineCreator.vineLength);
        triggerArea.offset = new Vector2(0, -triggerArea.size.y/2); 
        vineCreator.GetVines(ref vines);
    }
    void ChangeState(bool state)
    {
        foreach(var obj in vines)
        {
            if(obj != null)
            {
                obj.SetActive(state);
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("RealCamera"))
        {
            ChangeState(true);
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("RealCamera"))
        {
            ChangeState(false);
        }
    }
}