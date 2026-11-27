using UnityEngine;

/// <summary>
/// Hazard spikes or death zones that damage the player on contact.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class HazardSpikes : MonoBehaviour
{
    private void Awake()
    {
        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<PlayerController2D>() != null)
        {
            PlayerHealth.Instance?.TakeDamage();
        }
    }
}
