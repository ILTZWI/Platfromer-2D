using UnityEngine;

public class InputHandler : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const KeyCode JumpKey = KeyCode.Space;
    private const KeyCode AbilityKey = KeyCode.E;
    private const KeyCode FireButton = KeyCode.Mouse0;

    public float Direction {  get; private set; }
    public bool JumpKeyDowned { get; private set; }
    public bool AbilityKeyDowned { get; private set; }
    public bool MouseButtonDowned { get; private set; }

    private void Update()
    {
        Direction = Input.GetAxisRaw(HorizontalAxis);
        ProcessJumpKey();
        ProcessMouseButtonDowned();
        ProcessAbilitytKey();
    }

    private void ProcessJumpKey()
    {
        JumpKeyDowned = Input.GetKey(JumpKey);
    }
    private void ProcessAbilitytKey()
    {
        AbilityKeyDowned = Input.GetKey(AbilityKey);
    }

    private void ProcessMouseButtonDowned()
    {
        MouseButtonDowned = Input.GetKeyDown(FireButton);
    }

}
