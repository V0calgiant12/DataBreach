using UnityEngine;

public class ArcherHurt : ArcherAbstract
{
    public override void EnterState(ArcherStateManager archer)
    {
        archer.anim.SetBool("hit",true);
    }
    public override void UpdateState(ArcherStateManager archer)
    {
        if (!archer.enemyHit._DamageTaken)
        {
            archer.anim.SetBool("hit", false);
            if(archer.currentArrowCd <= 1.5f)
            {
                Debug.Log("Increased attack cd");
                archer.arrowCd = 1.5f;
                archer.anim.SetBool("Attacking",false);
            }
            archer.SwitchState(archer.AttackState);
        }
    }
}