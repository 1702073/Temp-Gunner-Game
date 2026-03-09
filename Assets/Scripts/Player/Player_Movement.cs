using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(PlayerInput))]
[RequireComponent(typeof(Animator))]
public class Player_Movement : MonoBehaviour
{
    Player_Stats playerStats;

    private Rigidbody2D _rb;
    private Animator _animator;

    private Vector2 _moveAmount;

    private void Awake()
    {
        playerStats = GetComponent<Player_Stats>();
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    void Update()
    {
        _rb.linearVelocity = _moveAmount;

        if (_moveAmount != Vector2.zero)
        {
        _animator.SetFloat("xMovement", _moveAmount.x / playerStats.moveSpeed);
        _animator.SetFloat("yMovement", _moveAmount.y / playerStats.moveSpeed);
        }
    }

    public void Move(InputAction.CallbackContext ctx)
    {
        Vector2 inputVector = ctx.ReadValue<Vector2>();

        _moveAmount = inputVector * playerStats.moveSpeed;
    }
}