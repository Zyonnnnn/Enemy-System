using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerBehaviour : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float moveSpeed, jumpForce;
    
    InputManager inputManager;
    private void Awake()
    {
        inputManager = new InputManager();
        inputManager.OnAttackPressed += HandleAttack;
        
        rb = GetComponent<Rigidbody>();
    }
    
    private void FixedUpdate()
    {
        var moveX = inputManager.GetInputDirection().x * (moveSpeed * 100) * Time.deltaTime;
        var moveZ = inputManager.GetInputDirection().y * (moveSpeed * 100) * Time.deltaTime;
        
        rb.linearVelocity = new Vector3(moveX, rb.linearVelocity.y, moveZ);
    }
    
    private void HandleAttack()
    {
        Debug.Log("dalhe");
    }

    void OnJumpPerformed(InputAction.CallbackContext obj)
    {
        Debug.Log("Jump");
    }
}