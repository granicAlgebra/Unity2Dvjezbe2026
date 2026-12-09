using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int _value = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        // samo igrač skuplja — ne neprijatelj ni projektil
        if (!other.CompareTag("Player"))
            return;

        CoinCounter counter = other.GetComponent<CoinCounter>();
        if (counter != null)
            counter.AddCoins(_value);

        Destroy(gameObject);
    }
}
