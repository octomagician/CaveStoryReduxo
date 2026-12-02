using UnityEngine;
using UnityEngine.SceneManagement;

// Disquete de guardado. Encima, la flecha de abajo abre «Do you want to save».
// La manita marca yes o no y se mueve con las flechas izquierda y derecha.
// El salto confirma. Yes guarda y deja «Game Saved.»; el salto siguiente cierra.
// No cierra sin guardar. Se puede usar otra vez. El flujo está en Docs/dialogo.md.
public class SavePoint : MonoBehaviour
{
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

        box.ShowChoice("Do you want to save", OnYes);
    }

    void OnYes()
    {
        WriteSave();
        DialogueBox.FindBox().ShowLine("Game Saved.");
    }

    void WriteSave()
    {
        Player player = Player.instance;
        if (player == null)
            return;

        PlayerPrefs.SetString("save.scene", SceneManager.GetActiveScene().name);
        Vector3 position = player.transform.position;
        PlayerPrefs.SetFloat("save.x", position.x);
        PlayerPrefs.SetFloat("save.y", position.y);
        PlayerPrefs.SetInt("save.health", player.Health);
        PlayerPrefs.SetInt("save.maxHealth", player.maxHealth);
        PlayerPrefs.Save();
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
