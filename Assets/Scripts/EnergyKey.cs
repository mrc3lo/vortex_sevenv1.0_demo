using UnityEngine;

/// <summary>
/// Energy Key collectible required to activate the chamber portal.
/// </summary>
[RequireComponent(typeof(CircleCollider2D), typeof(SpriteRenderer))]
public class EnergyKey : MonoBehaviour
{
    [SerializeField] private float bobSpeed = 3.0f;
    [SerializeField] private float bobAmplitude = 0.12f;

    private float initialY;
    private bool collected = false;

    private void Awake()
    {
        var col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.3f; // 0.6 u diameter
    }

    private void Start()
    {
        initialY = transform.position.y;
    }

    private void Update()
    {
        float newY = initialY + Mathf.Sin(Time.time * bobSpeed + transform.position.x) * bobAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (other.CompareTag("Player") || other.GetComponent<PlayerController2D>() != null)
        {
            collected = true;
            SoundManager.Instance?.PlayKeyPickup();
            GameManager.Instance?.RegisterKeyCollected();
            Destroy(gameObject);
        }
    }
}
