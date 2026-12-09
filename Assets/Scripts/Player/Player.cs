using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Controller2D))]
public class Player : Entity {

	[Header("Game Over")]
	public GameObject explosionPrefab;
	public AudioClip deathSound;
	public AudioClip gameOverMusic;
	public AudioClip hurtSound;
	public AudioClip jumpSound;
	public AudioClip walkSound;
	public AudioClip bonkSound;
	public float deathDelay = 1.2f; // lo que dura la explosión antes del cuadro
	public string[] gameOverLines = { "you died" };
	public string titleScene = "Titulo";
	public string startScene = "PrimeraCueva";

	// Cierto desde que la vida llega a 0 hasta que carga la escena siguiente.
	public static bool IsDead { get; private set; }

	// La escena lo deja quieto (la entrada de Balrog) aunque el cuadro esté cerrado.
	public static bool Held { get; private set; }

	public static void Hold() { Held = true; }
	public static void Release() { Held = false; }

	bool dead;

	public float maxJumpHeight = 3f;
	public float minJumpHeight = 1.5f;
	public float timeToJumpApex = .4f;
	public float accelerationTimeGrounded = .1f;
	public float accelerationTimeAirborneMultiplier = 2f;

	public float timeInvincible = 2.0f;

	bool invincible;
	bool forceApplied;
	float walkTimer;

	const float WalkStep = 0.24f; // quote_walk dura 0.05 s; cada paso lo separa de este tiempo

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
            if (dead)
                return;

            if (Sound.instance != null)
                Sound.instance.Play(hurtSound);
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
        Held = false;
        GunController.AttachTo(transform);
        SaveSlots.Watch(this);
	}

    void OnDestroy()
    {
        // con vida 0 no se recuerda nada: el archivo guardado manda
        if (!dead)
            SaveSlots.RememberHealth(this);
    }

    // La vida llegó a 0. El sprite se apaga, Quote explota,
    // el cuadro escribe «you died» y luego pregunta «try again?».
    protected override void Die()
    {
        if (dead)
            return;

        dead = true;
        IsDead = true;
        StopAllCoroutines(); // el parpadeo de invencible volvería a encender el sprite
        HideSprite();
        StartCoroutine(DeathSequence());
    }

    // El dibujo de Quote se apaga en el acto. El arma la esconde la explosión, más abajo.
    void HideSprite()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null)
            animator = GetComponent<Animator>();
        if (animator != null)
            animator.enabled = false;
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;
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
        {
            Sound.instance.Play(deathSound);
            Sound.instance.PlayMusic(gameOverMusic);
        }

        yield return new WaitForSeconds(deathDelay);

        DialogueBox box = DialogueBox.FindBox();
        if (box == null || !box.Show(gameOverLines, AskTryAgain))
            LeaveAfterGameOver();
    }

    // «you died» ya se cerró. Yes y No se eligen con Y y N.
    void AskTryAgain()
    {
        DialogueBox box = DialogueBox.FindBox();
        if (box == null || !box.ShowChoice("try again?", Retry, LeaveAfterGameOver, true))
            LeaveAfterGameOver();
    }

    void Retry()
    {
        Time.timeScale = 1f;
        if (!SaveSlots.ContinueActive(startScene))
            LeaveAfterGameOver();
    }

    private void LeaveAfterGameOver()
    {
        Time.timeScale = 1f;
        GunController.Release();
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

    void LateUpdate()
    {
        if (!dead)
            return;

        // El parpadeo de un golpe puede volver a encender el dibujo en el mismo frame.
        foreach (Renderer drawn in GetComponentsInChildren<Renderer>())
            drawn.enabled = false;
    }

    private void Update()
    {
        SaveSlots.Unwatch(this);

		if (dead || DialogueBox.IsOpen || Held)
			return;

		GetInput ();
		Animation ();
		Horizontal ();
		Vertical ();
		ApplyMovement ();
		Footsteps ();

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
            if (Sound.instance != null)
                Sound.instance.Play(jumpSound);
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
        bool rising = velocity.y > 0f;
        controller.Move(velocity * Time.deltaTime);
        if (rising && controller.collisions.above && Sound.instance != null)
            Sound.instance.Play(bonkSound);
    }

    // En el suelo y con la flecha de lado. Al parar, el siguiente paso suena al instante.
    private void Footsteps()
    {
        bool walking = controller.collisions.below && movementInput.x != 0f;
        if (!walking)
        {
            walkTimer = 0f;
            return;
        }

        if (walkTimer > 0f)
        {
            walkTimer -= Time.deltaTime;
            return;
        }

        if (Sound.instance != null)
            Sound.instance.Play(walkSound);
        walkTimer = WalkStep;
    }

	private void SetVelocity(Vector2 v) {
		velocity = v;
		forceApplied = true;
	}

	private IEnumerator SetInvincible() {

		if (dead)
			yield break;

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
