using UnityEngine;

// CorazonVida trae 1. Corazones trae 3. El número vive en el prefab.
// No cae: se queda donde salió, y a los 5 segundos parpadea y desaparece.
public class HeartDrop : MonoBehaviour
{
    const float BlinkAfter = 5f;
    const float BlinkFor = 1.5f;
    const float BlinkRate = 0.08f;

    [SerializeField] private int healAmount = 1;
    public AudioClip pickupSound;
    private bool collected;
    private SpriteRenderer sprite;
    private float born;
    private float blinkClock;
    private bool fading;

    void Awake()
    {
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.linearVelocity = Vector2.zero;
        body.constraints = RigidbodyConstraints2D.FreezeAll;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        sprite = GetComponent<SpriteRenderer>();

        Collider2D[] colliders = GetComponents<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            if (!colliders[i].isTrigger)
                colliders[i].enabled = false;
        }
    }

    void OnEnable()
    {
        born = Time.time;
        fading = false;
        blinkClock = 0f;
        if (sprite != null)
            sprite.enabled = true;
    }

    void Update()
    {
        if (collected)
            return;

        if (!fading)
        {
            if (Time.time < born + BlinkAfter)
                return;
            fading = true;
        }

        if (Time.time >= born + BlinkAfter + BlinkFor)
        {
            Destroy(gameObject);
            return;
        }

        blinkClock += Time.deltaTime;
        if (blinkClock < BlinkRate || sprite == null)
            return;

        blinkClock = 0f;
        sprite.enabled = !sprite.enabled;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        Player player = other.GetComponent<Player>();
        if (player == null)
            player = Player.instance;
        if (player == null || healAmount <= 0)
            return;

        collected = true;
        if (Sound.instance != null)
            Sound.instance.Play(pickupSound);
        player.AddHealth(healAmount);
        Destroy(gameObject);
    }
}
