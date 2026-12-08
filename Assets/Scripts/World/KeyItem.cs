using UnityEngine;

// Llave. El jugador, encima de ella, pulsa abajo.
// El cuadro dice que la recogió y suena pickupSound. Al cerrar, desaparece
// y el icono a la izquierda del arma equipada se enciende.
// El flujo del cuadro está en Docs/dialogo.md.
public class KeyItem : MonoBehaviour
{
    [TextArea(1, 3)]
    public string[] lines =
    {
        "obtained a Key."
    };

    public AudioClip pickupSound;

    [Tooltip("Qué puerta abre. Door_Adelante pide CuartaCueva. Door_Adelante_2 pide QuintaCueva.")]
    public string keyId;

    int overlaps;
    bool used;

    void Start()
    {
        if (!SaveSlots.IsTaken(SaveSlots.WorldId(this)))
            return;

        used = true;
        Destroy(gameObject);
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
        SaveSlots.MarkTaken(SaveSlots.WorldId(this));
        SaveSlots.GrantKey(string.IsNullOrEmpty(keyId) ? SaveSlots.WorldId(this) : keyId);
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
