using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Kretanje")]
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _jumpForce = 14f;

    [Header("Provjera tla")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _groundCheckRadius = 0.1f;
    [SerializeField] private LayerMask _groundLayer;

    [Header("Coyote time i double jump")]
    [SerializeField] private float _coyoteTime = 0.1f;
    [SerializeField] private int _extraJumps = 1;  // 1 = double jump, 2 = triple jump

    [Header("Wall jump (bonus)")]
    [SerializeField] private Transform _wallCheckLeft;
    [SerializeField] private Transform _wallCheckRight;
    [SerializeField] private Vector2 _wallJumpForce = new Vector2(8f, 14f);

    private Rigidbody2D _rigidbody;
    private PlayerAnimation _playerAnimation;

    private float _inputX;
    private bool _jumpRequested;
    private bool _isGrounded;
    private float _coyoteLeft;
    private int _extraJumpsLeft;
    private int _wallSide;  // -1 zid lijevo, 1 zid desno, 0 nema zida
    private float _lockLeft;  // koliko još traje odraz bez kontrole

    // druge skripte smiju pročitati, ali ne i promijeniti
    public bool IsGrounded => _isGrounded;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _playerAnimation = GetComponent<PlayerAnimation>();
    }

    void Update()
    {
        // tipke čitamo u Update — GetButtonDown traje samo jedan frame
        // imena iz Input Managera, pa rade i tipkovnica i gamepad
        _inputX = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump"))
            _jumpRequested = true;
    }

    void FixedUpdate()
    {
        UpdateGroundState();
        _wallSide = _isGrounded ? 0 : CheckWall();  // zid gledamo samo u zraku

        if (_lockLeft > 0f)
            _lockLeft -= Time.fixedDeltaTime;  // odraz traje, tipke čekaju
        else
            _rigidbody.linearVelocity = new Vector2(_inputX * _speed, _rigidbody.linearVelocity.y);

        if (_jumpRequested)
            TryJump();

        _jumpRequested = false;  // zahtjev vrijedi samo jedan fizički korak
    }

    private void UpdateGroundState()
    {
        _isGrounded = CheckGrounded();

        if (_isGrounded)
        {
            _coyoteLeft = _coyoteTime;  // na tlu je timer pun
            _extraJumpsLeft = _extraJumps;  // i skokovi se napune
        }
        else
        {
            _coyoteLeft -= Time.fixedDeltaTime;  // u zraku odbrojava
        }
    }

    private void TryJump()
    {
        if (_coyoteLeft > 0f)  // s tla ili tik nakon ruba
        {
            Jump();
            _coyoteLeft = 0f;
        }
        else if (_wallSide != 0)  // uz zid ima prednost pred skokom u zraku
        {
            WallJump();
        }
        else if (_extraJumpsLeft > 0)  // u zraku, ako je ostalo skokova
        {
            Jump();
            _extraJumpsLeft--;
        }
    }

    private void Jump()
    {
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpForce);
        _isGrounded = false;  // od ovog trena više ne stojimo na tlu
        _playerAnimation.PlayJump();
    }

    private void WallJump()
    {
        // suprotno od zida i prema gore
        _rigidbody.linearVelocity = new Vector2(-_wallSide * _wallJumpForce.x, _wallJumpForce.y);
        _lockLeft = 0.2f;  // 0,2 s tipke lijevo/desno ne diraju brzinu
        _playerAnimation.PlayJump();
    }

    private bool CheckGrounded()
    {
        // dok lik ide gore, prolazi kroz one-way platformu — to nije tlo
        if (_rigidbody.linearVelocity.y > 0.1f)
            return false;

        // ima li ijedan collider na layeru Ground unutar kruga?
        Collider2D hit = Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundLayer);
        return hit != null;
    }

    private int CheckWall()
    {
        if (_wallCheckLeft == null || _wallCheckRight == null)
            return 0;  // wall jump nije postavljen

        if (Physics2D.OverlapCircle(_wallCheckLeft.position, _groundCheckRadius, _groundLayer) != null)
            return -1;
        if (Physics2D.OverlapCircle(_wallCheckRight.position, _groundCheckRadius, _groundLayer) != null)
            return 1;
        return 0;
    }

    // crta krugove u Scene viewu kad je lik odabran — samo za nas, ne u igri
    void OnDrawGizmosSelected()
    {
        if (_groundCheck != null)
        {
            Gizmos.color = _isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckRadius);
        }

        // zid: zeleno kad ta strana dodiruje zid, žuto kad ne
        if (_wallCheckLeft != null)
        {
            Gizmos.color = _wallSide == -1 ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(_wallCheckLeft.position, _groundCheckRadius);
        }

        if (_wallCheckRight != null)
        {
            Gizmos.color = _wallSide == 1 ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(_wallCheckRight.position, _groundCheckRadius);
        }
    }
}
