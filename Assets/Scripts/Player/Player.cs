using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Controller2D))]
public class Player : Entity {

	[Header("Game Over")]
	public GameObject explosionPrefab;
	public AudioClip deathSound;
	public float deathDelay = 1.2f; // lo que dura la explosión antes del cuadro
	public string[] gameOverLines = { "GAME OVER" };
	public string titleScene = "Titulo";

	// Cierto desde que la vida llega a 0 hasta que carga la escena siguiente.
	public static bool IsDead { get; private set; }

	bool dead;

	public float maxJumpHeight = 3f;
	public float minJumpHeight = 1.5f;
	public float timeToJumpApex = .4f;
	public float accelerationTimeGrounded = .1f;
	public float accelerationTimeAirborneMultiplier = 2f;

	public float timeInvincible = 2.0f;

	bool invincible;
	bool forceApplied;

    float moveSpeed = 6f;
    float gravity;
    float maxJumpVelocity;
    float minJumpVelocity;
    Vector3 velocity;
    Vector2 movementInput;
    float velocityXSmoothing;

	Direction direction;
	bool facingRight;

	Animator animator;
	SpriteRenderer spriteRenderer;
    Controller2D controller;

	public static Player instance;

	//PUBLICS

	public bool IsFacingRight() {
		return facingRight;
	}

	public Direction GetDirection() {
		return direction;
	}

	public void ApplyDamage(int damage) {

		if(dead)
			return;

		if(!invincible) {
            SubtractHealth(damage);
            GunController guns = GetComponentInChildren<GunController>();
            if (guns != null)
                guns.LoseExperience(damage * 3);
			SetVelocity(Vector2.up * 8.0f);
			StartCoroutine(SetInvincible());
		}

	}

	//PRIVATES

	protected override void Awake() {
        base.Awake();
        instance = this;
        dead = false;
        IsDead = false;
        SaveSlots.Watch(this);
	}

    void OnDestroy()
    {
        // con vida 0 no se recuerda nada: el archivo guardado manda
        if (!dead)
            SaveSlots.RememberHealth(this);
    }

    // La vida llegó a 0. Quote explota, el cuadro escribe GAME OVER
    // y al cerrarlo se vuelve al título.
    protected override void Die()
    {
        if (dead)
            return;

        dead = true;
        IsDead = true;
        StopAllCoroutines(); // el parpadeo de invencible volvería a encender el sprite
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        velocity = Vector3.zero;

        // La cámara es hija del jugador y no es un Renderer: sigue viva.
        foreach (Renderer drawn in GetComponentsInChildren<Renderer>())
            drawn.enabled = false;
        foreach (Collider2D body in GetComponentsInChildren<Collider2D>())
            body.enabled = false;

        if (explosionPrefab != null)
            Destroy(Instantiate(explosionPrefab, transform.position, Quaternion.identity), 3f);

        if (Sound.instance != null)
            Sound.instance.Play(deathSound);

        yield return new WaitForSeconds(deathDelay);

        DialogueBox box = DialogueBox.FindBox();
        if (box == null || !box.Show(gameOverLines, LeaveAfterGameOver))
            LeaveAfterGameOver();
    }

    private void LeaveAfterGameOver()
    {
        SceneManager.LoadScene(titleScene);
    }

    private void Start()
    {
		animator = GetComponent<Animator>();
		spriteRenderer = GetComponent<SpriteRenderer>();
        controller = GetComponent<Controller2D>();
		//Initialize Vertical Values
		gravity = -(2 * maxJumpHeight) / Mathf.Pow(timeToJumpApex, 2);
        maxJumpVelocity = Mathf.Abs(gravity) * timeToJumpApex;
        minJumpVelocity = Mathf.Sqrt(2 * Mathf.Abs(gravity) * minJumpHeight);
    }

    private void Update()
    {
        SaveSlots.Unwatch(this);

		if (dead || DialogueBox.IsOpen)
			return;

		GetInput ();
		Animation ();
		Horizontal ();
		Vertical ();
		ApplyMovement ();

    }

    private void GetInput()
    {

        movementInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

		direction = facingRight? Direction.RIGHT : Direction.LEFT;

		//If moving horizontally
		if(movementInput.x != 0) {
			direction = movementInput.x > 0? Direction.RIGHT : Direction.LEFT;
			facingRight = movementInput.x > 0;
		}

		float verticalAimFactor = movementInput.y;
		if(controller.collisions.below) {
			verticalAimFactor = Mathf.Clamp01(verticalAimFactor);
		}

		//If looking vertically
		if(verticalAimFactor != 0) {
			direction = verticalAimFactor > 0? Direction.UP : Direction.DOWN;
		}

	}

	private void Animation() {

		spriteRenderer.flipX = facingRight;
		animator.SetFloat("VelocityX", Mathf.Abs(movementInput.x));
		animator.SetFloat("VelocityY", Mathf.Sign(velocity.y));
		animator.SetFloat("Looking", General.Direction2Vector(direction).y);
		animator.SetBool("Grounded", controller.collisions.below);
	}

    private void Vertical()
    {
		if(forceApplied) {
			forceApplied = false;
		} else if (controller.collisions.above || controller.collisions.below)
        {
            velocity.y = 0;
        }

		if(Input.GetButtonDown("Fire1") && controller.collisions.below)
        {
            velocity.y = maxJumpVelocity;
        }

        if (Input.GetButtonUp("Fire1"))
        {
            if (velocity.y > minJumpVelocity)
            {
                velocity.y = minJumpVelocity;
            }
        }

		velocity.y += gravity * Time.deltaTime;

    }

    private void Horizontal()
    {
        float targetVelocityX = movementInput.x * moveSpeed;
        velocity.x = Mathf.SmoothDamp(velocity.x, targetVelocityX, ref velocityXSmoothing,
            accelerationTimeGrounded * (controller.collisions.below? 1.0f : accelerationTimeAirborneMultiplier));
    }

    private void ApplyMovement()
    {
        controller.Move(velocity * Time.deltaTime);
    }

	private void SetVelocity(Vector2 v) {
		velocity = v;
		forceApplied = true;
	}

	private IEnumerator SetInvincible() {

		invincible = true;
		float elapsedTime = 0f;

		while(elapsedTime < timeInvincible) {

			spriteRenderer.enabled = !spriteRenderer.enabled;
			elapsedTime += .04f;
			yield return new WaitForSeconds(.04f);

		}

		spriteRenderer.enabled = true;
		invincible = false;

	}

}
