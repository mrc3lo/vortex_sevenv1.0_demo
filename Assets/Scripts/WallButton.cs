using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Wall button activated with E key within 1.2 units.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class WallButton : MonoBehaviour
{
    private static readonly List<WallButton> activeButtons = new List<WallButton>();

    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;

    private bool isPressed = false;
    private SpriteRenderer spriteRenderer;

    public bool IsPressed => isPressed;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        activeButtons.Add(this);
    }

    private void OnDisable()
    {
        activeButtons.Remove(this);
    }

    public static void TryInteractNearest(Vector3 playerPos, float maxDistance)
    {
        WallButton nearest = null;
        float minDist = maxDistance;

        foreach (var btn in activeButtons)
        {
            if (btn == null || btn.isPressed) continue;
            float dist = Vector2.Distance(playerPos, btn.transform.position);
            if (dist <= minDist)
            {
                minDist = dist;
                nearest = btn;
            }
        }

        nearest?.Press();
    }

    public void Press()
    {
        if (isPressed) return;
        isPressed = true;

        if (onSprite != null)
        {
            spriteRenderer.sprite = onSprite;
        }

        SoundManager.Instance?.PlayButtonPress();
        GameManager.Instance?.RegisterButtonActivated();
    }
}
