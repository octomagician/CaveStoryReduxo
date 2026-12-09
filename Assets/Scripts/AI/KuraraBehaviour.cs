using UnityEngine;

// Vuela hacia el jugador. Idle es el movimiento. attack es la espera, hasta verlo.
public class KuraraBehaviour : FollowerBehaviour
{
    string pose;

    protected override void Update()
    {
        base.Update();
        Show(SeesPlayer() ? "Idle" : "attack");
    }

    void Show(string stateName)
    {
        if (animator == null || pose == stateName)
            return;

        pose = stateName;
        if (!animator.enabled)
            animator.enabled = true;

        animator.Play(stateName, 0, 0f);
    }
}
