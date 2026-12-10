using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _lifeTime = 2f; // sekunde
    [SerializeField] private int _damage = 1;
    private Vector3 _direction;

    void Start()
    {
        Destroy(gameObject, _lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += _direction * _speed * Time.deltaTime;
    }

    public void SetDirection(Vector3 direction)
    {
        _direction = direction.normalized;
    }

    // 9. vježbe: na dodir se uništi. 10. vježbe: usput napravi štetu
    void OnTriggerEnter2D(Collider2D other)
    {
        Health health = other.GetComponent<Health>();
        if (health != null)
            health.TakeDamage(_damage);

        Destroy(gameObject);  // nestane i na zidu, i na neprijatelju
    }
}
