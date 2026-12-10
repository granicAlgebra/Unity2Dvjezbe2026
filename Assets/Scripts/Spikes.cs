using UnityEngine;

public class Spikes : MonoBehaviour
{
    [SerializeField] private int _damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        // šiljci ne znaju ništa o zdravlju — samo pozovu TakeDamage
        Health health = other.GetComponent<Health>();
        if (health != null)
            health.TakeDamage(_damage);
    }
}
