using System.Collections.Generic;
using UnityEngine;

public class DetectorEnemy<T> where T : class
{
    private const int _bufferSize = 32;

    private Collider2D[] _enemyBuffer = new Collider2D[_bufferSize];

    public List<T> DetectEnemy(Transform _attackPoint, float _attackRadius, LayerMask _layerMask)
    {
        ContactFilter2D layerFilter = new ContactFilter2D();

        layerFilter.SetLayerMask(_layerMask);

        List<T> resultHit = new List<T>();

        int hitCount = Physics2D.OverlapCircle(_attackPoint.position, _attackRadius, layerFilter, _enemyBuffer);

        for (int i = 0; i < hitCount; i++)
        {
            if (_enemyBuffer[i].TryGetComponent<T>(out T t))
            {
                resultHit.Add(t);
            }
        }

        return resultHit;
    }
}