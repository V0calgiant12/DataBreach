using UnityEngine;

public class ArcherUpdate : ArcherAbstract
{
    private float distance;
    public override void EnterState(ArcherStateManager archer)
    {
        
    }
    public override void UpdateState(ArcherStateManager archer)
    {
        //Get distance to start point.
        distance = Vector2.Distance(archer.transform.position,archer.StartPos);
        if(distance > 1f)
        {
            archer.archerRb.linearVelocityX = archer.archerRb.linearVelocityX + ((archer.StartPos.x - archer.transform.position.x)*Time.deltaTime);
            archer.archerRb.linearVelocityY = archer.archerRb.linearVelocityY + ((archer.StartPos.y - archer.transform.position.y)*Time.deltaTime);
        }
    }
}