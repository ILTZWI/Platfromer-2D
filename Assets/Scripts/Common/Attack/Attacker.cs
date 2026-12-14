using System.Collections.Generic;
using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField] protected Transform _attackPoint;

    [SerializeField] protected float _attackRadius;
    [SerializeField] protected float _damage;

    [SerializeField] LayerMask _enemyLayerMask;

    private DetectorEnemy<IDamageable> _detectorEnemy = new DetectorEnemy<IDamageable>();

    public void Attack()
    {
        List<IDamageable> _enemysHit = _detectorEnemy.DetectEnemy(_attackPoint, _attackRadius, _enemyLayerMask);

        foreach (var enemy in _enemysHit)
        {
            enemy.TakeDamage(_damage);
        }
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 106f, 255f, 0.5f);
        Gizmos.DrawWireSphere(_attackPoint.position, _attackRadius);
    }
}