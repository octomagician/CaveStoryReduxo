using UnityEngine;

// Quieto en idle. Al ver al jugador pasa a jump y luego a fly: se acerca 3 s, cae, espera 3 s y lo sigue otra vez.
public class PowerCritterBehaviour : FollowerBehaviour
{
    public float flyTime = 3f;
    public float waitTime = 3f;

    enum Phase
    {
        Idle,
        Jump,
        Fly,
        Fall,
        Wait
    }

    Phase phase;
    float timer;
    float jumpLength = 0.72f;
    float groundGravity = 0.5f;
    Collider2D bodyCollider;

    protected virtual void ApplyStats()
    {
        life = 16;
        flies = false;
        sightDistance = 8f;
        hopSpeed = 2.5f;
        jumpSpeed = 7f;
    }

    protected override void Awake()
    {
        ApplyStats();
        maxHealth = life;
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
        bodyCollider = GetComponent<Collider2D>();
        if (rigidBody != null)
        {
            groundGravity = rigidBody.gravityScale;
            if (groundGravity <= 0f)
                groundGravity = 0.5f;
        }

        jumpLength = ClipLength("jump", jumpLength);
        phase = Phase.Idle;
        Pose(0, "idle");
    }

    protected override void Update()
    {
        switch (phase)
        {
            case Phase.Idle:
                Stay();
                if (SeesPlayer())
                    BeginJump();
                break;

            case Phase.Jump:
                timer -= Time.deltaTime;
                if (timer <= 0f)
                    BeginFly();
                break;

            case Phase.Fly:
                timer -= Time.deltaTime;
                if (timer <= 0f)
                    BeginFall();
                break;

            case Phase.Fall:
                if (Landed())
                    BeginWait();
                break;

            case Phase.Wait:
                Stay();
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    if (SeesPlayer())
                        BeginJump();
                    else
                        phase = Phase.Idle;
                }
                break;
        }
    }

    protected override void FixedUpdate()
    {
        if (phase == Phase.Fly)
            Chase();
    }

    void BeginJump()
    {
        phase = Phase.Jump;
        timer = jumpLength;
        Pose(1, "jump");

        if (rigidBody != null)
        {
            rigidBody.gravityScale = groundGravity;
            rigidBody.linearVelocity = new Vector2(DirectionToPlayer() * hopSpeed, jumpSpeed);
        }

        Sound.instance.Play(jumpSound);
    }

    void BeginFly()
    {
        phase = Phase.Fly;
        timer = flyTime;
        Pose(2, "fly");

        if (rigidBody != null)
            rigidBody.gravityScale = 0f;

        Chase();
    }

    void BeginFall()
    {
        phase = Phase.Fall;
        if (rigidBody == null)
            return;

        rigidBody.gravityScale = groundGravity;
        float drop = rigidBody.linearVelocity.y;
        if (drop > -0.5f)
            drop = -0.5f;
        rigidBody.linearVelocity = new Vector2(0f, drop);
    }

    void BeginWait()
    {
        phase = Phase.Wait;
        timer = waitTime;
        Pose(0, "idle");
        Stay();
    }

    void Stay()
    {
        if (rigidBody == null)
            return;

        rigidBody.gravityScale = groundGravity;
        rigidBody.linearVelocity = Vector2.zero;
    }

    void Chase()
    {
        if (rigidBody == null)
            return;

        if (player == null)
            player = Player.instance;
        if (player == null)
        {
            rigidBody.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toPlayer = (Vector2)player.transform.position - (Vector2)transform.position;
        float distance = toPlayer.magnitude;
        if (distance < 0.05f)
        {
            rigidBody.linearVelocity = Vector2.zero;
            return;
        }

        rigidBody.linearVelocity = toPlayer / distance * hopSpeed;
    }

    float DirectionToPlayer()
    {
        if (player == null)
            player = Player.instance;
        if (player == null)
            return 0f;

        float delta = player.transform.position.x - transform.position.x;
        if (Mathf.Abs(delta) < 0.05f)
            return 0f;
        return Mathf.Sign(delta);
    }

    bool Landed()
    {
        if (rigidBody != null && rigidBody.linearVelocity.y > 0.1f)
            return false;
        return Grounded();
    }

    bool Grounded()
    {
        if (bodyCollider == null)
            return false;

        Bounds bounds = bodyCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + 0.02f);
        return Physics2D.Raycast(origin, Vector2.down, 0.08f, obstacleMask);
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
