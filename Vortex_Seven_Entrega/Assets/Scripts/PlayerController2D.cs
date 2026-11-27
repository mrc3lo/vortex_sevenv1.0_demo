using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController2D : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public Vector3 respawnPoint;
    public static bool finished;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private bool grounded;
    private float groundCheckTimer;
    private AudioSource audioSource;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            finished = false;
            GameBootstrap.collectibles = 0;
            GameBootstrap.lives = 3;
            transform.position = respawnPoint;
            body.linearVelocity = Vector2.zero;
            GameBootstrap.message = "Recolecta las gemas y llega a la bandera.";
        }
        if (finished) return;

        var horizontal = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal += 1f;
            if ((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) && grounded)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
                grounded = false;
                PlayTone(620f, 0.08f);
            }
        }

        body.linearVelocity = new Vector2(horizontal * moveSpeed, body.linearVelocity.y);
        if (Mathf.Abs(horizontal) > 0.01f) spriteRenderer.flipX = horizontal < 0f;
        groundCheckTimer -= Time.deltaTime;
        if (groundCheckTimer <= 0f) grounded = IsGrounded();
    }

    private bool IsGrounded()
    {
        var hit = Physics2D.Raycast(transform.position + Vector3.down * 0.52f, Vector2.down, 0.12f);
        return hit.collider != null && !hit.collider.isTrigger;
    }

    public void Respawn()
    {
        GameBootstrap.lives--;
        transform.position = respawnPoint;
        body.linearVelocity = Vector2.zero;
        GameBootstrap.message = GameBootstrap.lives > 0 ? "¡Cuidado! Has perdido una vida." : "Sin vidas: pulsa R para reiniciar.";
        if (GameBootstrap.lives <= 0) finished = true;
        PlayTone(150f, 0.18f);
    }

    private void PlayTone(float frequency, float duration)
    {
        audioSource.clip = RuntimeAudio.MakeTone(frequency, duration);
        audioSource.Play();
    }
}
