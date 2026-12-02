using UnityEngine;

// CorazonVida trae 1. Corazones trae 3. El número vive en el prefab.
public class HeartDrop : MonoBehaviour
{
    const float Lifetime = 30f; // a los 30 segundos se borra
    const float GravityScale = 1.5f;
    const float LinearDamping = 0.1f;
    const float Bounciness = 0.7f;
    const float Friction = 0.3f;
    const float MinPushX = 1.5f;
    const float MaxPushX = 3.5f;
    const float MinPushY = 5f;
    const float MaxPushY = 8f;

    [SerializeField] private int healAmount = 1;
    private bool collected;
    private Rigidbody2D body;
    private static PhysicsMaterial2D bounceMaterial;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = GravityScale;
        body.linearDamping = LinearDamping;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        ApplyBounce();
    }

    void OnEnable()
    {
        CancelInvoke(nameof(Expire));
        Invoke(nameof(Expire), Lifetime);
        Launch();
    }

    void OnDisable()
    {
        CancelInvoke(nameof(Expire));
    }

    void Launch()
    {
        float direction = Random.value < 0.5f ? -1f : 1f;
        body.linearVelocity = new Vector2(
            direction * Random.Range(MinPushX, MaxPushX),
            Random.Range(MinPushY, MaxPushY));
    }

    void ApplyBounce()
    {
        if (bounceMaterial == null)
        {
            bounceMaterial = new PhysicsMaterial2D("HeartBounce");
            bounceMaterial.bounciness = Bounciness;
            bounceMaterial.friction = Friction;
            bounceMaterial.bounceCombine = PhysicsMaterialCombine2D.Maximum;
            bounceMaterial.frictionCombine = PhysicsMaterialCombine2D.Average;
        }

        LayerMask ignore = LayerMask.GetMask("Player", "Enemies");
        Collider2D[] colliders = GetComponents<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].isTrigger)
                continue;

            colliders[i].sharedMaterial = bounceMaterial;
            colliders[i].excludeLayers = ignore;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        Player player = other.GetComponent<Player>();
        if (player == null)
            player = Player.instance;
        if (player == null || healAmount <= 0)
            return;

        collected = true;
        player.AddHealth(healAmount);
        Destroy(gameObject);
    }

    void Expire()
    {
        Destroy(gameObject);
    }
}
