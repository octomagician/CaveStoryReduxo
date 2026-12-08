using UnityEngine;

// El mismo ciclo que PowerCritter: idle, jump, fly 3 s, cae y espera 3 s.
public class AquaCritterBehaviour : PowerCritterBehaviour
{
    protected override void ApplyStats()
    {
        life = 6;
        flies = false;
        sightDistance = 8f;
        hopSpeed = 2.2f;
        jumpSpeed = 4f;
    }
}
