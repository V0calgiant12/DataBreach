using UnityEngine;

public class ArcherDead : ArcherAbstract
{
    public override void EnterState(ArcherStateManager archer)
    {
        archer.archerRb.gravityScale = 1;
        
    }
    public override void UpdateState(ArcherStateManager archer)
    {
        
    }
}