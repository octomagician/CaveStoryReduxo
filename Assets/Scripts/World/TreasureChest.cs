using UnityEngine;

// Cofre. Encima, la flecha de abajo lo abre. El salto avanza el cuadro, igual que la cápsula.
// El nombre y el dibujo se ponen en la instancia de la escena, no en el prefab.
// El dibujo sale en el cuadro objeto del Canvas. El flujo está en Docs/dialogo.md.
public class TreasureChest : MonoBehaviour
{
    [Tooltip("Se concatena en «Obtained the ». Cámbialo en el cofre de la escena.")]
    public string itemName;

    [Tooltip("Dibujo del objeto. Cámbialo en el cofre de la escena.")]
    public Sprite itemSprite;

    [Tooltip("Arma que entrega este cofre. Vacío si el cofre no da un arma.")]
    public Gun grantGun;

    [Tooltip("Cuadro abierto. Se queda puesto cuando el cofre ya se vació.")]
    public Sprite openSprite;
    public AudioClip openSound;
    public AudioClip itemSound;

    SpriteRenderer spriteRenderer;
    Animator animator;

    int overlaps;
    bool used;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        if (!SaveSlots.IsTaken(SaveSlots.WorldId(this)))
            return;

        used = true;
        StayOpen();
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

        string[] lines =
        {
            "opened the treatuse chest.",
            "Obtained the " + itemName
        };

        if (!box.Show(lines, null, OnLine))
            return;

        if (Sound.instance != null)
            Sound.instance.Play(openSound);
        used = true;
        SaveSlots.MarkTaken(SaveSlots.WorldId(this));
        if (grantGun != null)
            SaveSlots.UnlockWeapon(grantGun.name);
    }

    void OnLine(int index)
    {
        if (index != 1)
            return;

        DialogueBox box = DialogueBox.FindBox();
        box.ShowItem(itemSprite);
        StayOpen();
        if (grantGun != null && Sound.instance != null && Sound.instance.PlayJingle(itemSound))
            box.HoldForJingle();
    }

    void StayOpen()
    {
        if (animator != null)
            animator.enabled = false;

        if (spriteRenderer != null && openSprite != null)
            spriteRenderer.sprite = openSprite;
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
