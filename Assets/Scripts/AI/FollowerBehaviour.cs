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
        // Al despegar el rayo sigue tocando el suelo y la velocidad es la del salto.
        // La junta de un tile empuja mucho menos: eso ya es haber aterrizado.
        bool launching = grounded && rigidBody.linearVelocity.y > jumpSpeed * 0.5f;
        bool inAir = !grounded || launching;

        if (grounded && !launching && SeesPlayer())
        {
            if (hopTimer > 0f)
            {
                hopTimer -= Time.deltaTime;
                Settle();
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
            Settle();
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

    // Quita el avance y la subida que deja una junta. La caída sigue, para apoyar los pies.
    void Settle()
    {
        rigidBody.linearVelocity = new Vector2(0f, Mathf.Min(0f, rigidBody.linearVelocity.y));
    }

    bool IsGrounded()
    {
        Bounds bounds = bodyCollider.bounds;
        float y = bounds.min.y + 0.12f;
        float distance = 0.2f;
        float inset = 0.05f;

        if (Physics2D.Raycast(new Vector2(bounds.center.x, y), Vector2.down, distance, obstacleMask))
            return true;
        if (Physics2D.Raycast(new Vector2(bounds.min.x + inset, y), Vector2.down, distance, obstacleMask))
            return true;
        return Physics2D.Raycast(new Vector2(bounds.max.x - inset, y), Vector2.down, distance, obstacleMask);
    }
}
