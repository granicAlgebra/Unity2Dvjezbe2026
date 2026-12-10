using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidbody;
    private PlayerMovement _movement;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _movement = GetComponent<PlayerMovement>();
    }

    // Animation Event na Player_running — na 13. vježbama ovdje ide zvuk koraka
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
        _animator.SetBool("IsGrounded", _movement.IsGrounded);

        // Fire1 = lijevi klik, left ctrl ili gumb A na gamepadu
        if (Input.GetButtonDown("Fire1"))
            _animator.SetTrigger("Attack");
    }

    // poziva PlayerMovement u trenutku stvarnog skoka (i double jumpa)
    public void PlayJump()
    {
        _animator.SetTrigger("Jump");
    }
}
