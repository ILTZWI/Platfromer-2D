using System.Collections;
using UnityEngine;

public class CooldownVampireSkill : MonoBehaviour 
{
    [SerializeField] private float _duration = 1f;

    private Coroutine _coroutine;

    private WaitForSeconds _wait;

    public bool IsReady { get; private set; } = true;

    private void Awake()
    {
        _wait = new WaitForSeconds(_duration);
    }

    public void StartCooldown()
    {
        if (IsReady)
            _coroutine = StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        IsReady = false;

        yield return _wait;

        IsReady = true;
    }
} 
