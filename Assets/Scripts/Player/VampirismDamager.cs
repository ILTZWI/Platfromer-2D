using UnityEngine;

public class VampirismDamager : Attacker
{
    public override void DetectEnemy()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(_attackPoint.position, _attackRadius);

        foreach (Collider2D hit in hitEnemies)
        {
            if (hit.gameObject != _owner && hit.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(_damage);

                if (_owner.TryGetComponent<IHealable>(out var healable))
                {
                    healable.Healthing(_damage);
                }
            }
        }
    }

    protected override void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 50f, 155f, 0.5f);
        Gizmos.DrawWireSphere(_attackPoint.position, _attackRadius);
    }
}