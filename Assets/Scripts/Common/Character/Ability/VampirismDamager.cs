using UnityEngine;

public class VampirismDamager : Attacker
{
    protected override void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 50f, 155f, 0.5f);
        Gizmos.DrawWireSphere(_attackPoint.position, _attackRadius);
    }
}