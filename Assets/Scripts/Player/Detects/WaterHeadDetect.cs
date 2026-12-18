using UnityEngine;

public class WaterHeadDetect : MonoBehaviour
{
    public static bool _Submerged;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Water"))
        {
            _Submerged = true;
            AudioEffectsController.LowpassEffect = true;
            AudioEffectsController.Instance.UpdateEffects();
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Water"))
        {
            _Submerged = false;
            AudioEffectsController.LowpassEffect = false;
            AudioEffectsController.Instance.UpdateEffects();
        }
    }
}
