using System;
using System.Collections;
using UnityEngine;

public class VampirismAbility : MonoBehaviour
{
    [SerializeField] private DelayVampireAttack _delayVamprireAttack;

    [SerializeField] private float _delayAttack = 1.0f;
    [SerializeField] private float _abilityDuration = 6.0f;
    [SerializeField] private float _cooldownDuration = 6.0f;
    [SerializeField] private VampirismDamager _vampirismDamager;
    [SerializeField] private VampirismView _vampirismView;
    [SerializeField] private VampirismTextView _vampirismTextView;

    private Coroutine _coroutine;

    private WaitForSeconds _delayAttackTime;
    private WaitForSeconds _cooldownAbilityTime;

    private void Awake()
    {
        _delayAttackTime = new WaitForSeconds(_delayAttack);
        _cooldownAbilityTime = new WaitForSeconds(_cooldownDuration);
    }

    public void StartCoroutineAbility()
    {
        if (_coroutine == null)
            _coroutine = StartCoroutine(StartAbility());
    }

    protected virtual void UseAbility()
    {
        _vampirismDamager.Attack();
    }

    private IEnumerator StartAbility()
    {
        _vampirismView.StartAbility();
        _vampirismTextView.EnableView();

        float elapsedCooldown = 0f;

        while (elapsedCooldown < _abilityDuration)
        {
            UseAbility();

            _delayVamprireAttack.StartCooldown();

            _vampirismTextView.ChangedTextValue(_abilityDuration - elapsedCooldown);

            yield return _delayAttackTime;

            elapsedCooldown += _delayAttack;
        }

        _vampirismView.StartCooldown();

        elapsedCooldown = 0f;

        while (elapsedCooldown < _cooldownDuration)
        {
            _vampirismView.StartCooldown();

            _vampirismTextView.ChangedTextValue(_cooldownDuration - elapsedCooldown);

            yield return _delayAttackTime;

            elapsedCooldown += _delayAttack;
        }

        _vampirismView.StopView();
        _vampirismTextView.DisableView();

        _coroutine = null;
    }
}