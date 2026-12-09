using UnityEngine;

public class BalrogBehaviour : Enemy
{
    protected SpriteRenderer spriteRenderer;
    protected Rigidbody2D rigidBody;
    protected Animator animator;

    public int life = 30;
    public float jumpSpeed = 3f;
    public float hopSpeed = 1f;
    public float chargeSpeed = 5f;
    public Sprite jumpSprite;
    public AudioClip jumpSound;
    public GameObject shotPrefab;
    public float shotSpeed = 5f;
    public float shotCooldown = 1.5f;

    public int chargesBeforeJump = 3;
    public float recoverTime = 1f;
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
    bool waitForFight;
    bool leaving;
    bool flying;
    bool barShown;
    bool scriptedExit;
    bool finale;
    public bool hitDrops;
    string exitLine;
    string exitReply;
    Sprite defeatedFace;
    Sprite replyFace;
    AudioClip victoryMusic;
    ContactHazard hazard;

    public event System.Action Escaped;
    public event System.Action Fell;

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
        hazard = GetComponent<ContactHazard>();
    }

    // Quieto hasta BeginFight. No hace daño ni recibe golpes.
    public void WaitForFight()
    {
        waitForFight = true;
        if (hazard == null)
            hazard = GetComponent<ContactHazard>();
        if (hazard != null)
            hazard.enabled = false;
    }

    public void FaceTowards(Vector3 world)
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            return;

        spriteRenderer.flipX = world.x > transform.position.x;
    }

    // Al morir no se apaga: dice su frase y sale por el techo. Quote habla después.
    public void ArmExit(string line, Sprite face, string reply, Sprite replyFace, AudioClip victory)
    {
        scriptedExit = true;
        exitLine = line;
        defeatedFace = face;
        exitReply = reply;
        this.replyFace = replyFace;
        victoryMusic = victory;
    }

    // En Octava, al quedarse sin vida no se apaga: avisa y el final sigue fuera.
    public void ArmFinale()
    {
        finale = true;
    }

    public void BeginFight(AudioClip music)
    {
        waitForFight = false;
        started = true;
        if (hazard == null)
            hazard = GetComponent<ContactHazard>();
        if (hazard != null)
            hazard.enabled = true;
        ShowBar();
        if (music != null && Sound.instance != null)
            Sound.instance.PlayBoss(music);
    }

    protected virtual void Update()
    {
        if (player == null)
            player = Player.instance;

        if (flying)
        {
            Rise();
            return;
        }

        if (waitForFight || leaving)
        {
            if (rigidBody != null)
                StopHorizontal();
            return;
        }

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
            ShowBar();
        }

        if (chargesDone < chargesBeforeJump)
            StartCharge();
        else
            StartStomp();
    }

    protected virtual void LateUpdate()
    {
        if (spriteRenderer != null && !waitForFight && !leaving)
        {
            if (charging)
                spriteRenderer.flipX = chargeDir > 0f;
            else
                LookAtPlayer();
        }

        ApplyShake();
    }

    public override void OnHit(Vector3 position, Projectile projectile)
    {
        if (waitForFight || leaving)
            return;

        if (hitDrops)
            RollDrop();

        base.OnHit(position, projectile);
    }

    protected override void Die()
    {
        if (leaving)
            return;

        if (finale)
        {
            leaving = true;
            charging = false;
            stomping = false;
            HideBar();
            if (bodyCollider != null)
                bodyCollider.enabled = false;
            if (hazard != null)
                hazard.enabled = false;
            if (rigidBody != null)
            {
                rigidBody.linearVelocity = Vector2.zero;
                rigidBody.simulated = false;
            }
            if (animator != null)
                animator.enabled = false;
            Fell?.Invoke();
            return;
        }

        if (!scriptedExit)
        {
            HideBar();
            base.Die();
            return;
        }

        leaving = true;
        charging = false;
        stomping = false;
        HideBar();
        if (bodyCollider != null)
            bodyCollider.enabled = false;
        if (hazard != null)
            hazard.enabled = false;
        if (rigidBody != null)
        {
            rigidBody.linearVelocity = Vector2.zero;
            rigidBody.simulated = false;
        }
        PlayJump();

        DialogueBox box = DialogueBox.FindBox();
        if (box == null || string.IsNullOrEmpty(exitLine) || !box.Show(new[] { exitLine }, FlyAway, null, defeatedFace))
            FlyAway();
    }

    void FlyAway()
    {
        flying = true;
    }

    void Rise()
    {
        transform.position += Vector3.up * 7f * Time.deltaTime;
        Camera view = Camera.main;
        if (view != null && transform.position.y < view.transform.position.y + view.orthographicSize + 1.5f)
            return;

        if (Sound.instance != null)
        {
            Sound.instance.EndBoss();
            Sound.instance.PlayJingle(victoryMusic);
        }
        Escaped?.Invoke();

        DialogueBox box = DialogueBox.FindBox();
        if (box != null && !string.IsNullOrEmpty(exitReply))
            box.Show(new[] { exitReply }, null, null, replyFace);

        gameObject.SetActive(false);
    }

    void ShowBar()
    {
        if (barShown || BossHealthBar.Current == null)
            return;

        barShown = true;
        BossHealthBar.Current.Show(this);
    }

    void HideBar()
    {
        barShown = false;
        if (BossHealthBar.Current != null)
            BossHealthBar.Current.Hide();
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

    // Un golpe suelta una sola cosa: vida, misiles o experiencia.
    void RollDrop()
    {
        if (Random.Range(0, 3) != 0)
            return;

        int kind = Random.Range(0, 3);
        for (int n = 0; n < 3; n++)
        {
            if (TryDrop((kind + n) % 3))
                return;
        }
    }

    bool TryDrop(int kind)
    {
        if (kind == 0)
            return Spawn(smallHeartPrefab) != null;

        if (kind == 1)
            return SpawnMissile();

        GameObject drop = Spawn(experienceDropPrefab);
        if (drop == null)
            return false;

        ExperienceDrop pickup = drop.GetComponent<ExperienceDrop>();
        if (pickup != null)
            pickup.SetValue(3);
        return true;
    }

    bool SpawnMissile()
    {
        if (missileAmmoPrefab == null)
            return false;

        GunController guns = FindFirstObjectByType<GunController>();
        if (guns == null)
            return false;

        int index = guns.IndexOf(MissileAmmoDrop.GunName);
        if (index < 0 || !guns.IsAvailable(index) || guns.GetAmmo(index) > 0)
            return false;

        return Spawn(missileAmmoPrefab) != null;
    }

    GameObject Spawn(GameObject prefab)
    {
        if (prefab == null)
            return null;

        return Instantiate(prefab, transform.position, Quaternion.identity);
    }

    public void SpillExperience(int count, int value)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject drop = Spawn(experienceDropPrefab);
            if (drop == null)
                continue;

            ExperienceDrop pickup = drop.GetComponent<ExperienceDrop>();
            if (pickup != null)
                pickup.SetValue(value);
        }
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
