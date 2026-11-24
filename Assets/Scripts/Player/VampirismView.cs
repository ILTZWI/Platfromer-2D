using UnityEngine;

public class VampirismView : MonoBehaviour
{
    [SerializeField] private AbilityEffect _abilityEffect;
    [SerializeField] private AbilityDuration _abilityDuration;

    private bool _isActive = true;
    private bool _isDeactive = false;

    public void StartAbility()
    {
        _abilityEffect.gameObject.SetActive(_isActive);
    }

    public void StartCooldown()
    {
        _abilityEffect.gameObject.SetActive(_isDeactive);
        _abilityDuration.gameObject.SetActive(_isActive);
    }

    public void StopView()
    {
        _abilityDuration.gameObject.SetActive(_isDeactive);
    }
}