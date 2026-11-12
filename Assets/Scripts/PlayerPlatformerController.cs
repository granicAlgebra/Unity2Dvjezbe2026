using UnityEngine;

public class PlayerPlatformerController : MonoBehaviour
{
    public bool IsGrounded => _isGrounded;
    public bool CanJump => _canJump;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private LayerMask _groundMask;

    [Header("Collision check parameters")]
    [SerializeField] private float _distance;
    [SerializeField] private float _radius;

    private Rigidbody2D _rigidbody;
    private bool _isGrounded;
    private bool _canJump;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");

        _rigidbody.linearVelocity = new Vector2(x * _speed, _rigidbody.linearVelocity.y);

            
        var hit = Physics2D.CircleCast((Vector2)transform.position - (Vector2.up * _distance), _radius, Vector2.down, 0, _groundMask);
        _isGrounded = hit.collider != null;

        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            //Debug.(transform.position, transform.position + (Vector3.down * 2f), Color.red);
            //Debug.Break();
            _canJump = true;
            _rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode2D.Impulse);
        }
        else if (!_isGrounded && _canJump)
            _canJump = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position - (Vector3.up * _distance), _radius);
    }
}
