using UnityEngine;

public class InputReminder : MonoBehaviour
{
    private float timer;
    public float timeLimit = 10;
    [SerializeField] private GameObject tooltip;
    void OnTriggerStay2D(Collider2D collider2D)
    {
        timer += Time.deltaTime;
        if(timer > timeLimit)
        {
            tooltip.SetActive(true);
        }
    }
    void OnTriggerExit2D(Collider2D collider2D)
    {
        timer = 0;
        tooltip.SetActive(false);
    }
}