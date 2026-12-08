using UnityEngine;

public class BatBehaviour : Enemy {

    SpriteRenderer spriteRenderer;
    protected Rigidbody2D rigidBody;

    float topY;
    float bottomY;
    protected float verticalSpeed;
    bool goingUp;

    protected int life = 2;
    protected float range = 1.5f;
    private float minSpeed = 1f;
    private float maxSpeed = 2.5f;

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

        topY = transform.position.y + range;
        bottomY = transform.position.y - range;

        verticalSpeed = Random.Range(minSpeed, maxSpeed);
        goingUp = Random.value < 0.5f;
    }

    private void Update()
    {
        Movement();
        LookAtPlayer();
    }

    protected virtual void Movement()
    {
        if (goingUp && transform.position.y >= topY)
            goingUp = false;
        else if (!goingUp && transform.position.y <= bottomY)
            goingUp = true;

        float vertical = goingUp ? verticalSpeed : -verticalSpeed;
        rigidBody.linearVelocity = new Vector2(0f, vertical);
    }

    void LookAtPlayer()
    {
        spriteRenderer.flipX = player.transform.position.x > transform.position.x;
    }
}
