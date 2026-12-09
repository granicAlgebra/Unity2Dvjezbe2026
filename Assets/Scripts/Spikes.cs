using UnityEngine;

public class Spikes : MonoBehaviour
{
    [SerializeField] private int _damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        // na 10. vježbama umjesto ispisa:
        // other.GetComponent<Health>().TakeDamage(_damage);
        Debug.Log("Au! Šteta: " + _damage);
    }
}
