using System;
using System.Collections;  // zbog IEnumerator
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 3;

    [Header("Neranjivost nakon udarca")]
    [SerializeField] private float _invincibleTime = 1f;

    private int _currentHealth;
    private bool _isInvincible;
    private SpriteRenderer _spriteRenderer;

    // izvana se smije samo pročitati
    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;

    // event: izvana se smije samo pretplatiti (+=) i odjaviti (-=)
    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;

    void Awake()
    {
        _currentHealth = _maxHealth;
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void TakeDamage(int amount)
    {
        if (_currentHealth <= 0 || _isInvincible)
            return;  // mrtav ili neranjiv — ništa se ne događa

        _currentHealth = Mathf.Max(_currentHealth - amount, 0);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        if (_currentHealth == 0)
            OnDeath?.Invoke();
        else if (_invincibleTime > 0f)
            StartCoroutine(InvincibilityRoutine());
    }

    public void Heal(int amount)
    {
        _currentHealth = Mathf.Min(_currentHealth + amount, _maxHealth);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    // za respawn: vrati puno zdravlje
    public void ResetHealth()
    {
        _currentHealth = _maxHealth;
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    private IEnumerator InvincibilityRoutine()
    {
        _isInvincible = true;
        float timeLeft = _invincibleTime;

        while (timeLeft > 0f)
        {
            _spriteRenderer.enabled = !_spriteRenderer.enabled;  // treptanje
            yield return new WaitForSeconds(0.1f);  // ovdje korutina "spava"
            timeLeft -= 0.1f;
        }

        _spriteRenderer.enabled = true;  // na kraju sigurno vidljiv
        _isInvincible = false;
    }
}
