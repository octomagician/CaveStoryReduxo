using UnityEngine;

// Quieto. Si ve al jugador, escupe el disparo rojo.
public class MannanBehaviour : Enemy
{
    public GameObject shotPrefab;
    public float shotSpeed = 3f;
    public float shotCooldown = 1.4f;

    int life = 10;
    float cooldown;
    SpriteRenderer spriteRenderer;

    protected override void Awake()
    {
        maxHealth = life;
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
        spriteRenderer = GetComponent<SpriteRenderer>();

        Rigidbody2D rigidBody = GetComponent<Rigidbody2D>();
        if (rigidBody != null)
        {
            rigidBody.bodyType = RigidbodyType2D.Kinematic;
            rigidBody.gravityScale = 0f;
            rigidBody.linearVelocity = Vector2.zero;
        }
    }

    void Update()
    {
        if (player == null)
            player = Player.instance;

        if (player != null && spriteRenderer != null)
            spriteRenderer.flipX = player.transform.position.x > transform.position.x;

        if (cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
            return;
        }

        if (!SeesPlayer())
            return;

        cooldown = shotCooldown;
        Fire();
    }

    void Fire()
    {
        if (shotPrefab == null || player == null)
            return;

        Vector2 origin = spriteRenderer != null ? (Vector2)spriteRenderer.bounds.center : transform.position;
        Vector2 toPlayer = (Vector2)player.transform.position - origin;
        if (toPlayer.sqrMagnitude < 0.001f)
            return;

        GameObject shot = Instantiate(shotPrefab, origin, Quaternion.identity);
        BasuShot bullet = shot.GetComponent<BasuShot>();
        if (bullet != null)
            bullet.Launch(toPlayer.normalized, shotSpeed);
    }
}
