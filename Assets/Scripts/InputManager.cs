using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager
{
    InputControls inputControls;
    
    private Vector2 InputDirection => inputControls.Player.Move.ReadValue<Vector2>();
    public event Action OnAttackPressed;
    
    public InputManager()
    {
        Debug.Log("Input manager initialized");
        inputControls = new InputControls();
        inputControls.Enable();

        inputControls.Player.Attack.performed += OnAttackPerformed;
    }

    private void OnAttackPerformed(InputAction.CallbackContext obj)
    {
        OnAttackPressed.Invoke();
    }

    public Vector2 GetInputDirection() => InputDirection;
    // {
    //     return InputDirection;
    // }
    
    private void OnDestroy()
    {
        inputControls.Disable();
    }

    private void OnDisable()
    {
        inputControls.Disable();
    }
}
