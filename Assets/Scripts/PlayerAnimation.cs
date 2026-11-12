using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidbody;
    private PlayerPlatformerController _playerPlatformerController;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _playerPlatformerController = GetComponent<PlayerPlatformerController>();
    }

    public void OnStepAnimationEvent()
    {
        Debug.Log("Step");
    }

    void LateUpdate()
    {
        bool isMoving = false;

        if (Mathf.Abs(_rigidbody.linearVelocity.x) > 0.01f)
        {
            isMoving = true;
            _spriteRenderer.flipX = _rigidbody.linearVelocity.x < 0;    
        }
        _animator.SetBool("IsRunning", isMoving);

        if (Input.GetKeyDown(KeyCode.Space) && _playerPlatformerController.CanJump)
        {
            _animator.SetTrigger("Jump");
        }

        _animator.SetBool("IsGrounded", _playerPlatformerController.IsGrounded);


        if (Input.GetMouseButtonDown(0))
            _animator.SetTrigger("Attack");
    }
}
