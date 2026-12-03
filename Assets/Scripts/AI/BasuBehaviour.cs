using UnityEngine;

public class BasuBehaviour : FollowerBehaviour
{
    public GameObject shotPrefab;
    public float shotSpeed = 5f;
    public float chargeTime = 0.45f;
    public float shotCooldown = 1.5f;
    public float attackDistance = 3.5f;

    float charging;
    float cooldown;
    bool chargingNow;

    protected override void Awake()
    {
        life = 4;
        flies = true;
        hopSpeed = 2f;
        keepDistance = attackDistance;

        maxHealth = life;
        base.Awake();
    }

    protected override void FixedUpdate()
    {
        keepDistance = attackDistance;

        if (cooldown > 0f)
            cooldown -= Time.fixedDeltaTime;

        bool sees = SeesPlayer();
        bool inRange = sees && InAttackRange();

        if (charging > 0f)
        {
            charging -= Time.fixedDeltaTime;
            holdStill = true;
            if (charging <= 0f)
            {
                chargingNow = false;
                holdStill = false;
                if (sees)
                    Fire();
            }
        }
        else if (inRange && cooldown <= 0f)
        {
            charging = chargeTime;
            chargingNow = true;
            holdStill = true;
        }
        else
        {
            holdStill = false;
        }

        if (animator != null)
            animator.SetBool("Charging", chargingNow);

        base.FixedUpdate();
    }

    bool InAttackRange()
    {
        if (player == null)
            return false;

        float distance = Vector2.Distance(transform.position, player.transform.position);
        return Mathf.Abs(distance - keepDistance) <= 0.75f;
    }

    void Fire()
    {
        cooldown = shotCooldown;
        if (shotPrefab == null || player == null)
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
}
