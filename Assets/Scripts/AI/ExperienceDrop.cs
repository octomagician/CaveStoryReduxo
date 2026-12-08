using UnityEngine;

public class ExperienceDrop : MonoBehaviour {

    const float GravityScale = 1.5f; // qué tan rápido cae
    const float LinearDamping = 0.1f; // frena un poco el vuelo
    const float Bounciness = 0.7f; // cuánto rebota en el suelo
    const float Friction = 0.3f; // para que no se quede patinando
    const float MinPushX = 1.5f; // empujón de lado, mínimo y máximo
    const float MaxPushX = 3.5f;
    const float MinPushY = 5f; // empujón hacia arriba
    const float MaxPushY = 8f;
    const float Hop = 2.2f; // el rebote chico que no se apaga
    const float HopGap = 0.28f; // un salto, no varios en el mismo contacto
    const float BlinkAfter = 5f;
    const float BlinkFor = 1.5f;
    const float BlinkRate = 0.08f;

    [SerializeField] private int value = 1; // cuánta experiencia trae (el enemigo lo cambia con SetValue)
    public AudioClip pickupSound;
    public AudioClip bounceSound;
    [SerializeField] private bool neverExpires; // para los de prueba puestos en la escena
    private bool collected;
    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private static PhysicsMaterial2D bounceMaterial; // uno solo, lo comparten todos
    private float born;
    private float nextHop;
    private float blinkClock;
    private bool fading;

    public void SetValue(int amount)
    {
        value = amount; // lo pone el enemigo al soltarlo
    }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = GravityScale;
        body.linearDamping = LinearDamping;
        body.constraints = RigidbodyConstraints2D.FreezeRotation; // el rebote no lo gira, eso va en la animación
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // si va rápido no atraviesa el piso
        body.interpolation = RigidbodyInterpolation2D.Interpolate; // para que el vuelo no se vea a tirones
        sprite = GetComponentInChildren<SpriteRenderer>();
        ApplyBounce();
    }

    void OnEnable()
    {
        born = Time.time;
        fading = false;
        blinkClock = 0f;
        nextHop = 0f;
        if (sprite != null)
            sprite.enabled = true;
        Launch(); // apenas aparece, sale empujado
    }

    void Update()
    {
        if (neverExpires || collected)
            return;

        if (!fading)
        {
            if (Time.time < born + BlinkAfter)
                return;
            fading = true;
        }

        if (Time.time >= born + BlinkAfter + BlinkFor)
        {
            Destroy(gameObject);
            return;
        }

        blinkClock += Time.deltaTime;
        if (blinkClock < BlinkRate || sprite == null)
            return;

        blinkClock = 0f;
        sprite.enabled = !sprite.enabled;
    }

    // lo empuja para un lado al aparecer
    void Launch()
    {
        float direction = Random.value < 0.5f ? -1f : 1f; // izquierda o derecha
        body.linearVelocity = new Vector2(
            direction * Random.Range(MinPushX, MaxPushX),
            Random.Range(MinPushY, MaxPushY));
    }

    // arma el rebote y se lo pone al collider que sí choca
    void ApplyBounce()
    {
        if (bounceMaterial == null)
        {
            bounceMaterial = new PhysicsMaterial2D("ExperienceBounce");
            bounceMaterial.bounciness = Bounciness;
            bounceMaterial.friction = Friction;
            bounceMaterial.bounceCombine = PhysicsMaterialCombine2D.Maximum; // rebota igual aunque el suelo no rebote
            bounceMaterial.frictionCombine = PhysicsMaterialCombine2D.Average; // mezcla el roce con el del suelo
        }

        LayerMask ignore = LayerMask.GetMask("Player", "Enemies");
        Collider2D[] colliders = GetComponents<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].isTrigger)
                continue; // ese es para recogerlo, no para el rebote

            colliders[i].sharedMaterial = bounceMaterial;
            colliders[i].excludeLayers = ignore; // no empuja al jugador ni a los enemigos
        }
    }

    void OnCollisionEnter2D(Collision2D hit)
    {
        if (Ground(hit))
            HopOff();
    }

    void OnCollisionStay2D(Collision2D hit)
    {
        if (!Ground(hit) || body.linearVelocity.y > 0.3f)
            return;
        HopOff();
    }

    bool Ground(Collision2D hit)
    {
        for (int i = 0; i < hit.contactCount; i++)
        {
            if (hit.GetContact(i).normal.y > 0.5f)
                return true;
        }
        return false;
    }

    // Cada vez que toca el suelo vuelve a subir un poco y suena.
    void HopOff()
    {
        if (Time.time < nextHop)
            return;

        nextHop = Time.time + HopGap;
        Vector2 velocity = body.linearVelocity;
        velocity.y = Hop;
        body.linearVelocity = velocity;
        if (Sound.instance != null)
            Sound.instance.Play(bounceSound);
    }

    // el jugador lo toca: la xp va al arma equipada
    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        GunController guns = FindFirstObjectByType<GunController>(); // no depende de dónde esté en la jerarquía
        if (guns == null)
            return;

        collected = true; // evita que cuente dos veces
        if (Sound.instance != null)
            Sound.instance.Play(pickupSound);
        guns.AddExperience(value);
        Destroy(gameObject);
    }
}
