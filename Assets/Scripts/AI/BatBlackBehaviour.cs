using UnityEngine;

// El mismo vuelo del murciélago, y además de lado a lado.
// Dos subidas y bajadas por cada ida y vuelta: el camino es un infinito.
public class BatBlackBehaviour : BatBehaviour
{
    public float width = 2.5f;

    float phase;

    protected override void Movement()
    {
        base.Movement();

        float period = 4f * range / verticalSpeed;
        phase += Time.deltaTime / period * Mathf.PI;

        float horizontal = Mathf.Cos(phase) * width * (Mathf.PI / period);
        rigidBody.linearVelocity = new Vector2(horizontal, rigidBody.linearVelocity.y);
    }
}
