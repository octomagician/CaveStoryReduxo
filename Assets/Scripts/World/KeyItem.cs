using UnityEngine;

// Llave. El jugador, encima de ella, pulsa abajo.
// El cuadro dice que la recogió y suena pickupSound. Al cerrar, desaparece.
// El flujo del cuadro está en Docs/dialogo.md.
public class KeyItem : MonoBehaviour
{
    [TextArea(1, 3)]
    public string[] lines =
    {
        "obtained a Key."
    };

    public AudioClip pickupSound;

    int overlaps;
    bool used;

    void Start()
    {
        // Guardado, todavía no. Partir de LifeCapsule.Start:
        // si SaveSlots.IsTaken(SaveSlots.WorldId(this)), esta llave ya se recogió.
        // used = true y Destroy(gameObject) para que no vuelva a aparecer.
    }

    void Update()
    {
        if (used || overlaps == 0 || DialogueBox.IsOpen)
            return;

        if (!PressedDown())
            return;

        DialogueBox box = DialogueBox.FindBox();
        if (box == null)
            return;

        if (!box.Show(lines, Collect))
            return;

        used = true;
        Sound.instance.Play(pickupSound);
    }

    void Collect()
    {
        // Guardado, todavía no. Partir de LifeCapsule.Collect, antes del Destroy:
        // SaveSlots.MarkTaken(SaveSlots.WorldId(this)).
        // El disquete ya escribe esa lista (el campo "taken" de SaveSlots) al guardar.
        Destroy(gameObject);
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
