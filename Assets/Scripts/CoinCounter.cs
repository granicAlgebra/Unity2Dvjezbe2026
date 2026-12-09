using UnityEngine;

public class CoinCounter : MonoBehaviour
{
    private int _coins;

    // druge skripte smiju pročitati, ali ne i promijeniti
    public int Coins => _coins;

    public void AddCoins(int amount)
    {
        _coins += amount;
        Debug.Log("Novčići: " + _coins);  // HUD s TextMeshPro dolazi na 11. vježbama
    }
}
