using UnityEngine;
using UnityEngine.SceneManagement;

// Una puerta, dos textos. sceneName es la escena destino.
// spawnName es el objeto vacío de ESA escena donde aparece Quote.
// Cada puerta de la escena lleva los suyos. No los cambies en el prefab.
// Quote la cruza solo si está abierta y, encima de ella, pulsa abajo.
public class Door : MonoBehaviour
{
    public static string PendingSpawn { get; private set; }

    [Tooltip("Nombre de la escena destino, igual que el archivo y sin .unity. Ejemplo: SegundaCueva")]
    public string sceneName;

    [Tooltip("Nombre del objeto vacío, dentro de esa escena, donde aparece Quote. Ejemplo: Spawn_From_Primera")]
    public string spawnName;

    [Tooltip("Abierta se cruza con la flecha de abajo. Cerrada no deja pasar.")]
    public bool open = true;

    static bool traveling;
    int overlaps;

    void Update()
    {
        if (traveling || !open || overlaps == 0 || DialogueBox.IsOpen || Player.IsDead)
            return;

        if (!PressedDown())
            return;

        if (string.IsNullOrEmpty(sceneName))
            return;

        traveling = true;
        PendingSpawn = spawnName;
        GunController.KeepAcrossScenes();

        try
        {
            SceneManager.LoadScene(sceneName);
        }
        catch (System.Exception)
        {
            traveling = false;
            PendingSpawn = null;
        }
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

    public static void Arrive()
    {
        string spawn = PendingSpawn;
        PendingSpawn = null;
        traveling = false;

        if (string.IsNullOrEmpty(spawn) || Player.instance == null)
            return;

        GameObject point = GameObject.Find(spawn);
        if (point == null)
            return;

        Player.instance.transform.position = point.transform.position;
    }
}
