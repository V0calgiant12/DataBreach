using UnityEngine;

public class ArcherHurt : ArcherAbstract
{
    public override void EnterState(ArcherStateManager archer)
    {
        
    }
    public override void UpdateState(ArcherStateManager archer)
    {
        if(archer.currentArrowCd <= 0.8f)
        {
            archer.arrowCd = 0.8f;
        }
    }
}