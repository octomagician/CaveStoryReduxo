using UnityEngine;

public class BalrogBehaviour : Enemy
{
    protected SpriteRenderer spriteRenderer;
    protected Rigidbody2D rigidBody;
    protected Animator animator;

    public int life = 60;
    public float jumpSpeed = 3f;
    public float hopSpeed = 1f;
    public float chargeSpeed = 5f;
    public Sprite jumpSprite;
    public AudioClip jumpSound;
    public GameObject shotPrefab;
    public float shotSpeed = 5f;
    public float shotCooldown = 1.5f;

    const int chargesPerCycle = 3;
    const float recoverTime = 1;
    const float maxChargeTime = 3;
    const float shakeDuration = 0.45f;
    const int shakePixels = 2;

    Collider2D bodyCollider;
    int chargesDone;
    bool charging;
    bool stomping;
    bool started;
    float recoverTimer;
    float chargeDir = -1f;
    float chargeTime;
    float shakeTimer;
    float shotTimer;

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

        sightDistance = 15f;
    }

    protected virtual void Update()
    {
        if (player == null)
            player = Player.instance;
        if (player == null || rigidBody == null)
            return;

        TickShot();

        if (stomping)
        {
            HandleStomp();
            return;
        }

        if (recoverTimer > 0f)
        {
            recoverTimer -= Time.deltaTime;
            StopHorizontal();
            PlayWalk();
            return;
        }

        if (charging)
        {
            HandleCharge();
            return;
        }

        if (!started)
        {
            if (!SeesPlayer())
            {
                StopHorizontal();
                PlayWalk();
                return;
            }

            started = true;
        }

        if (chargesDone < chargesPerCycle)
            StartCharge();
        else
            StartStomp();
    }

    protected virtual void LateUpdate()
    {
        if (spriteRenderer != null)
        {
            if (charging)
                spriteRenderer.flipX = chargeDir > 0f;
            else
                LookAtPlayer();
        }

        ApplyShake();
    }

    void OnDisable()
    {
        shakeTimer = 0f;
        ResetCamera();
    }

    void TickShot()
    {
        if (shotPrefab == null || !started)
            return;

        if (shotTimer > 0f)
        {
            shotTimer -= Time.deltaTime;
            return;
        }

        if (!SeesPlayer())
            return;

        Fire();
    }

    void Fire()
    {
        shotTimer = shotCooldown;
        if (player == null)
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

    void LookAtPlayer()
    {
        if (player == null)
            player = Player.instance;
        if (player == null)
            return;

        spriteRenderer.flipX = player.transform.position.x > transform.position.x;
    }

    void StartCharge()
    {
        chargeDir = DirectionToPlayer();
        if (chargeDir == 0f)
            chargeDir = spriteRenderer != null && spriteRenderer.flipX ? 1f : -1f;

        charging = true;
        chargeTime = 0f;
        PlayWalk();
    }

    void HandleCharge()
    {
        PlayWalk();
        rigidBody.linearVelocity = new Vector2(chargeDir * chargeSpeed, rigidBody.linearVelocity.y);
        chargeTime += Time.deltaTime;

        bool passedPlayer = chargeDir * (transform.position.x - player.transform.position.x) > 0.25f;
        if (WallAhead(chargeDir) || passedPlayer || chargeTime >= maxChargeTime)
            EndCharge();
    }

    void EndCharge()
    {
        charging = false;
        chargesDone++;
        recoverTimer = recoverTime;
        StopHorizontal();
    }

    void StartStomp()
    {
        stomping = true;
        PlayJump();
        rigidBody.linearVelocity = new Vector2(DirectionToPlayer() * hopSpeed, jumpSpeed);
        Sound.instance.Play(jumpSound);
    }

    void HandleStomp()
    {
        bool grounded = IsGrounded();
        bool inAir = !grounded || rigidBody.linearVelocity.y > 0.1f;
        if (inAir)
        {
            PlayJump();
            return;
        }

        stomping = false;
        chargesDone = 0;
        recoverTimer = recoverTime;
        shakeTimer = shakeDuration;
        StopHorizontal();
        PlayWalk();
    }

    float DirectionToPlayer()
    {
        float delta = player.transform.position.x - transform.position.x;
        if (Mathf.Abs(delta) < 0.05f)
            return 0f;
        return Mathf.Sign(delta);
    }

    void StopHorizontal()
    {
        rigidBody.linearVelocity = new Vector2(0f, rigidBody.linearVelocity.y);
    }

    void PlayWalk()
    {
        if (animator == null)
            return;
        if (!animator.enabled)
            animator.enabled = true;
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"))
            animator.Play("Walk");
    }

    void PlayJump()
    {
        if (animator != null && animator.enabled)
            animator.enabled = false;
        if (spriteRenderer != null && jumpSprite != null)
            spriteRenderer.sprite = jumpSprite;
    }

    bool IsGrounded()
    {
        if (bodyCollider == null)
            return false;

        Bounds bounds = bodyCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + 0.02f);
        return Physics2D.Raycast(origin, Vector2.down, 0.08f, obstacleMask);
    }

    void ApplyShake()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return;

        if (shakeTimer <= 0f)
            return;

        shakeTimer -= Time.deltaTime;
        if (shakeTimer <= 0f)
        {
            ResetCamera();
            return;
        }

        float pixel = 1f / 16f;
        float x = Random.Range(-shakePixels, shakePixels + 1) * pixel;
        float y = Random.Range(-shakePixels, shakePixels + 1) * pixel;
        cam.transform.localPosition = new Vector3(x, y, cam.transform.localPosition.z);
    }

    void ResetCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return;

        cam.transform.localPosition = new Vector3(0f, 0f, cam.transform.localPosition.z);
    }

    bool WallAhead(float direction)
    {
        if (bodyCollider == null)
            return false;

        Bounds bounds = bodyCollider.bounds;
        float frontX = direction < 0f ? bounds.min.x + 0.02f : bounds.max.x - 0.02f;
        Vector2 origin = new Vector2(frontX, bounds.center.y);
        return Physics2D.Raycast(origin, Vector2.right * direction, 0.08f, obstacleMask);
    }
}
