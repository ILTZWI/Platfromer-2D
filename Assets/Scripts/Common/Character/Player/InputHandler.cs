using System;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const KeyCode JumpKey = KeyCode.Space;
    private const KeyCode AbilityKey = KeyCode.E;
    private const KeyCode FireButton = KeyCode.Mouse0;

    public float Direction { get; private set; }
    public bool JumpKeyDowned { get; private set; }
    public bool AbilityKeyDown { get; private set; }
    public bool MouseButtonDowned { get; private set; }

    public event Action AbilityKeyDowned;

    private void Update()
    {
        Direction = Input.GetAxisRaw(HorizontalAxis);
        ProcessJumpKey();
        ProcessMouseButtonDowned();
        ProcessAbilitytKey();

        if (AbilityKeyDown)
        {
            AbilityKeyDowned?.Invoke();
        }
    }

    private void ProcessJumpKey()
    {
        JumpKeyDowned = Input.GetKey(JumpKey);
    }
    private void ProcessAbilitytKey()
    {
        AbilityKeyDown = Input.GetKey(AbilityKey);
    }

    private void ProcessMouseButtonDowned()
    {
        MouseButtonDowned = Input.GetKeyDown(FireButton);
    }

}
