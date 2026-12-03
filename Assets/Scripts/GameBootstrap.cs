using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Master bootstrap and chamber generator for Vortex 7.
/// Assembles chambers 1 through 7 at runtime with the loaded sprites, physics, enemies and interactables.
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    private static GameBootstrap instance;
    private static GameObject currentChamberRoot;

    private Sprite groundSprite;
    private Sprite staticPlatformSprite;
    private Sprite movingPlatformSprite;
    private Sprite spikesSprite;
    private Sprite spikesWallSprite;
    private Sprite keySprite;
    private Sprite buttonOffSprite;
    private Sprite buttonOnSprite;
    private Sprite portalRingSprite;
    private Sprite portalVortexSprite;

    private Sprite bgStableSprite;
    private Sprite bgHaulSprite;
    private Sprite bgCoreSprite;

    private Sprite playerIdleSprite;
    private Sprite playerRunSprite;
    private Sprite playerJumpSprite;
    private Sprite playerFallSprite;
    private Sprite playerHitSprite;

    private Sprite sentinelPatrolSprite;
    private Sprite sentinelWaitSprite;

    private GameObject playerObject;
    private GameObject backgroundObject;
    private SpriteRenderer backgroundRenderer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoStart()
    {
        if (instance != null) return;
        var boot = new GameObject("Vortex7_System");
        boot.AddComponent<GameBootstrap>();
    }

    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);

        LoadAllAssets();
        SetupServices();
        SetupCamera();
        SetupBackground();
        SetupPlayer();

        if (backgroundObject != null) backgroundObject.SetActive(false);
        if (playerObject != null) playerObject.SetActive(false);
        GameManager.Instance?.SetState(GamePlayState.Intro);
    }

    private void LoadAllAssets()
    {
        groundSprite = LoadSprite("Art/Environment/tile_ground_stable", "Assets/Art/Environment/tile_ground_stable.png");
        staticPlatformSprite = LoadSprite("Art/Environment/platform_static", "Assets/Art/Environment/platform_static.png");
        movingPlatformSprite = LoadSprite("Art/Environment/platform_moving", "Assets/Art/Environment/platform_moving.png");
        spikesSprite = LoadSprite("Art/Environment/hazard_spikes", "Assets/Art/Environment/hazard_spikes.png");
        spikesWallSprite = LoadSprite("Art/Environment/hazard_spikes_wall", "Assets/Art/Environment/hazard_spikes_wall.png");

        keySprite = LoadSprite("Art/Interactables/key_energy", "Assets/Art/Interactables/key_energy.png");
        buttonOffSprite = LoadSprite("Art/Interactables/button_wall_off", "Assets/Art/Interactables/button_wall_off.png");
        buttonOnSprite = LoadSprite("Art/Interactables/button_wall_on", "Assets/Art/Interactables/button_wall_on.png");
        portalRingSprite = LoadSprite("Art/Interactables/portal_floor_anim", "Assets/Art/Interactables/portal_floor_anim.png");
        portalVortexSprite = LoadSprite("Art/Interactables/portal_vortex_fx", "Assets/Art/Interactables/portal_vortex_fx.png");

        bgStableSprite = LoadSprite("Art/Backgrounds/bg_chamber_stable", "Assets/Art/Backgrounds/bg_chamber_stable.png");
        bgHaulSprite = LoadSprite("Art/Backgrounds/bg_chamber_haul", "Assets/Art/Backgrounds/bg_chamber_haul.png");
        bgCoreSprite = LoadSprite("Art/Backgrounds/bg_chamber_core", "Assets/Art/Backgrounds/bg_chamber_core.png");

        playerIdleSprite = LoadSprite("Art/Characters/player_idle", "Assets/Art/Characters/player_idle.png");
        playerRunSprite = LoadSprite("Art/Characters/player_run", "Assets/Art/Characters/player_run.png");
        playerJumpSprite = LoadSprite("Art/Characters/player_jump", "Assets/Art/Characters/player_jump.png");
        playerFallSprite = LoadSprite("Art/Characters/player_fall", "Assets/Art/Characters/player_fall.png");
        playerHitSprite = LoadSprite("Art/Characters/player_hit", "Assets/Art/Characters/player_hit.png");

        sentinelPatrolSprite = LoadSprite("Art/Enemies/centinela_patrol", "Assets/Art/Enemies/centinela_patrol.png");
        sentinelWaitSprite = LoadSprite("Art/Enemies/centinela_wait", "Assets/Art/Enemies/centinela_wait.png");
    }

    private static Sprite LoadSprite(string resourcePath, string editorAssetPath)
    {
        var s = Resources.Load<Sprite>(resourcePath);
        if (s != null) return s;
#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(editorAssetPath);
#else
        return null;
#endif
    }

    private void SetupServices()
    {
        if (gameObject.GetComponent<SoundManager>() == null) gameObject.AddComponent<SoundManager>();
        if (gameObject.GetComponent<GameManager>() == null) gameObject.AddComponent<GameManager>();
        if (gameObject.GetComponent<ChamberHUD>() == null) gameObject.AddComponent<ChamberHUD>();
        if (gameObject.GetComponent<IntroScreen>() == null) gameObject.AddComponent<IntroScreen>();
    }

    private void SetupCamera()
    {
        var cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("Main Camera");
            cam = go.AddComponent<Camera>();
            go.tag = "MainCamera";
        }
        cam.orthographic = true;
        cam.orthographicSize = 6.2f;
        cam.transform.position = new Vector3(0f, 0.5f, -10f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.05f, 0.1f);
    }

    private void SetupBackground()
    {
        backgroundObject = new GameObject("ChamberBackground");
        backgroundRenderer = backgroundObject.AddComponent<SpriteRenderer>();
        backgroundRenderer.sortingLayerName = "Default";
        backgroundRenderer.sortingOrder = -50;
        backgroundObject.transform.position = new Vector3(0f, 0.5f, 5f);
        backgroundObject.transform.localScale = new Vector3(0.72f, 0.72f, 1f);
    }

    private void SetupPlayer()
    {
        playerObject = new GameObject("AstronautPlayer");
        playerObject.tag = "Player";
        playerObject.transform.position = new Vector3(-7f, -1.8f, 0f);

        var sr = playerObject.AddComponent<SpriteRenderer>();
        sr.sprite = playerIdleSprite;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 20;
        // Sprites are normalized at 1024x1024 with PPU=512 (character height ~1.6u)
        playerObject.transform.localScale = Vector3.one;

        var rb = playerObject.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 1.8f;

        var col = playerObject.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.75f, 1.45f);
        col.offset = new Vector2(0f, -0.08f);

        var controller = playerObject.AddComponent<PlayerController2D>();
        controller.JumpForce = 10.0f;
        controller.MaxSpeed = 5.5f;
        // Inject sprites into private fields using reflection
        SetPrivateField(controller, "idleSprite", playerIdleSprite);
        SetPrivateField(controller, "runSprite", playerRunSprite);
        SetPrivateField(controller, "jumpSprite", playerJumpSprite);
        SetPrivateField(controller, "fallSprite", playerFallSprite);
        SetPrivateField(controller, "hitSprite", playerHitSprite);

        var health = playerObject.AddComponent<PlayerHealth>();
        health.SetRespawnPoint(playerObject.transform.position);

        // Camera follow
        var camFollow = Camera.main.gameObject.GetComponent<SmoothCameraFollow>() ?? Camera.main.gameObject.AddComponent<SmoothCameraFollow>();
        camFollow.SetTarget(playerObject.transform);
    }

    public static void LoadChamber(int chamberIndex)
    {
        if (instance == null) instance = Object.FindAnyObjectByType<GameBootstrap>();
        if (instance == null) return;
        instance.BuildChamber(chamberIndex);
    }

    public static void ReloadCurrentChamberObjects()
    {
        if (instance == null) instance = Object.FindAnyObjectByType<GameBootstrap>();
        if (instance == null || GameManager.Instance == null) return;
        instance.BuildChamber(GameManager.Instance.CurrentChamber, keepPlayerPos: false);
    }

    public static void EnterIntroMode()
    {
        if (instance == null) instance = Object.FindAnyObjectByType<GameBootstrap>();
        if (instance == null) return;

        var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var r in roots)
        {
            if (r != null && (r.name.StartsWith("Chamber_") || r.name == "Sentinel" || r.name == "MovingPlatform"))
            {
                r.SetActive(false);
                r.name = "Chamber_PendingDestroy";
                if (Application.isPlaying)
                {
                    Destroy(r);
                }
                else
                {
                    DestroyImmediate(r);
                }
            }
        }

        if (instance.backgroundObject != null) instance.backgroundObject.SetActive(false);
        if (instance.playerObject != null) instance.playerObject.SetActive(false);
    }

    private void BuildChamber(int index, bool keepPlayerPos = false)
    {
        if (backgroundObject != null) backgroundObject.SetActive(true);
        if (playerObject != null) playerObject.SetActive(true);
        SoundManager.Instance?.PlayChamberMusic(index);

        if (groundSprite == null)
        {
            LoadAllAssets();
        }

        // Clean up any existing chambers or lingering chamber entities
        var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var r in roots)
        {
            if (r != null && (r.name.StartsWith("Chamber_") || r.name == "Sentinel" || r.name == "MovingPlatform"))
            {
                r.SetActive(false);
                r.name = "Chamber_PendingDestroy";
                if (Application.isPlaying)
                {
                    Destroy(r);
                }
                else
                {
                    DestroyImmediate(r);
                }
            }
        }
        currentChamberRoot = new GameObject($"Chamber_{index}_Geometry");

        // Environment Background & Gravity per GDD
        if (index <= 2)
        {
            backgroundRenderer.sprite = bgStableSprite;
            SetPlayerGravity(1.8f); // 18 u/s^2
        }
        else if (index <= 5)
        {
            backgroundRenderer.sprite = bgHaulSprite;
            SetPlayerGravity(1.8f);
        }
        else
        {
            backgroundRenderer.sprite = bgCoreSprite;
            SetPlayerGravity(1.2f); // Low gravity 12 u/s^2
        }

        Vector3 spawnPoint = new Vector3(-7f, -1.8f, 0f);
        if (!keepPlayerPos && playerObject != null)
        {
            playerObject.transform.position = spawnPoint;
            playerObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            PlayerHealth.Instance?.SetRespawnPoint(spawnPoint);
        }

        // Base ground
        CreateBlock("Ground_Left", new Vector2(-5.5f, -3.2f), new Vector2(7f, 1f), groundSprite);
        CreateBlock("Ground_Right", new Vector2(5.5f, -3.2f), new Vector2(7f, 1f), groundSprite);

        // Floor Portal in center pit
        CreatePortal(new Vector2(0f, -3.0f));

        // Spikes on ground gap
        CreateSpikes(new Vector2(-1.5f, -3.4f), 1.0f);
        CreateSpikes(new Vector2(1.5f, -3.4f), 1.0f);

        // Outer Chamber Walls
        CreateBlock("Wall_Left", new Vector2(-9.2f, 1f), new Vector2(0.8f, 10f), groundSprite);
        CreateBlock("Wall_Right", new Vector2(9.2f, 1f), new Vector2(0.8f, 10f), groundSprite);

        // Specific Chamber Architectures according to Table 1 of GDD
        switch (index)
        {
            case 1:
                // Chamber 1: Tutorial (1 button, 0 keys, 0 enemies, no time limit)
                GameManager.Instance.SetupChamber(1, 1, 0, 0f);
                CreateBlock("Plat_1", new Vector2(-3.5f, -1.50f), new Vector2(3.5f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(-3.5f, -0.70f));
                break;

            case 2:
                // Chamber 2: (2 buttons, 1 key, 0 enemies, no time limit)
                GameManager.Instance.SetupChamber(2, 2, 1, 0f);
                CreateBlock("Plat_1", new Vector2(-4.0f, -1.0f), new Vector2(3.2f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(-4.0f, -0.2f));
                CreateBlock("Plat_2", new Vector2(2.5f, 0.8f), new Vector2(3.5f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(3.5f, 1.6f));
                CreateKey(new Vector2(1.5f, 1.6f));
                break;

            case 3:
                // Chamber 3: (2 buttons, 1 key, 1 enemy, 1 moving platform)
                GameManager.Instance.SetupChamber(3, 2, 1, 0f);
                CreateBlock("Plat_1", new Vector2(-5.0f, -0.8f), new Vector2(3.0f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(-5.0f, 0.0f));
                CreateMovingPlatform(new Vector2(0f, 0.2f), 4.0f);
                CreateBlock("Plat_2", new Vector2(5.0f, 1.2f), new Vector2(3.0f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(5.0f, 2.0f));
                CreateKey(new Vector2(0f, 1.2f));
                CreateSentinel(new Vector2(4.5f, -1.8f), 5.0f);
                break;

            case 4:
                // Chamber 4: (3 buttons, 1 key, 2 enemies, 60s timer)
                GameManager.Instance.SetupChamber(4, 3, 1, 60f);
                CreateBlock("Plat_1", new Vector2(-5.0f, -0.8f), new Vector2(3.0f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(-5.0f, 0.0f));
                CreateMovingPlatform(new Vector2(0f, 0.4f), 4.0f);
                CreateBlock("Plat_2", new Vector2(4.5f, 1.2f), new Vector2(3.2f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(4.5f, 2.0f));
                CreateBlock("Plat_3", new Vector2(-2.0f, 2.5f), new Vector2(2.8f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(-2.0f, 3.3f));
                CreateKey(new Vector2(-0.5f, 3.3f));
                CreateSentinel(new Vector2(-4.0f, -2.0f), 4.0f);
                CreateSentinel(new Vector2(3.5f, -2.0f), 4.0f);
                break;

            case 5:
                // Chamber 5: (3 buttons, 2 keys, 2 enemies, 2 moving platforms, 50s timer)
                GameManager.Instance.SetupChamber(5, 3, 2, 50f);
                CreateMovingPlatform(new Vector2(-3.5f, -0.6f), 3.5f);
                CreateButton(new Vector2(-6.0f, 0.4f));
                CreateMovingPlatform(new Vector2(3.5f, 0.8f), 3.5f);
                CreateButton(new Vector2(6.0f, 1.8f));
                CreateBlock("Plat_Mid", new Vector2(0f, 2.2f), new Vector2(2.8f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(0f, 3.0f));
                CreateKey(new Vector2(-3.5f, 1.2f));
                CreateKey(new Vector2(3.5f, 2.4f));
                CreateSentinel(new Vector2(-3.0f, -2.0f), 4.5f);
                CreateSentinel(new Vector2(3.0f, -2.0f), 4.5f);
                break;

            case 6:
                // Chamber 6: (4 buttons, 2 keys, 3 enemies, 45s timer, low gravity)
                GameManager.Instance.SetupChamber(6, 4, 2, 45f);
                CreateBlock("Plat_1", new Vector2(-5.5f, -0.8f), new Vector2(2.5f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(-5.5f, 0.0f));
                CreateBlock("Plat_2", new Vector2(-1.5f, 0.6f), new Vector2(2.5f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(-1.5f, 1.4f));
                CreateBlock("Plat_3", new Vector2(2.5f, 1.8f), new Vector2(2.5f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(2.5f, 2.6f));
                CreateBlock("Plat_4", new Vector2(6.0f, 3.0f), new Vector2(2.5f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(6.0f, 3.8f));
                CreateKey(new Vector2(-1.5f, 2.0f));
                CreateKey(new Vector2(4.5f, 3.8f));
                CreateSentinel(new Vector2(-5.0f, -2.0f), 4.0f);
                CreateSentinel(new Vector2(0f, -2.0f), 4.0f);
                CreateSentinel(new Vector2(5.0f, -2.0f), 4.0f);
                break;

            case 7:
                // Chamber 7: Final (4 buttons, 3 keys, 4 enemies, 40s timer, low gravity)
                GameManager.Instance.SetupChamber(7, 4, 3, 40f);
                CreateMovingPlatform(new Vector2(-4.0f, -0.5f), 4.0f);
                CreateButton(new Vector2(-6.5f, 0.5f));
                CreateMovingPlatform(new Vector2(4.0f, 0.8f), 4.0f);
                CreateButton(new Vector2(6.5f, 1.8f));
                CreateBlock("Plat_Top1", new Vector2(-2.5f, 2.2f), new Vector2(2.5f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(-2.5f, 3.0f));
                CreateBlock("Plat_Top2", new Vector2(2.5f, 2.2f), new Vector2(2.5f, 0.45f), staticPlatformSprite, true);
                CreateButton(new Vector2(2.5f, 3.0f));
                CreateKey(new Vector2(-4.0f, 1.0f));
                CreateKey(new Vector2(0f, 3.2f));
                CreateKey(new Vector2(4.0f, 2.2f));
                CreateSentinel(new Vector2(-5.0f, -2.0f), 3.5f);
                CreateSentinel(new Vector2(-1.5f, -2.0f), 3.5f);
                CreateSentinel(new Vector2(2.0f, -2.0f), 3.5f);
                CreateSentinel(new Vector2(5.5f, -2.0f), 3.5f);
                break;
        }
    }

    private void SetPlayerGravity(float scale)
    {
        if (playerObject != null)
        {
            playerObject.GetComponent<PlayerController2D>()?.SetGravity(scale);
        }
    }

    private GameObject CreateBlock(string name, Vector2 pos, Vector2 size, Sprite sprite, bool isOneWayPlatform = false)
    {
        var block = new GameObject(name);
        block.transform.SetParent(currentChamberRoot.transform);
        block.transform.position = pos;
        var sr = block.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 5;
        float sx = (sprite != null && sprite.bounds.size.x > 0.001f) ? (size.x / sprite.bounds.size.x) : size.x;
        float sy = (sprite != null && sprite.bounds.size.y > 0.001f) ? (size.y / sprite.bounds.size.y) : size.y;
        block.transform.localScale = new Vector3(sx, sy, 1f);
        var col = block.AddComponent<BoxCollider2D>();
        col.size = (sprite != null) ? (Vector2)sprite.bounds.size : Vector2.one;
        if (isOneWayPlatform)
        {
            ConfigurePlatformEffector(block, col);
        }
        return block;
    }

    private void ConfigurePlatformEffector(GameObject obj, BoxCollider2D col)
    {
        col.usedByEffector = true;
        var effector = obj.AddComponent<PlatformEffector2D>();
        effector.useOneWay = true;
        effector.surfaceArc = 180f;
    }

    private void CreateMovingPlatform(Vector2 pos, float distance)
    {
        var plat = new GameObject("MovingPlatform");
        plat.transform.SetParent(currentChamberRoot.transform);
        plat.transform.position = pos;
        var sr = plat.AddComponent<SpriteRenderer>();
        sr.sprite = movingPlatformSprite;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 5;
        float sx = (movingPlatformSprite != null && movingPlatformSprite.bounds.size.x > 0.001f) ? (3.0f / movingPlatformSprite.bounds.size.x) : 3.0f;
        float sy = (movingPlatformSprite != null && movingPlatformSprite.bounds.size.y > 0.001f) ? (0.6f / movingPlatformSprite.bounds.size.y) : 0.6f;
        plat.transform.localScale = new Vector3(sx, sy, 1f);
        var col = plat.AddComponent<BoxCollider2D>();
        col.size = (movingPlatformSprite != null) ? (Vector2)movingPlatformSprite.bounds.size : Vector2.one;
        ConfigurePlatformEffector(plat, col);
        var mp = plat.AddComponent<MovingPlatform>();
        SetPrivateField(mp, "moveDistance", distance);
    }

    private void CreateSpikes(Vector2 pos, float width)
    {
        var spikes = new GameObject("Spikes");
        spikes.transform.SetParent(currentChamberRoot.transform);
        spikes.transform.position = pos;
        var sr = spikes.AddComponent<SpriteRenderer>();
        sr.sprite = spikesSprite;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 10;
        float sx = (spikesSprite != null && spikesSprite.bounds.size.x > 0.001f) ? (width / spikesSprite.bounds.size.x) : width;
        float sy = (spikesSprite != null && spikesSprite.bounds.size.y > 0.001f) ? (0.7f / spikesSprite.bounds.size.y) : 0.7f;
        spikes.transform.localScale = new Vector3(sx, sy, 1f);
        var col = spikes.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = (spikesSprite != null) ? (Vector2)spikesSprite.bounds.size : Vector2.one;
        spikes.AddComponent<HazardSpikes>();
    }

    private void CreateButton(Vector2 pos)
    {
        var btn = new GameObject("WallButton");
        btn.transform.SetParent(currentChamberRoot.transform);
        btn.transform.position = pos;
        var sr = btn.AddComponent<SpriteRenderer>();
        sr.sprite = buttonOffSprite;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 15;
        float s = (buttonOffSprite != null && buttonOffSprite.bounds.size.x > 0.001f) ? (0.8f / buttonOffSprite.bounds.size.x) : 0.8f;
        btn.transform.localScale = new Vector3(s, s, 1f);
        var wb = btn.AddComponent<WallButton>();
        SetPrivateField(wb, "offSprite", buttonOffSprite);
        SetPrivateField(wb, "onSprite", buttonOnSprite);
    }

    private void CreateKey(Vector2 pos)
    {
        var key = new GameObject("EnergyKey");
        key.transform.SetParent(currentChamberRoot.transform);
        key.transform.position = pos;
        var sr = key.AddComponent<SpriteRenderer>();
        sr.sprite = keySprite;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 15;
        float s = (keySprite != null && keySprite.bounds.size.x > 0.001f) ? (0.7f / keySprite.bounds.size.x) : 0.7f;
        key.transform.localScale = new Vector3(s, s, 1f);
        key.AddComponent<EnergyKey>();
    }

    private void CreateSentinel(Vector2 pos, float patrolDist)
    {
        var drone = new GameObject("Sentinel");
        drone.transform.SetParent(currentChamberRoot.transform);
        drone.transform.position = pos;
        var sr = drone.AddComponent<SpriteRenderer>();
        sr.sprite = sentinelPatrolSprite;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 10;
        float s = (sentinelPatrolSprite != null && sentinelPatrolSprite.bounds.size.x > 0.001f) ? (1.2f / sentinelPatrolSprite.bounds.size.x) : 0.08f;
        drone.transform.localScale = new Vector3(s, s, 1f);
        var col = drone.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = (sentinelPatrolSprite != null) ? (sentinelPatrolSprite.bounds.size.x * 0.45f) : 0.5f;
        var se = drone.AddComponent<SentinelEnemy>();
        SetPrivateField(se, "patrolDistance", patrolDist);
        SetPrivateField(se, "patrolSprite", sentinelPatrolSprite);
        SetPrivateField(se, "waitSprite", sentinelWaitSprite);
    }

    private void CreatePortal(Vector2 pos)
    {
        var portalObj = new GameObject("DescentPortal");
        portalObj.transform.SetParent(currentChamberRoot.transform);
        portalObj.transform.position = pos;

        // Perspective tilt wrapper so child sprites spin cleanly in an elliptical floor plane
        var ringTilt = new GameObject("RingTilt");
        ringTilt.transform.SetParent(portalObj.transform);
        ringTilt.transform.localPosition = Vector3.zero;
        ringTilt.transform.localScale = new Vector3(1f, 0.38f, 1f);

        var ringObj = new GameObject("Ring");
        ringObj.transform.SetParent(ringTilt.transform);
        ringObj.transform.localPosition = Vector3.zero;
        var rsr = ringObj.AddComponent<SpriteRenderer>();
        rsr.sprite = portalRingSprite;
        rsr.sortingLayerName = "Default";
        rsr.sortingOrder = 15;
        float ringScale = (portalRingSprite != null && portalRingSprite.bounds.size.x > 0.001f) ? (2.3f / portalRingSprite.bounds.size.x) : 0.12f;
        ringObj.transform.localScale = new Vector3(ringScale, ringScale, 1f);

        var vortexTilt = new GameObject("VortexTilt");
        vortexTilt.transform.SetParent(portalObj.transform);
        vortexTilt.transform.localPosition = new Vector3(0f, 0f, -0.05f);
        vortexTilt.transform.localScale = new Vector3(1f, 0.42f, 1f);

        var vortexObj = new GameObject("Vortex");
        vortexObj.transform.SetParent(vortexTilt.transform);
        vortexObj.transform.localPosition = Vector3.zero;
        var vsr = vortexObj.AddComponent<SpriteRenderer>();
        vsr.sprite = portalVortexSprite;
        vsr.sortingLayerName = "Default";
        vsr.sortingOrder = 16;
        float vortexScale = (portalVortexSprite != null && portalVortexSprite.bounds.size.x > 0.001f) ? (2.1f / portalVortexSprite.bounds.size.x) : 0.11f;
        vortexObj.transform.localScale = new Vector3(vortexScale, vortexScale, 1f);

        var dp = portalObj.AddComponent<DescentPortal>();
        dp.InitializeVisuals(ringObj, vortexObj);
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        if (target == null) return;
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null) field.SetValue(target, value);
    }
}

public class SmoothCameraFollow : MonoBehaviour
{
    private Transform target;
    public void SetTarget(Transform t) => target = t;

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 cur = transform.position;
        float targetX = Mathf.Clamp(target.position.x, -3.5f, 3.5f);
        float targetY = Mathf.Clamp(target.position.y + 0.8f, -1.0f, 3.0f);
        cur.x = Mathf.Lerp(cur.x, targetX, Time.deltaTime * 6f);
        cur.y = Mathf.Lerp(cur.y, targetY, Time.deltaTime * 6f);
        transform.position = cur;
    }
}
