using UnityEngine;

// Quieto en idle hasta ver al jugador. Entonces shot, y otra vez a los 4 s. Al morir se queda en dead y ya no recibe golpes.
public class MannanBehaviour : Enemy
{
    public GameObject shotPrefab;
    public float shotSpeed = 3f;
    public float shotCooldown = 4f;

    int life = 10;
    float cooldown;
    float shotTimer;
    float shotLength = 0.77f;
    bool shooting;
    bool dead;
    SpriteRenderer spriteRenderer;
    Animator animator;

    protected override void Awake()
    {
        maxHealth = life;
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        shotLength = ClipLength("Shot", shotLength);

        Rigidbody2D rigidBody = GetComponent<Rigidbody2D>();
        if (rigidBody != null)
        {
            rigidBody.bodyType = RigidbodyType2D.Kinematic;
            rigidBody.gravityScale = 0f;
            rigidBody.linearVelocity = Vector2.zero;
        }

        Pose(0, "idle");
    }

    void Update()
    {
        if (dead)
            return;

        if (player == null)
            player = Player.instance;

        if (player != null && spriteRenderer != null)
            spriteRenderer.flipX = player.transform.position.x > transform.position.x;

        if (shooting)
        {
            shotTimer -= Time.deltaTime;
            if (shotTimer <= 0f)
            {
                shooting = false;
                Pose(0, "idle");
            }
        }

        if (cooldown > 0f)
            cooldown -= Time.deltaTime;

        if (shooting || cooldown > 0f || !SeesPlayer())
            return;

        Shoot();
    }

    public override void OnHit(Vector3 position, Projectile projectile)
    {
        if (dead)
            return;

        base.OnHit(position, projectile);
    }

    protected override void FinishDeath()
    {
        dead = true;
        shooting = false;
        Pose(2, "dead");

        Collider2D[] bodies = GetComponents<Collider2D>();
        for (int i = 0; i < bodies.Length; i++)
            bodies[i].enabled = false;
    }

    void Shoot()
    {
        cooldown = shotCooldown;
        shooting = true;
        shotTimer = shotLength;
        Pose(1, "shot");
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
        {
            bullet.Launch(toPlayer.normalized, shotSpeed);
            bullet.Face(spriteRenderer != null && spriteRenderer.flipX);
        }
    }

    void Pose(int pose, string stateName)
    {
        if (animator == null)
            return;

        if (!animator.enabled)
            animator.enabled = true;

        animator.SetInteger("state", pose);
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(stateName))
            animator.Play(stateName, 0, 0f);
    }

    float ClipLength(string clipName, float fallback)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return fallback;

        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip != null && clip.name == clipName)
                return clip.length;
        }

        return fallback;
    }
}
