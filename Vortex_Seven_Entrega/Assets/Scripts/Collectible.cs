using UnityEngine;

public class Collectible : MonoBehaviour
{
    private float baseY;
    private AudioSource audioSource;

    private void Start()
    {
        baseY = transform.position.y;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, 100f * Time.deltaTime);
        var p = transform.position;
        p.y = baseY + Mathf.Sin(Time.time * 3f + transform.position.x) * 0.08f;
        transform.position = p;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController2D>() == null) return;
        GameBootstrap.collectibles++;
        GameBootstrap.message = "Gema recogida. ¡Sigue avanzando!";
        audioSource.clip = RuntimeAudio.MakeTone(880f, 0.14f);
        audioSource.Play();
        Destroy(gameObject);
    }
}
