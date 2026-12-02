using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Vive en el Canvas de la escena, apagado. El texto es el objeto msj.
// Show lo enciende, escribe la frase del objeto y deja el juego quieto
// hasta que el salto recorra todas las líneas. ShowChoice deja yes y no,
// y la manita marca cuál está escogida. El detalle está en Docs/dialogo.md.
public class DialogueBox : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    public TMP_Text message;
    public Image itemPicture;
    public TMP_Text yesOption;
    public TMP_Text noOption;
    public RectTransform hand;

    string[] lines;
    int index;
    Action onClosed;
    Action<int> onLine;
    Action onYes;
    int openedFrame;
    bool finishThisFrame;
    bool choosing;
    int choice;

    public static DialogueBox FindBox()
    {
        return FindFirstObjectByType<DialogueBox>(FindObjectsInactive.Include);
    }

    // onLine avisa el índice de la frase que acaba de quedar en pantalla.
    public bool Show(string[] lines, Action onClosed, Action<int> onLine = null)
    {
        if (lines == null || lines.Length == 0 || message == null)
            return false;

        this.lines = lines;
        this.onClosed = onClosed;
        this.onLine = onLine;
        onYes = null;
        choosing = false;
        index = 0;
        openedFrame = Time.frameCount;
        finishThisFrame = false;
        IsOpen = true;
        Time.timeScale = 0f;
        HideItem();
        HideChoice();
        message.text = lines[0];
        gameObject.SetActive(true);
        onLine?.Invoke(0);
        return true;
    }

    // yes queda a la izquierda y no a la derecha. La manita empieza en yes.
    // El salto sobre yes llama onYes. El salto sobre no cierra el cuadro.
    public bool ShowChoice(string prompt, Action onYes)
    {
        if (message == null || yesOption == null || noOption == null || hand == null)
            return false;

        lines = null;
        onClosed = null;
        onLine = null;
        this.onYes = onYes;
        choosing = true;
        choice = 0;
        openedFrame = Time.frameCount;
        finishThisFrame = false;
        IsOpen = true;
        Time.timeScale = 0f;
        HideItem();
        message.text = prompt;
        yesOption.text = "yes";
        noOption.text = "no";
        yesOption.gameObject.SetActive(true);
        noOption.gameObject.SetActive(true);
        hand.gameObject.SetActive(true);
        gameObject.SetActive(true);
        PlaceHand();
        return true;
    }

    // La frase que queda después de escoger yes. El salto siguiente cierra.
    public void ShowLine(string line)
    {
        if (message == null || string.IsNullOrEmpty(line))
            return;

        choosing = false;
        onYes = null;
        HideChoice();
        lines = new[] { line };
        index = 0;
        message.text = line;
    }

    public void ShowItem(Sprite sprite)
    {
        if (itemPicture == null)
            return;

        itemPicture.sprite = sprite;
        itemPicture.gameObject.SetActive(sprite != null);
    }

    void HideItem()
    {
        if (itemPicture != null)
            itemPicture.gameObject.SetActive(false);
    }

    void HideChoice()
    {
        if (yesOption != null)
            yesOption.gameObject.SetActive(false);
        if (noOption != null)
            noOption.gameObject.SetActive(false);
        if (hand != null)
            hand.gameObject.SetActive(false);
    }

    void PlaceHand()
    {
        TMP_Text option = choice == 0 ? yesOption : noOption;
        option.ForceMeshUpdate();
        float leftOfText = option.rectTransform.anchoredPosition.x - option.preferredWidth * 0.5f;
        hand.anchoredPosition = new Vector2(leftOfText - hand.sizeDelta.x * 0.5f - 6f, option.rectTransform.anchoredPosition.y);
    }

    void Update()
    {
        if (!IsOpen || finishThisFrame)
            return;

        // el mismo frame en que se abre no cuenta: el salto es para la frase siguiente
        if (Time.frameCount == openedFrame)
            return;

        if (choosing)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
                choice = 0;
            else if (Input.GetKeyDown(KeyCode.RightArrow))
                choice = 1;

            PlaceHand();

            if (!Input.GetButtonDown("Fire1"))
                return;

            choosing = false;
            HideChoice();
            if (choice == 0)
            {
                Action yes = onYes;
                onYes = null;
                yes?.Invoke();
            }
            else
                finishThisFrame = true;

            return;
        }

        if (lines == null || !Input.GetButtonDown("Fire1"))
            return;

        index++;
        if (index < lines.Length)
        {
            message.text = lines[index];
            onLine?.Invoke(index);
        }
        else
            finishThisFrame = true;
    }

    void LateUpdate()
    {
        if (!finishThisFrame)
            return;

        finishThisFrame = false;
        choosing = false;
        IsOpen = false;
        Time.timeScale = 1f;

        Action done = onClosed;
        onClosed = null;
        onLine = null;
        onYes = null;
        lines = null;
        HideItem();
        HideChoice();
        done?.Invoke();
        gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (!IsOpen)
            return;

        IsOpen = false;
        Time.timeScale = 1f;
    }
}
