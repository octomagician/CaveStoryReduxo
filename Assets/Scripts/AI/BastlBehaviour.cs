using UnityEngine;

public class BastlBehaviour : WalkGazeBehaviour
{
    int life = 2;

    protected override void Awake()
    {
        maxHealth = life;
        base.Awake();
    }
}
