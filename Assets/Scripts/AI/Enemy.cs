using UnityEngine;

public class Enemy : Entity, IHittable
{
    private int experience = 3;
    public GameObject experienceDropPrefab;
    public GameObject smallHeartPrefab; // CorazonVida, cura 1
    public GameObject bigHeartPrefab; // Corazones, cura 3
    public GameObject missileAmmoPrefab; // BalasMisil, suma 3 al Missile Launcher
    public AudioClip deathSound;
    public AudioClip hurtSound;
    public AudioClip hurtSoundBig;
    public bool big;
    public string hitCaretTag = "particle_enemyhit";
    public float sightDistance = 5f;

    protected Player player;
    protected LayerMask obstacleMask;
    bool dead;

    protected override void Awake()
    {
        obstacleMask = LayerMask.GetMask("Obstacles");
        base.Awake();
    }

    protected virtual void Start()
    {
        player = Player.instance;
    }

    // El jugador está a la vista si entra en sightDistance y ningún muro lo tapa.
    protected bool SeesPlayer()
    {
        if (player == null)
            player = Player.instance;
        if (player == null)
            return false;

        Vector2 origin = transform.position;
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null && sprite.sprite != null)
            origin = sprite.bounds.center;

        Vector2 toPlayer = (Vector2)player.transform.position - origin;
        float distance = toPlayer.magnitude;
        if (distance > sightDistance || distance < 0.001f)
            return false;

        RaycastHit2D block = Physics2D.Raycast(origin, toPlayer.normalized, distance, obstacleMask);
        return block.collider == null;
    }

    // función para cuando una bala toca el collider
    public virtual void OnHit(Vector3 position, Projectile projectile)
    {
        if (dead)
            return;

        DamagePopup.Show(position, projectile.damage);
        ShowHitCaret();
        if (Sound.instance != null)
            Sound.instance.Play(big ? hurtSoundBig : hurtSound);
        SubtractHealth(projectile.damage); // cada proyectil tiene cierto daño
    }

    // tres círculos en el dibujo del enemigo, no en el borde donde pega la bala
    void ShowHitCaret()
    {
        if (string.IsNullOrEmpty(hitCaretTag))
            return;

        SpriteRenderer sprite = GetComponentInChildren<SpriteRenderer>();
        Vector3 origin = sprite != null ? sprite.bounds.center : transform.position;
        ObjectPoolManager.instance.SpawnFromPool(hitCaretTag, origin, Quaternion.identity);
    }

    protected override void Die()
    {
        if (dead)
            return;

        dead = true;
        Sound.instance.Play(deathSound);
        base.Die();
        DropExperience();
        DropHeart();
        DropMissileAmmo();
        FinishDeath();
    }

    // El cierre habitual apaga al enemigo. Mannan se queda en el sitio.
    protected virtual void FinishDeath()
    {
        gameObject.SetActive(false);
    }

    // 1 de cada 7 suelta CorazonVida. Si faltan más de 1 de vida, además 1 de cada 5 suelta Corazones.
    void DropHeart()
    {
        if (player == null)
            player = Player.instance;

        if (smallHeartPrefab != null && Random.Range(0, 7) == 0)
            Instantiate(smallHeartPrefab, transform.position, Quaternion.identity);

        if (bigHeartPrefab == null || player == null)
            return;

        int missing = player.maxHealth - player.Health;
        if (missing > 1 && Random.Range(0, 5) == 0)
            Instantiate(bigHeartPrefab, transform.position, Quaternion.identity);
    }

    // 1 de cada 4, y solo si ya tiene el Missile Launcher y está en 0. El nivel del arma no cambia el premio.
    void DropMissileAmmo()
    {
        if (missileAmmoPrefab == null)
            return;

        GunController guns = FindFirstObjectByType<GunController>();
        if (guns == null)
            return;

        int index = guns.IndexOf(MissileAmmoDrop.GunName);
        if (index < 0 || !guns.IsAvailable(index) || guns.GetAmmo(index) > 0)
            return;

        if (Random.Range(0, 4) != 0)
            return;

        Instantiate(missileAmmoPrefab, transform.position, Quaternion.identity);
    }

    void DropExperience()
    {
        if (experience <= 0 || experienceDropPrefab == null)
            return;

        GameObject drop = Instantiate(experienceDropPrefab, transform.position, Quaternion.identity);
        if (drop == null)
            return;

        ExperienceDrop pickup = drop.GetComponent<ExperienceDrop>();
        if (pickup != null)
            pickup.SetValue(experience);
    }
}
