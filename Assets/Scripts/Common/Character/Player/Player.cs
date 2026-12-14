using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : Character, IDamageable, IHealable
{
    [SerializeField] private Mover _playerMover;
    [SerializeField] private Attacker _attacker;
    [SerializeField] private VampirismAbility _vampirismAbility;
    [SerializeField] private Health _health;
    [SerializeField] private CooldownBaseAttack _cooldownAttack;
    [SerializeField] private InputHandler _inputHandler;
    [SerializeField] private AnimationHandler _animationHandler;
    [SerializeField] private CollisionHandler _collisionHandler;
    [SerializeField] private GroundDetector _groundDetector;
    [SerializeField] private Fliper _fliper;
    [SerializeField] private Wallet _wallet;

    public Rigidbody2D Rigidbody { get; private set; }

    public event Action<Character> _healthDepleted;

    private void Awake()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Attack();
    }

    private void FixedUpdate()
    {
        ProccesMove();

        _animationHandler.SetMoveSpeed(Rigidbody);
        _animationHandler.SetGroundPositon(_groundDetector.IsGrounded);

        _fliper.TurnAsaidSprite(_inputHandler.Direction);
    }

    private void OnEnable()
    {
        _collisionHandler.Encountered += OnEncounterd;
        _inputHandler.AbilityKeyDowned += OnDownKeyAbility;
    }

    private void OnDisable()
    {
        _collisionHandler.Encountered -= OnEncounterd;
        _inputHandler.AbilityKeyDowned -= OnDownKeyAbility;
    }

    private void Attack()
    {
        if (_inputHandler.MouseButtonDowned && _cooldownAttack.IsReady)
        {
            _attacker.Attack();
            _animationHandler.SetupAnimationAttack();
            _cooldownAttack.StartCooldown();
        }
    }

    private void UseAbility()
    {
        if (_inputHandler.AbilityKeyDown)
        {
            _vampirismAbility.StartCoroutineAbility();
        }
    }

    public void TakeDamage(float damage)
    {
        if (_health.HealthLevel > _health.HealthLevelMin)
        {
            _health.TakeDamage(damage);
        }
        else if (_health.HealthLevel == _health.HealthLevelMin)
        {
            _healthDepleted?.Invoke(this);
            ExitGame();
        }
    }

    public void Healthing(float healingValue)
    {
        _health.Healthing(healingValue);
    }

    private void ProccesMove()
    {
        if (_inputHandler.Direction != 0)
        {
            _playerMover.Move(_inputHandler.Direction, Rigidbody);
        }

        if (_inputHandler.JumpKeyDowned && _groundDetector.IsGrounded)
        {
            _playerMover.Jump(Rigidbody);
            _animationHandler.SetupAnimationJump();
        }
    }

    private void OnDownKeyAbility()
    {
        UseAbility();
    }

    private void OnEncounterd(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Coin coin))
        {
            _wallet.AddCoin();
        }

        if (collision.gameObject.TryGetComponent(out HealthBox health))
        {
            _health.Healthing(health.HealingValue);
        }
    }

    public void ExitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}