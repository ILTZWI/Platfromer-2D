using System;
using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField] protected Transform _attackPoint;
    [SerializeField] protected float _attackRadius;
    [SerializeField] protected float _damage;
    [SerializeField] protected GameObject _owner;

    public virtual void DetectEnemy()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(_attackPoint.position, _attackRadius);

        foreach (Collider2D hit in hitEnemies)
        {
            if (hit.gameObject != _owner && hit.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(_damage);
            }
        }
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f,106f,255f,0.5f);
        Gizmos.DrawWireSphere(_attackPoint.position, _attackRadius);
    }
}