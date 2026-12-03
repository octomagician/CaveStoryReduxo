using UnityEngine;

// Bastl y Behemoth. La animación mira a un solo lado. flipX sigue el paso y se aplica después del Animator.
public class WalkGazeBehaviour : WalkerBehaviour
{
    void LateUpdate()
    {
        if (spriteRenderer != null)
            spriteRenderer.flipX = direction > 0;
    }
}
