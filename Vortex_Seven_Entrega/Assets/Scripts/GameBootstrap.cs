using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Builds the playable prototype at runtime so the project stays portable and
/// does not depend on external art or audio files.
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    private static bool created;
    public static int collectibles;
    public static int lives = 3;
    public static string message = "Recolecta las gemas y llega a la bandera.";

    private static readonly Color Sky = new Color(0.08f, 0.12f, 0.22f);
    private static readonly Color GroundColor = new Color(0.16f, 0.43f, 0.38f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreatePrototype()
    {
        if (created) return;
        created = true;
        var root = new GameObject("VortexSeven_RuntimePrototype");
        root.AddComponent<GameBootstrap>();
    }

    private void Start()
    {
        SetupCamera();
        CreateLevel();
        CreatePlayer();
        CreateHud();
    }

    private void SetupCamera()
    {
        var camera = Camera.main;
        if (camera == null)
        {
            var cameraObject = new GameObject("Main Camera");
            camera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
        }
        camera.orthographic = true;
        camera.orthographicSize = 5.8f;
        camera.transform.position = new Vector3(0f, 1.4f, -10f);
        camera.backgroundColor = Sky;
        camera.clearFlags = CameraClearFlags.SolidColor;
    }

    private void CreateLevel()
    {
        CreateBlock("Suelo", new Vector2(0f, -3.2f), new Vector2(18f, 1f), GroundColor);
        CreateBlock("Plataforma_A", new Vector2(-4.5f, -1.1f), new Vector2(3.2f, 0.45f), new Color(0.25f, 0.62f, 0.52f));
        CreateBlock("Plataforma_B", new Vector2(0.4f, 0.2f), new Vector2(3.4f, 0.45f), new Color(0.25f, 0.62f, 0.52f));
        CreateBlock("Plataforma_C", new Vector2(4.5f, 1.4f), new Vector2(2.5f, 0.45f), new Color(0.25f, 0.62f, 0.52f));

        CreateHazard(new Vector2(-1.7f, -2.65f), new Vector2(1.5f, 0.25f));
        CreateHazard(new Vector2(2.6f, -2.65f), new Vector2(1.3f, 0.25f));

        CreateCollectible(new Vector2(-4.5f, -0.35f));
        CreateCollectible(new Vector2(0.4f, 0.95f));
        CreateCollectible(new Vector2(4.5f, 2.15f));

        var goal = CreateBlock("Meta", new Vector2(7.4f, -1.9f), new Vector2(0.35f, 2.1f), new Color(0.98f, 0.78f, 0.2f));
        goal.GetComponent<BoxCollider2D>().isTrigger = true;
        goal.AddComponent<GoalMarker>();
    }

    private void CreatePlayer()
    {
        var player = new GameObject("Player");
        player.transform.position = new Vector3(-7f, -2.1f, 0f);
        var renderer = player.AddComponent<SpriteRenderer>();
        renderer.sprite = MakeSprite(new Color(0.96f, 0.34f, 0.35f));
        renderer.sortingOrder = 5;
        var body = player.AddComponent<Rigidbody2D>();
        body.freezeRotation = true;
        body.gravityScale = 3f;
        var collider = player.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(0.7f, 0.95f);
        var controller = player.AddComponent<PlayerController2D>();
        controller.moveSpeed = 5.2f;
        controller.jumpForce = 10f;
        controller.respawnPoint = player.transform.position;

        var camera = Camera.main;
        var follow = camera.gameObject.AddComponent<CameraFollow2D>();
        follow.target = player.transform;
    }

    private void CreateHud()
    {
        var hud = new GameObject("HUD");
        hud.AddComponent<PrototypeHUD>();
    }

    private static GameObject CreateBlock(string name, Vector2 position, Vector2 size, Color color)
    {
        var block = new GameObject(name);
        block.transform.position = position;
        block.transform.localScale = new Vector3(size.x, size.y, 1f);
        var renderer = block.AddComponent<SpriteRenderer>();
        renderer.sprite = MakeSprite(color);
        renderer.sortingOrder = 1;
        var collider = block.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
        return block;
    }

    private static void CreateHazard(Vector2 position, Vector2 size)
    {
        var hazard = CreateBlock("DangerZone", position, size, new Color(0.9f, 0.15f, 0.18f));
        var collider = hazard.GetComponent<BoxCollider2D>();
        collider.isTrigger = true;
        hazard.AddComponent<Hazard>();
    }

    private static void CreateCollectible(Vector2 position)
    {
        var item = new GameObject("Collectible");
        item.transform.position = position;
        item.transform.localScale = new Vector3(0.45f, 0.45f, 1f);
        var renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = MakeSprite(new Color(1f, 0.78f, 0.15f));
        renderer.sortingOrder = 3;
        var collider = item.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        item.AddComponent<Collectible>();
    }

    public static Sprite MakeSprite(Color color)
    {
        var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        var pixels = new Color[32 * 32];
        for (var i = 0; i < pixels.Length; i++) pixels[i] = color;
        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
    }
}

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    private void LateUpdate()
    {
        if (target == null) return;
        var position = transform.position;
        position.x = Mathf.Lerp(position.x, target.position.x, Time.deltaTime * 5f);
        transform.position = position;
    }
}

public class GoalMarker : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController2D>() == null) return;
        GameBootstrap.message = "¡Meta alcanzada! Pulsa R para reiniciar.";
        PlayerController2D.finished = true;
    }
}
