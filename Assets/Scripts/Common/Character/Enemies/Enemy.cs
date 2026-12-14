using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : Character, IDamageable
{
    [SerializeField] private Mover _mover;
    [SerializeField] private Attacker _attacker;
    [SerializeField] private CooldownBaseAttack _cooldown;
    [SerializeField] private DetectionZone _detectionZone;
    [SerializeField] private Transform[] _positions;
    [SerializeField] private AnimationHandler _animationHandler;
    [SerializeField] private DirectionSwitcher _directionSwitcher;
    [SerializeField] private Fliper _fliper;
    [SerializeField] private Health _health;

    private Rigidbody2D _rigidbody;
    private Transform _positionEnemy;

    private bool _isDetected;

    private int _currentPositionIndex = 0;

    public event Action<Character> _healthDepleted;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Patrol();
        Attack();
    }

    private void OnEnable()
    {
        _detectionZone.Detected += OnDetected;
    }

    private void OnDisable()
    {
        _detectionZone.Detected -= OnDetected;
    }

    private void Patrol()
    {
        if (_isDetected == false)
        {
            Transform target = _positions[_currentPositionIndex];

            _mover.Move(GetDirection(target), _rigidbody);
            _fliper.TurnAsaidSprite(GetDirection(target));

            _currentPositionIndex = _directionSwitcher.SwitchDirection(target, _positions, _rigidbody);
        }
        else
        {
            Chase();
        }
    }

    private void OnDetected(Player player, bool detected)
    {
        _positionEnemy = player.transform;
        _isDetected = detected;
    }

    private void Chase()
    {
        _mover.Move(GetDirection(_positionEnemy), _rigidbody);
        _fliper.TurnAsaidSprite(GetDirection(_positionEnemy));
    }

    private void Attack()
    {
        if (_detectionZone.IsDetected && _cooldown.IsReady)
        {
            _animationHandler.SetupAnimationAttack();
            _attacker.Attack();
            _cooldown.StartCooldown();
        }
    }

    private float GetDirection(Transform target)
    {
        float direction = target.position.x - _rigidbody.transform.position.x;
        return direction;
    }

    public void TakeDamage(float damage)
    {
        if (_health.HealthLevel > _health.HealthLevelMin)
        {
            _health.TakeDamage(damage);
        }
        else if (_health.HealthLevel <= _health.HealthLevelMin)
        {
            _healthDepleted?.Invoke(this);
        }
    }
}
