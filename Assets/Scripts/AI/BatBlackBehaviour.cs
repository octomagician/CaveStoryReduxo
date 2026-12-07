using UnityEngine;

// Quieto en idle. Al ver al jugador pasa a fly: el vuelo del murciélago y un infinito de ancho width.
public class BatBlackBehaviour : BatBehaviour
{
    public float width = 2.5f;

    float phase;
    bool flying;
    Animator animator;

    protected override void Awake()
    {
        life = 4;
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
        animator = GetComponent<Animator>();
        Pose(0, "idle");
    }

    protected override void Movement()
    {
        if (!flying)
        {
            if (!SeesPlayer())
            {
                if (rigidBody != null)
                    rigidBody.linearVelocity = Vector2.zero;
                return;
            }

            flying = true;
            Pose(1, "fly");
        }

        base.Movement();

        float period = 4f * range / verticalSpeed;
        phase += Time.deltaTime / period * Mathf.PI;

        float horizontal = Mathf.Cos(phase) * width * (Mathf.PI / period);
        rigidBody.linearVelocity = new Vector2(horizontal, rigidBody.linearVelocity.y);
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
}
