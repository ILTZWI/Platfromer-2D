using System.Collections;
using UnityEngine;

public class Vampirism : MonoBehaviour
{
    [SerializeField] private CooldownVampireSkill _cooldownVamprireSkill;
    [SerializeField] private DelayVampireAttack _delayVamprireAttack;

    [SerializeField] private float _delayAttack = 1.0f;
    [SerializeField] private float _abilityDuration = 6.0f;
    [SerializeField] private float _cooldownDuration = 6.0f;
    [SerializeField] private VampirismDamager _vampirismDamager;
    [SerializeField] private VampirismView _vampirismView;

    private Coroutine _coroutine;

    private WaitForSeconds _delayAttackTime;
    private WaitForSeconds _cooldownAbilityTime;
    private WaitForSeconds _cooldownDurationTime;

    private void Awake()
    {
        _delayAttackTime = new WaitForSeconds(_delayAttack);
        _cooldownAbilityTime = new WaitForSeconds(_cooldownDuration);
        _cooldownDurationTime = new WaitForSeconds(_delayAttack);
    }

    protected virtual void UseAbility()
    {
        _vampirismDamager.DetectEnemy();
    }

    public void StartCoroutine()
    {
        if (_coroutine == null)
            _coroutine = StartCoroutine(StartAbility());
    }

    private IEnumerator StartAbility()
    {
        _vampirismView.StartAbility();

        float elapsedCooldown = 0f;

        while (elapsedCooldown < _abilityDuration)
        {
            UseAbility();
            _delayVamprireAttack.StartCooldown();

            yield return _delayAttackTime;

            elapsedCooldown += _delayAttack;
        }

        _vampirismView.StartCooldown();

        yield return _cooldownAbilityTime;

        _vampirismView.StopView();

        _coroutine = null;
    }
}