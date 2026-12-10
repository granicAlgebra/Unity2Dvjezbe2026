using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _target;

    private SpriteRenderer _spriteRenderer;

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            Debug.Log("Stisnuli smo slovo C");
        }

        // Fire1 = lijevi klik, left ctrl ili gumb A na gamepadu
        if (Input.GetButtonDown("Fire1"))
        {
            Instantiate(_projectilePrefab, transform.position, Quaternion.identity);
            _spriteRenderer.color = Color.red;
            Debug.Log("Meta je na " + _target.position);
        }
    }
}