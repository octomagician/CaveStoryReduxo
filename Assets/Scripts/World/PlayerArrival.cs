using UnityEngine;

// Va en el prefab del jugador, una sola vez.
// Si la partida se continúa, lo coloca donde se guardó.
// Si Quote cruzó una puerta, lo coloca en el objeto vacío que esa puerta indicó.
// Si abres la escena con Play, no hay puerta y Quote se queda donde está.
public class PlayerArrival : MonoBehaviour
{
    void Start()
    {
        if (SaveSlots.TakeContinuePosition(out Vector2 position))
        {
            transform.position = new Vector3(position.x, position.y, transform.position.z);
            return;
        }

        Door.Arrive();
    }
}
