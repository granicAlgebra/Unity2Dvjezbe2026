using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    // enum je vlastiti tip s popisom imenovanih vrijednosti —
    // bolje od hrpe boolova (isWaiting, isWalking...) koji se mogu sukobiti
    private enum State { Patrol, Wait, Attack }

    [SerializeField] private Transform _pointA;
    [SerializeField] private Transform _pointB;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _waitTime = 1f;
    [SerializeField] private int _damage = 1;

    [Header("Bonus: napad izbliza")]
    [SerializeField] private Transform _player;  // prazno = bonus je isključen
    [SerializeField] private float _attackRange = 1.5f;

    private State _state = State.Patrol;
    private Transform _target;
    private float _waitLeft;
    private SpriteRenderer _spriteRenderer;
    private Health _health;

    void Awake()
    {
        _target = _pointB;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _health = GetComponent<Health>();
    }

    void OnEnable() => _health.OnDeath += Die;
    void OnDisable() => _health.OnDeath -= Die;  // odjava, inače ostaje visjeti na mrtvom objektu

    void Update()
    {
        if (_player != null)
            UpdateAttackState();

        switch (_state)
        {
            case State.Patrol:
                Patrol();
                break;

            case State.Wait:
                _waitLeft -= Time.deltaTime;  // timer u Updateu, bez korutine
                if (_waitLeft <= 0f)
                    _state = State.Patrol;
                break;

            case State.Attack:
                // samo gleda u lika; pravi napad dolazi kasnije
                _spriteRenderer.flipX = _player.position.x < transform.position.x;
                break;
        }
    }

    private void Patrol()
    {
        transform.position = Vector2.MoveTowards(transform.position, _target.position, _speed * Time.deltaTime);
        _spriteRenderer.flipX = _target.position.x < transform.position.x;

        if (Vector2.Distance(transform.position, _target.position) < 0.05f)
        {
            _target = _target == _pointA ? _pointB : _pointA;  // okreni se prema drugoj točki
            _waitLeft = _waitTime;
            _state = State.Wait;
        }
    }

    // novo stanje = nova vrijednost u enumu + novi case
    private void UpdateAttackState()
    {
        float distance = Vector2.Distance(transform.position, _player.position);

        if (distance < _attackRange && _state != State.Attack)
        {
            _state = State.Attack;
            Debug.Log("Napad!");
        }
        else if (distance >= _attackRange && _state == State.Attack)
        {
            _state = State.Patrol;
        }
    }

    // collider je trigger, pa lik prolazi kroz neprijatelja —
    // Stay, ne Enter: šteta ide dok god se dodiruju (Health je uspori neranjivošću)
    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Health health = other.GetComponent<Health>();
        if (health != null)
            health.TakeDamage(_damage);
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
