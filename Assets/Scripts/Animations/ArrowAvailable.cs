using UnityEngine;
public class ArrowAvailable : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if(stateInfo.normalizedTime > 0.682f)
        {
            animator.SetBool("ArrowAvailable",true);
        }
    }
}