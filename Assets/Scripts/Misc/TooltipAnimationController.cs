using UnityEngine;

public class TooltipAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    void OnEnable()
    {
        animator.SetTrigger("Start");
    }
    void OnDisable()
    {
        animator.SetTrigger("End");
    }
}