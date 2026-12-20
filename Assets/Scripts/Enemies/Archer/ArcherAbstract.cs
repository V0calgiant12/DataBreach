using UnityEngine;

public abstract class ArcherAbstract
{
    public abstract void EnterState(ArcherStateManager archer);
    public abstract void UpdateState(ArcherStateManager archer);
}