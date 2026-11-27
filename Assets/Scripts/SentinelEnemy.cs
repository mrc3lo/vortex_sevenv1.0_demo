using UnityEngine;

/// <summary>
/// Enemy drone that patrols horizontally, waits at endpoints, and damages the player.
/// </summary>
[RequireComponent(typeof(CircleCollider2D), typeof(SpriteRenderer))]
public class SentinelEnemy : MonoBehaviour
{
    [SerializeField] private float patrolDistance = 6.0f;
    [SerializeField] private float patrolSpeed = 2.0f;
    [SerializeField] private float waitTimeAtEdge = 0.5f;

    [SerializeField] private Sprite patrolSprite;
    [SerializeField] private Sprite waitSprite;

    private Vector3 startPosition;
    private float direction = 1.0f;
    private float currentOffset = 0.0f;
    private float waitTimer = 0.0f;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        var col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
    }

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            if (waitSprite != null) spriteRenderer.sprite = waitSprite;
            return;
        }

        if (patrolSprite != null) spriteRenderer.sprite = patrolSprite;

        currentOffset += direction * patrolSpeed * Time.deltaTime;
        transform.position = startPosition + Vector3.right * currentOffset;

        if (Mathf.Abs(currentOffset) >= patrolDistance * 0.5f)
        {
            currentOffset = Mathf.Sign(currentOffset) * (patrolDistance * 0.5f);
            direction = -direction;
            waitTimer = waitTimeAtEdge;
            spriteRenderer.flipX = direction < 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<PlayerController2D>() != null)
        {
            PlayerHealth.Instance?.TakeDamage();
        }
    }
}
