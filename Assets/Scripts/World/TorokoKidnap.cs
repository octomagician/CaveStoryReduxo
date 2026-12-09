using UnityEngine;

// Toroko se queda quieta hasta que el jugador se acerca.
// El secuestro se reproduce una sola vez y ella no vuelve.
public class TorokoKidnap : MonoBehaviour
{
    public float triggerDistance = 5.5f;

    Animator animator;
    SpriteRenderer spriteRenderer;
    bool played;
    bool finished;

    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator != null)
        {
            animator.enabled = false;
            animator.speed = 1f;
        }
    }

    void Update()
    {
        if (finished)
            return;

        if (!played)
        {
            TryStart();
            return;
        }

        if (animator == null || !animator.enabled)
            return;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        if (state.normalizedTime < 1f || animator.IsInTransition(0))
            return;

        finished = true;
        animator.speed = 0f;
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;
    }

    void TryStart()
    {
        Player player = Player.instance;
        if (player == null || animator == null)
            return;

        Vector2 delta = player.transform.position - transform.position;
        if (delta.sqrMagnitude > triggerDistance * triggerDistance)
            return;

        played = true;
        animator.enabled = true;
        animator.speed = 1f;
        animator.Play("Toroko Secuestro", 0, 0f);
    }
}
