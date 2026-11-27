using System.Collections;
using UnityEngine;

/// <summary>
/// Floor portal that unlocks when chamber conditions are met.
/// Features 0.6s emergence animation and 0.8s entry transition according to GDD.
/// </summary>
public class DescentPortal : MonoBehaviour
{
    private static DescentPortal currentPortal;
    public static DescentPortal CurrentPortal
    {
        get
        {
            if (currentPortal == null) currentPortal = UnityEngine.Object.FindAnyObjectByType<DescentPortal>();
            return currentPortal;
        }
    }

    [SerializeField] private GameObject portalVisual;
    [SerializeField] private GameObject vortexVisual;
    [SerializeField] private BoxCollider2D triggerCollider;

    private bool isActive = false;
    private bool isFullySpawned = false;
    private bool hasTriggered = false;
    public bool IsTransitioning => hasTriggered;

    private SpriteRenderer ringRenderer;
    private SpriteRenderer vortexRenderer;
    private Vector3 baseRingScale = Vector3.one;
    private Vector3 baseVortexScale = Vector3.one;
    private float activeTimer = 0f;
    private ParticleSystem portalSparks;

    private void Awake()
    {
        currentPortal = this;

        if (triggerCollider == null)
        {
            triggerCollider = gameObject.AddComponent<BoxCollider2D>();
        }
        triggerCollider.isTrigger = true;
        triggerCollider.size = new Vector2(2.0f, 0.5f);
        triggerCollider.enabled = false;

        SetPortalVisible(false);
    }

    public void InitializeVisuals(GameObject ring, GameObject vortex)
    {
        portalVisual = ring;
        vortexVisual = vortex;

        if (portalVisual != null)
        {
            ringRenderer = portalVisual.GetComponent<SpriteRenderer>();
            baseRingScale = portalVisual.transform.localScale;
        }
        if (vortexVisual != null)
        {
            vortexRenderer = vortexVisual.GetComponent<SpriteRenderer>();
            baseVortexScale = vortexVisual.transform.localScale;
        }

        SetPortalVisible(false);
    }

    private void OnDisable()
    {
        if (currentPortal == this) currentPortal = null;
    }

    private void OnDestroy()
    {
        if (currentPortal == this) currentPortal = null;
    }

    public static void ActivateCurrentPortal()
    {
        if (CurrentPortal != null)
        {
            CurrentPortal.Activate();
        }
    }

    public void Activate()
    {
        if (isActive) return;
        isActive = true;
        StartCoroutine(SpawnSequence());
    }

    private IEnumerator SpawnSequence()
    {
        SetPortalVisible(true);
        CreateEnergySparks();
        SoundManager.Instance?.PlayPortalSpawn();

        // 0.75s dramatic emergence animation with overshoot
        float duration = 0.75f;
        float elapsed = 0f;

        if (portalVisual != null) portalVisual.transform.localScale = Vector3.zero;
        if (vortexVisual != null) vortexVisual.transform.localScale = Vector3.zero;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            // Overshoot curve for dramatic SNES pop-in
            float s = 1f + Mathf.Sin(t * Mathf.PI) * 0.35f;
            float ease = 1f - Mathf.Pow(1f - t, 3f);

            if (portalVisual != null)
            {
                portalVisual.transform.localScale = baseRingScale * (ease * s);
                portalVisual.transform.Rotate(0f, 0f, -180f * Time.deltaTime);
            }
            if (vortexVisual != null)
            {
                vortexVisual.transform.localScale = baseVortexScale * (ease * s * 1.15f);
                vortexVisual.transform.Rotate(0f, 0f, 420f * Time.deltaTime);
            }
            yield return null;
        }

        if (portalVisual != null) portalVisual.transform.localScale = baseRingScale;
        if (vortexVisual != null) vortexVisual.transform.localScale = baseVortexScale;
        isFullySpawned = true;

        if (triggerCollider != null)
        {
            triggerCollider.enabled = true;
        }
    }

    private void CreateEnergySparks()
    {
        if (portalSparks != null) return;
        var fxObj = new GameObject("PortalSparks");
        fxObj.transform.SetParent(transform);
        fxObj.transform.localPosition = new Vector3(0f, 0.05f, -0.1f);

        portalSparks = fxObj.AddComponent<ParticleSystem>();
        var main = portalSparks.main;
        main.startLifetime = 0.9f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 2.8f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.37f, 0.99f, 0.91f, 1f), new Color(0.72f, 0.51f, 1f, 1f));
        main.gravityModifier = -0.35f;
        main.maxParticles = 60;

        var emission = portalSparks.emission;
        emission.rateOverTime = 28f;

        var shape = portalSparks.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.95f;
        shape.rotation = new Vector3(70f, 0f, 0f);

        var renderer = fxObj.GetComponent<ParticleSystemRenderer>();
        renderer.sortingLayerName = "Default";
        renderer.sortingOrder = 17;
        var mat = new Material(Shader.Find("Sprites/Default"));
        renderer.material = mat;
    }

    private void SetPortalVisible(bool visible)
    {
        if (portalVisual != null) portalVisual.SetActive(visible);
        if (vortexVisual != null) vortexVisual.SetActive(visible);
    }

    private void Update()
    {
        if (!isActive || !isFullySpawned) return;

        activeTimer += Time.deltaTime;

        // Ring is ALWAYS visible and continuously rotating
        if (portalVisual != null)
        {
            portalVisual.transform.Rotate(0f, 0f, -65f * Time.deltaTime);
            float ringPulse = 1f + Mathf.Sin(activeTimer * 4f) * 0.05f;
            portalVisual.transform.localScale = baseRingScale * ringPulse;
        }

        // Spiral vortex spins fast and alternates prominence/form with the ring
        if (vortexVisual != null)
        {
            vortexVisual.transform.Rotate(0f, 0f, 260f * Time.deltaTime);

            // Smooth 0..1 alternation wave every ~1.8s
            float wave = 0.5f + 0.5f * Mathf.Sin(activeTimer * 3.5f);
            float vortexScaleMult = Mathf.Lerp(0.45f, 1.18f, wave);
            vortexVisual.transform.localScale = baseVortexScale * vortexScaleMult;

            if (vortexRenderer != null)
            {
                vortexRenderer.sortingOrder = wave > 0.5f ? 16 : 14;
                vortexRenderer.color = Color.Lerp(
                    new Color(0.72f, 0.51f, 1f, 0.35f),
                    new Color(0.75f, 1f, 1f, 1f),
                    wave);
            }

            if (ringRenderer != null)
            {
                ringRenderer.color = Color.Lerp(
                    Color.white,
                    new Color(0.65f, 0.95f, 1f, 1f),
                    1f - wave);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive || hasTriggered) return;
        if (other.CompareTag("Player") || other.GetComponent<PlayerController2D>() != null)
        {
            hasTriggered = true;
            StartCoroutine(EnterTransition(other.gameObject));
        }
    }

    private IEnumerator EnterTransition(GameObject player)
    {
        GameManager.Instance?.PauseTimer();

        var pc = player.GetComponent<PlayerController2D>();
        if (pc != null) pc.ControlsLocked = true;

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        SoundManager.Instance?.PlayPortalEnter();

        // 0.8s transition per GDD 2.1 & 2.3
        float duration = 0.8f;
        float elapsed = 0f;
        Vector3 initialScale = player.transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            player.transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, t);
            yield return null;
        }

        player.transform.localScale = initialScale;
        if (pc != null) pc.ControlsLocked = false;

        GameManager.Instance?.CompleteChamber();
    }
}
