using UnityEngine;

// Mira al jugador y lo sigue. flies decide la criatura: en el suelo brinca, en el aire vuela.
// Critter y EggCritter van con flies en falso. Beetle y Basu, en verdadero.
public class FollowerBehaviour : Enemy
{
    protected SpriteRenderer spriteRenderer;
    protected Rigidbody2D rigidBody;
    protected Animator animator;

    public int life = 2;
    public float jumpSpeed = 7f;
    public float hopSpeed = 2f;
    public Sprite jumpSprite;
    public AudioClip jumpSound;
    public bool flies;

    // Si es mayor que cero, espera ese tiempo en el suelo entre un salto y el siguiente.
    protected float hopWait;
    float hopTimer;

    // Si es mayor que cero, el vuelo no entra en ese radio. Basu lo usa para disparar.
    protected float keepDistance;

    // Basu lo enciende mientras carga el disparo, para no seguir acercándose.
    protected bool holdStill;

    Collider2D bodyCollider;

    protected override void Awake()
    {
        maxHealth = life;
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        bodyCollider = GetComponent<Collider2D>();

        if (flies)
            rigidBody.gravityScale = 0f;
    }

    protected virtual void Update()
    {
        if (!flies)
            Hop();
    }

    protected virtual void FixedUpdate()
    {
        if (flies)
            Fly();
    }

    protected virtual void LateUpdate()
    {
        LookAtPlayer();
    }

    void LookAtPlayer()
    {
        if (player == null)
            player = Player.instance;
        if (player == null || spriteRenderer == null)
            return;

        spriteRenderer.flipX = player.transform.position.x > transform.position.x;
    }

    void Hop()
    {
        bool grounded = IsGrounded();
        bool inAir = !grounded || rigidBody.linearVelocity.y > 0.1f;

        if (grounded && rigidBody.linearVelocity.y <= 0.05f && SeesPlayer())
        {
            if (hopTimer > 0f)
            {
                hopTimer -= Time.deltaTime;
                rigidBody.linearVelocity = new Vector2(0f, rigidBody.linearVelocity.y);
            }
            else
            {
                float direction = Mathf.Sign(player.transform.position.x - transform.position.x);
                if (Mathf.Abs(player.transform.position.x - transform.position.x) < 0.05f)
                    direction = 0f;

                rigidBody.linearVelocity = new Vector2(direction * hopSpeed, jumpSpeed);
                Sound.instance.Play(jumpSound);
                inAir = true;
                hopTimer = hopWait;
            }
        }
        else if (!inAir)
        {
            rigidBody.linearVelocity = new Vector2(0f, rigidBody.linearVelocity.y);
        }

        if (inAir)
        {
            animator.enabled = false;
            spriteRenderer.sprite = jumpSprite;
        }
        else if (!animator.enabled)
        {
            animator.enabled = true;
        }
    }

    void Fly()
    {
        if (player == null)
            player = Player.instance;

        if (holdStill || player == null || !SeesPlayer())
        {
            rigidBody.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toPlayer = (Vector2)player.transform.position - (Vector2)transform.position;
        float distance = toPlayer.magnitude;
        if (distance < 0.001f)
        {
            rigidBody.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = toPlayer / distance;
        if (keepDistance > 0f)
        {
            float gap = distance - keepDistance;
            if (Mathf.Abs(gap) <= 0.35f)
            {
                rigidBody.linearVelocity = Vector2.zero;
                return;
            }

            if (gap < 0f)
                direction = -direction;
        }

        rigidBody.linearVelocity = direction * hopSpeed;
    }

    bool IsGrounded()
    {
        Bounds bounds = bodyCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + 0.02f);
        return Physics2D.Raycast(origin, Vector2.down, 0.08f, obstacleMask);
    }
}
