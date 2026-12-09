using UnityEngine;
using UnityEngine.SceneManagement;

// Una puerta, dos textos. sceneName es la escena destino.
// spawnName es el objeto vacío de ESA escena donde aparece Quote.
// Cada puerta de la escena lleva los suyos. No los cambies en el prefab.
// Quote la cruza solo si está abierta y, encima de ella, pulsa abajo.
// Si keyId tiene texto, empieza cerrada: el mismo pulso abre el cuadro.
// Con esa llave dice que se abrió; sin ella, que no. Ya abierta, el siguiente pulso cruza.
public class Door : MonoBehaviour
{
    public static string PendingSpawn { get; private set; }

    [Tooltip("Nombre de la escena destino, igual que el archivo y sin .unity. Ejemplo: SegundaCueva")]
    public string sceneName;

    [Tooltip("Nombre del objeto vacío, dentro de esa escena, donde aparece Quote. Ejemplo: Spawn_From_Primera")]
    public string spawnName;

    [Tooltip("Abierta se cruza con la flecha de abajo. Cerrada no deja pasar.")]
    public bool open = true;

    [Tooltip("Vacío: no pide llave. Si tiene texto, solo esa llave la abre. Ejemplo: CuartaCueva")]
    public string keyId;

    public string openedLine = "opened the door.";
    public string lockedLine = "couldn't open the door.";

    [Tooltip("Cuadro de la puerta cerrada. Vacío: no se dibuja.")]
    public Sprite closedSprite;

    [Tooltip("Cuadro cuando ya está abierta.")]
    public Sprite openSprite;

    SpriteRenderer picture;

    static bool traveling;
    int overlaps;

    void Start()
    {
        if (string.IsNullOrEmpty(keyId))
            return;

        if (SaveSlots.IsTaken(SaveSlots.WorldId(this)))
            open = true;

        ShowFace();
    }

    void Update()
    {
        if (traveling || overlaps == 0 || DialogueBox.IsOpen || Player.IsDead || Player.Held)
            return;

        if (!PressedDown())
            return;

        if (!string.IsNullOrEmpty(keyId) && !open)
        {
            TryOpen();
            return;
        }

        if (!open || string.IsNullOrEmpty(sceneName))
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

    void TryOpen()
    {
        DialogueBox box = DialogueBox.FindBox();
        if (box == null)
            return;

        bool can = SaveSlots.HoldsKey(keyId);
        if (!box.Show(new[] { can ? openedLine : lockedLine }, can ? Unlock : null))
            return;
    }

    void Unlock()
    {
        open = true;
        SaveSlots.MarkTaken(SaveSlots.WorldId(this));
        SaveSlots.SpendKey(keyId);
        ShowFace();
    }

    // PuertaCerrada tapa el hueco. Puerta_0 lo deja abierto. El dibujo se apoya en el suelo del trigger.
    void ShowFace()
    {
        if (closedSprite == null && openSprite == null)
            return;

        if (picture == null)
        {
            GameObject face = new GameObject("Face");
            face.transform.SetParent(transform, false);
            picture = face.AddComponent<SpriteRenderer>();
            picture.sortingLayerName = "Entities";
            picture.sortingOrder = -1;
        }

        picture.sprite = open ? openSprite : closedSprite;
        picture.enabled = picture.sprite != null;
        if (!picture.enabled)
            return;

        BoxCollider2D box = GetComponent<BoxCollider2D>();
        float bottom = box != null ? box.offset.y - box.size.y * 0.5f : -0.5f;
        float height = picture.sprite.rect.height / picture.sprite.pixelsPerUnit;
        picture.transform.localPosition = new Vector3(0f, bottom + height * 0.5f, 0f);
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
