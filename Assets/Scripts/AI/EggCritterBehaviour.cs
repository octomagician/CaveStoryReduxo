using UnityEngine;

public class EggCritterBehaviour : FollowerBehaviour
{
    protected override void Awake()
    {
        life = 4;
        flies = false;
        sightDistance = 10f;
        jumpSpeed = 10f;
        hopWait = 1.5f;

        maxHealth = life;
        base.Awake();
    }
}
