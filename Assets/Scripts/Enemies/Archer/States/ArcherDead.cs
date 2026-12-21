using UnityEngine;

public class ArcherDead : ArcherAbstract
{
    private float elapsed = 0;
    public override void EnterState(ArcherStateManager archer)
    {
        archer.archerRb.gravityScale = 1;
        archer.audioSource.PlaySound(archer.archerDeath,1,1,1,1,archer.transform.position);
        archer.anim.SetBool("dead",true);
        elapsed = 0;
    }
    public override void UpdateState(ArcherStateManager archer)
    {
        elapsed += Time.deltaTime;
        if (elapsed >= 3.5f)
        {
            archer.Kill();
        }
    }
}