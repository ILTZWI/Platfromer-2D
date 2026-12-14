using UnityEngine;

public class DirectionSwitcher : MonoBehaviour
{
    private const float _enemyMinDistance = 0.1f;

    private int _currentPositionIndex = 0;

    public int SwitchDirection(Transform target, Transform[] positions, Rigidbody2D rigidbody)
    {
        if (CompareDistance(target, rigidbody) < _enemyMinDistance)
        {
            _currentPositionIndex = ++_currentPositionIndex % positions.Length;
        } 
        return _currentPositionIndex;
    }

    private float CompareDistance(Transform target, Rigidbody2D rigidbody)
    {
        float distance = (rigidbody.transform.position - target.position).sqrMagnitude;
        return distance;
    }
}