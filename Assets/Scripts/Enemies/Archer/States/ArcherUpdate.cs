using UnityEngine;

public class ArcherUpdate : ArcherAbstract
{
    private float distance;
    private float timer = 0;
    public override void EnterState(ArcherStateManager archer)
    {
        timer += Random.Range(0.0f,5.0f);
    }
    public override void UpdateState(ArcherStateManager archer)
    {
        timer += Time.deltaTime;
        archer.anim.SetBool("particles", SettingsData.Instance._Particles <= 1);
        //Get distance to start point.
        archer.TargetPos = new Vector2(archer.StartPos.x,Mathf.Sin(timer)*archer.WanderDistance+archer.StartPos.y);
        distance = Vector2.Distance(archer.transform.position,archer.TargetPos);
        if(distance > 0.5f)
        {
            archer.archerRb.linearVelocityX = archer.archerRb.linearVelocityX + ((archer.TargetPos.x - archer.transform.position.x)*Time.deltaTime);
            archer.archerRb.linearVelocityY = archer.archerRb.linearVelocityY + ((archer.TargetPos.y - archer.transform.position.y)*Time.deltaTime);
        }
    }
}