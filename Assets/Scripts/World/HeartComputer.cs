using UnityEngine;

// Computadora del corazón. Encima, la flecha de abajo abre el cuadro.
// La frase es «life refilled». Al cerrar, la vida actual vuelve al máximo.
// Si ya tiene el Missile Launcher, los cohetes también vuelven al máximo.
// Se puede usar otra vez. El flujo está en Docs/dialogo.md.
public class HeartComputer : MonoBehaviour
{
    [TextArea(1, 3)]
    public string[] lines =
    {
        "life refilled"
    };

    public AudioClip refillSound;

    int overlaps;

    void Update()
    {
        if (overlaps == 0 || DialogueBox.IsOpen)
            return;

        if (!PressedDown())
            return;

        DialogueBox box = DialogueBox.FindBox();
        if (box == null)
            return;

        box.Show(lines, Refill);
    }

    void Refill()
    {
        if (Sound.instance != null)
            Sound.instance.Play(refillSound);
        if (Player.instance != null)
            Player.instance.RefillHealth();

        GunController guns = GunController.Current;
        if (guns == null)
            return;

        int missiles = guns.IndexOf(MissileAmmoDrop.GunName);
        if (missiles >= 0 && guns.IsAvailable(missiles))
            guns.RefillAmmo(missiles);
    }

    bool PressedDown()
    {
        return Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            overlaps++;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            overlaps = Mathf.Max(0, overlaps - 1);
    }
}
