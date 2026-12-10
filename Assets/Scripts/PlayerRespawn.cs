using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Health _health;
    private Rigidbody2D _rigidbody;
    private Vector2 _startPosition;

    void Awake()
    {
        _health = GetComponent<Health>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _startPosition = _rigidbody.position;
    }

    void OnEnable() => _health.OnDeath += Respawn;  // pretplata
    void OnDisable() => _health.OnDeath -= Respawn;  // odjava

    private void Respawn()
    {
        // rigidbody, ne transform: Interpolate bi vratio staru poziciju
        _rigidbody.position = _startPosition;
        _rigidbody.linearVelocity = Vector2.zero;
        _health.ResetHealth();
    }
}
