using UnityEngine;

public class BeetleBehaviour : FollowerBehaviour
{
    protected override void Awake()
    {
        life = 3;
        flies = true;
        hopSpeed = 2.5f;
        keepDistance = 0f;

        maxHealth = life;
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();

        if (animator != null)
            animator.SetBool("Alert", SeesPlayer());
    }
}
