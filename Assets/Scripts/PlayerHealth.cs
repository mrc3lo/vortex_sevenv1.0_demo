using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Controls player lives, damage taking, invulnerability frames, and respawning.
/// Features 1s control lock and level reset per GDD specifications.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    private static PlayerHealth instance;
    public static PlayerHealth Instance
    {
        get
        {
            if (instance == null) instance = UnityEngine.Object.FindAnyObjectByType<PlayerHealth>();
            return instance;
        }
    }

    public event Action<int> OnLivesChanged;

    [SerializeField] private int maxLives = 3;
    [SerializeField] private int currentLives = 3;
    [SerializeField] private float invulnerabilityDuration = 1.5f;

    private float invulnerabilityTimer = 0f;
    private Vector3 respawnPosition;
    private PlayerController2D controller;
    private bool isHandlingDamage = false;

    public int Lives => currentLives;
    public int MaxLives => maxLives;
    public bool IsInvulnerable => invulnerabilityTimer > 0f;

    private void Awake()
    {
        instance = this;
        currentLives = maxLives;
        controller = GetComponent<PlayerController2D>();
        respawnPosition = transform.position;
    }

    private void Update()
    {
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
        }
    }

    public void SetRespawnPoint(Vector3 point)
    {
        respawnPosition = point;
    }

    public void TakeDamage(bool ignoreInvulnerability = false)
    {
        if (GameManager.Instance != null && GameManager.Instance.State != GamePlayState.Playing)
            return;

        if (DescentPortal.CurrentPortal != null && DescentPortal.CurrentPortal.IsTransitioning)
            return;

        if (!ignoreInvulnerability && (IsInvulnerable || isHandlingDamage))
            return;

        isHandlingDamage = true;
        StartCoroutine(DamageRoutine());
    }

    private IEnumerator DamageRoutine()
    {
        currentLives--;
        invulnerabilityTimer = invulnerabilityDuration;

        SoundManager.Instance?.PlayHurt();
        OnLivesChanged?.Invoke(currentLives);

        if (controller != null)
        {
            controller.ControlsLocked = true;
            controller.TriggerHit();
        }

        if (currentLives <= 0)
        {
            GameManager.Instance?.TriggerGameOver();
            isHandlingDamage = false;
            yield break;
        }

        // 1s wait with controls locked per GDD 2.2
        yield return new WaitForSeconds(1.0f);

        Respawn();
        GameManager.Instance?.OnPlayerDamaged();

        if (controller != null)
        {
            controller.ControlsLocked = false;
        }

        isHandlingDamage = false;
    }

    public void Respawn()
    {
        transform.position = respawnPosition;
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void ResetLives()
    {
        currentLives = maxLives;
        invulnerabilityTimer = 0f;
        isHandlingDamage = false;
        if (controller != null) controller.ControlsLocked = false;
        OnLivesChanged?.Invoke(currentLives);
        Respawn();
    }
}
