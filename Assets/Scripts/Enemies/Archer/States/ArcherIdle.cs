using UnityEngine;

public class ArcherIdle : ArcherAbstract
{
    public override void EnterState(ArcherStateManager archer)
    {
        
    }
    public override void UpdateState(ArcherStateManager archer)
    {
        if (archer.aggro)
        {
            archer.SwitchState(archer.AttackState);
            archer.Aggro();
        }
    }
}