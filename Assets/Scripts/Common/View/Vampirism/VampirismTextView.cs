using UnityEngine;
using TMPro;

public class VampirismTextView : MonoBehaviour
{
    [SerializeField] private TMP_Text _delayText;

    private bool _isActive = true;
    private bool _isDeactive = false;

    public void ChangedTextValue(float pastTime)
    {
        _delayText.text = $"{pastTime}";
    }

    public void DisableView()
    {
        _delayText.gameObject.SetActive(_isDeactive);
    }

    public void EnableView()
    {
        _delayText.gameObject.SetActive(_isActive);
    }
}