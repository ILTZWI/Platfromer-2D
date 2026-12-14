using UnityEngine;

public class DestroyerCharacters : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private Enemy _enemy;

    private void OnEnable()
    {
        _player._healthDepleted += DestroyCharacter;
        _enemy._healthDepleted += DestroyCharacter;
    }

    private void OnDisable()
    {
        _player._healthDepleted -= DestroyCharacter;
        _enemy._healthDepleted -= DestroyCharacter;
    }

    private void DestroyCharacter(Character character)
    {
        Destroy(character.gameObject);
    }
}
