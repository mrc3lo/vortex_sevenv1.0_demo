using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Moving platform for Chambers 3-5 with pause at endpoints.
/// Carries rider GameObjects smoothly without distorting transforms or scales.
/// </summary>
[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private float moveDistance = 4.0f;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float waitTimeAtEdge = 0.5f;

    private Vector3 startPosition;
    private float direction = 1.0f;
    private float currentOffset = 0.0f;
    private float waitTimer = 0.0f;

    private readonly List<Transform> riders = new List<Transform>();

    private void Start()
    {
        startPosition = transform.position;
    }

    private void OnDisable()
    {
        riders.Clear();
    }

    private void Update()
    {
        Vector3 prevPos = transform.position;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
        }
        else
        {
            currentOffset += direction * moveSpeed * Time.deltaTime;
            transform.position = startPosition + Vector3.right * currentOffset;

            if (Mathf.Abs(currentOffset) >= moveDistance * 0.5f)
            {
                currentOffset = Mathf.Sign(currentOffset) * (moveDistance * 0.5f);
                direction = -direction;
                waitTimer = waitTimeAtEdge;
            }
        }

        Vector3 delta = transform.position - prevPos;
        if (delta.sqrMagnitude > 0.0000001f)
        {
            for (int i = riders.Count - 1; i >= 0; i--)
            {
                if (riders[i] == null)
                {
                    riders.RemoveAt(i);
                    continue;
                }
                riders[i].position += delta;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.GetComponent<PlayerController2D>() != null)
        {
            foreach (var contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    if (!riders.Contains(collision.transform))
                    {
                        riders.Add(collision.transform);
                    }
                    break;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        riders.Remove(collision.transform);
    }
}
