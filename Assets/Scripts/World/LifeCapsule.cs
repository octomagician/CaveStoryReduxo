using UnityEngine;

// Cápsula de vida. El jugador, encima de ella, pulsa abajo.
// El cuadro muestra las frases de este objeto y el salto las recorre. Al terminar, sube la vida máxima.
// El flujo del cuadro está en Docs/dialogo.md.
public class LifeCapsule : MonoBehaviour
{
    [TextArea(1, 3)]
    public string[] lines =
    {
        "obtained a Life Capsule.",
        "Max life increased by 3."
    };

    public int maxLifeBonus = 3;
    public AudioClip pickupSound;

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
        if (Sound.instance != null && Sound.instance.PlayJingle(pickupSound))
            box.HoldForJingle();
    }

    void Collect()
    {
        SaveSlots.MarkTaken(SaveSlots.WorldId(this));

        if (Player.instance != null)
            Player.instance.IncreaseMaxHealth(maxLifeBonus);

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
