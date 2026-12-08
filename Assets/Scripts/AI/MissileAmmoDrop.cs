using UnityEngine;

// BalasMisil. Suma 3 disparos al Missile Launcher, sea cual sea su nivel.
// No cae: se queda donde salió, y a los 5 segundos parpadea y desaparece.
public class MissileAmmoDrop : MonoBehaviour
{
    public const string GunName = "Missile Launcher";

    const float BlinkAfter = 5f;
    const float BlinkFor = 1.5f;
    const float BlinkRate = 0.08f;

    [SerializeField] private int amount = 3;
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

        GunController guns = FindFirstObjectByType<GunController>();
        if (guns == null || amount <= 0)
            return;

        int index = guns.IndexOf(GunName);
        if (index < 0)
            return;

        collected = true;
        if (Sound.instance != null)
            Sound.instance.Play(pickupSound);
        guns.AddAmmo(index, amount);
        Destroy(gameObject);
    }
}
