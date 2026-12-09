using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Vive en text_bg, el recuadro de texto del prefab DialogueCanvas, apagado.
// Cada cueva trae una instancia de ese prefab, así el cuadro es el mismo en todas.
// El texto es text_box y el icono de quien habla es face_icon.
// Show lo enciende, escribe la frase letra por letra con el sonido typeSound
// y deja el juego quieto hasta que el salto recorra todas las líneas.
// ShowChoice deja yes y no, y la manita marca cuál está escogida.
// El detalle está en Docs/dialogo.md.
public class DialogueBox : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    public TMP_Text message;
    public Image facePicture;
    public Sprite defaultFace;
    public Image itemPicture;
    public TMP_Text yesOption;
    public TMP_Text noOption;
    public RectTransform hand;

    [Header("Escritura")]
    public AudioClip typeSound;
    public float charsPerSecond = 40f;
    public float blipInterval = 0.05f;

    string[] lines;
    Sprite[] lineFaces;
    Sprite singleFace;
    int index;
    Action onClosed;
    Action<int> onLine;
    Action onYes;
    Action onNo;
    bool letterKeys;
    int openedFrame;
    bool finishThisFrame;
    bool choosing;
    int choice;
    bool holdForJingle;

    bool typing;
    int totalChars;
    float revealed;
    float lastBlip;

    public static DialogueBox FindBox()
    {
        return FindAnyObjectByType<DialogueBox>(FindObjectsInactive.Include);
    }

    // onLine avisa el índice de la frase que acaba de quedar en pantalla.
    // face es quien habla en todas. lineFaces, si viene, cambia el icono en cada frase.
    // Una entrada null de lineFaces deja el icono de siempre (Quote).
    public bool Show(string[] lines, Action onClosed, Action<int> onLine = null, Sprite face = null, Sprite[] lineFaces = null)
    {
        if (lines == null || lines.Length == 0 || message == null)
            return false;

        ReleaseJingleHold();
        this.lines = lines;
        this.lineFaces = lineFaces;
        singleFace = face;
        this.onClosed = onClosed;
        this.onLine = onLine;
        onYes = null;
        onNo = null;
        letterKeys = false;
        choosing = false;
        index = 0;
        openedFrame = Time.frameCount;
        finishThisFrame = false;
        IsOpen = true;
        Time.timeScale = 0f;
        HideItem();
        HideChoice();
        gameObject.SetActive(true);
        Write(lines[0]);
        onLine?.Invoke(0);
        return true;
    }

    // El salto no pasa de la frase que está en pantalla hasta que acaba la fanfarria.
    // Al acabar, esa frase se salta sola. La siguiente vuelve a depender del salto.
    public void HoldForJingle()
    {
        if (holdForJingle)
            return;

        holdForJingle = true;
        if (Sound.instance != null)
            Sound.instance.JingleEnded += OnJingleEnded;
    }

    void OnJingleEnded()
    {
        if (!holdForJingle)
            return;

        ReleaseJingleHold();
        if (typing)
            FinishTyping();

        if (lines == null)
        {
            finishThisFrame = true;
            return;
        }

        index++;
        if (index < lines.Length)
        {
            Write(lines[index]);
            onLine?.Invoke(index);
        }
        else
            finishThisFrame = true;
    }

    void ReleaseJingleHold()
    {
        if (Sound.instance != null)
            Sound.instance.JingleEnded -= OnJingleEnded;
        holdForJingle = false;
    }

    // yes queda a la izquierda y no a la derecha. La manita empieza en yes.
    // Sin letters, las flechas mueven y el salto confirma. No cierra si onNo es null.
    // Con letters, Y elige Yes y N elige No.
    public bool ShowChoice(string prompt, Action onYes, Action onNo = null, bool letters = false)
    {
        if (message == null || yesOption == null || noOption == null || hand == null)
            return false;

        lines = null;
        lineFaces = null;
        singleFace = null;
        onClosed = null;
        onLine = null;
        this.onYes = onYes;
        this.onNo = onNo;
        letterKeys = letters;
        choosing = true;
        choice = 0;
        openedFrame = Time.frameCount;
        finishThisFrame = false;
        IsOpen = true;
        Time.timeScale = 0f;
        HideItem();
        SetFace(null);
        yesOption.text = letters ? "Yes" : "yes";
        noOption.text = letters ? "No" : "no";
        yesOption.gameObject.SetActive(true);
        noOption.gameObject.SetActive(true);
        hand.gameObject.SetActive(true);
        gameObject.SetActive(true);
        Write(prompt);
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
        onNo = null;
        letterKeys = false;
        HideChoice();
        lines = new[] { line };
        index = 0;
        Write(line);
    }

    public void ShowItem(Sprite sprite)
    {
        if (itemPicture == null)
            return;

        itemPicture.sprite = sprite;
        itemPicture.gameObject.SetActive(sprite != null);
    }

    void ApplyFace()
    {
        Sprite sprite = null;
        if (lineFaces != null && index >= 0 && index < lineFaces.Length)
            sprite = lineFaces[index];
        if (sprite == null)
            sprite = singleFace;
        SetFace(sprite);
    }

    // Quien habla. null deja el icono por defecto.
    public void SetFace(Sprite sprite)
    {
        if (facePicture == null)
            return;

        Sprite shown = sprite != null ? sprite : defaultFace;
        if (shown != null)
            facePicture.sprite = shown;
        facePicture.gameObject.SetActive(shown != null);
    }

    // Pone la frase y empieza a escribirla desde la primera letra.
    void Write(string text)
    {
        ApplyFace();
        message.text = text;
        message.ForceMeshUpdate();
        totalChars = message.textInfo.characterCount;
        message.maxVisibleCharacters = 0;
        revealed = 0f;
        lastBlip = float.NegativeInfinity;
        typing = totalChars > 0;
    }

    // El salto mientras escribe deja la frase completa. El siguiente pasa a la que sigue.
    void FinishTyping()
    {
        typing = false;
        message.maxVisibleCharacters = int.MaxValue;
    }

    void Type()
    {
        if (!typing)
            return;

        // timeScale está en 0 mientras el cuadro está abierto
        revealed += Time.unscaledDeltaTime * charsPerSecond;
        int visible = Mathf.Min(totalChars, Mathf.FloorToInt(revealed));
        if (visible != message.maxVisibleCharacters)
        {
            message.maxVisibleCharacters = visible;
            Blip();
        }

        if (visible >= totalChars)
            FinishTyping();
    }

    void Blip()
    {
        if (typeSound == null || Sound.instance == null)
            return;

        if (Time.unscaledTime - lastBlip < blipInterval)
            return;

        lastBlip = Time.unscaledTime;
        Sound.instance.Play(typeSound);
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

    // La manita va a la izquierda del texto escogido. Se calcula en el espacio
    // del propio texto, así no depende de las anclas del cuadro.
    void PlaceHand()
    {
        TMP_Text option = choice == 0 ? yesOption : noOption;
        option.ForceMeshUpdate();

        RectTransform optionRect = option.rectTransform;
        Bounds bounds = option.textBounds;
        float handHalf = hand.rect.width * 0.5f * hand.lossyScale.x / optionRect.lossyScale.x;
        float gap = handHalf * 0.4f;

        Vector3 local = new Vector3(bounds.min.x - gap - handHalf, bounds.center.y, 0f);
        hand.position = optionRect.TransformPoint(local);
    }

    void Update()
    {
        if (!IsOpen || finishThisFrame)
            return;

        Type();

        if (holdForJingle)
            return;

        // el mismo frame en que se abre no cuenta: el salto es para la frase siguiente
        if (Time.frameCount == openedFrame)
            return;

        if (choosing)
        {
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                choice = 0;
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                choice = 1;

            if (letterKeys)
            {
                if (Input.GetKeyDown(KeyCode.Y))
                {
                    Confirm(0);
                    return;
                }
                if (Input.GetKeyDown(KeyCode.N))
                {
                    Confirm(1);
                    return;
                }
            }

            PlaceHand();

            if (!Input.GetButtonDown("Fire1"))
                return;

            if (typing)
            {
                FinishTyping();
                return;
            }

            Confirm(choice);
            return;
        }

        if (lines == null || !Input.GetButtonDown("Fire1"))
            return;

        Advance();
    }

    // Completa la frase si aún se escribe. Si ya está, pasa a la siguiente o cierra.
    void Advance()
    {
        if (lines == null)
        {
            finishThisFrame = true;
            return;
        }

        if (typing)
        {
            FinishTyping();
            return;
        }

        index++;
        if (index < lines.Length)
        {
            Write(lines[index]);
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
        typing = false;
        ReleaseJingleHold();
        IsOpen = false;
        Time.timeScale = 1f;

        Action done = onClosed;
        onClosed = null;
        onLine = null;
        onYes = null;
        onNo = null;
        letterKeys = false;
        lines = null;
        lineFaces = null;
        singleFace = null;
        HideItem();
        HideChoice();
        done?.Invoke();
        if (IsOpen)
            return;
        gameObject.SetActive(false);
    }

    void Confirm(int picked)
    {
        if (typing)
            FinishTyping();

        choosing = false;
        letterKeys = false;
        HideChoice();
        if (picked == 0)
        {
            Action yes = onYes;
            onYes = null;
            onNo = null;
            yes?.Invoke();
            return;
        }

        Action no = onNo;
        onYes = null;
        onNo = null;
        if (no != null)
            no.Invoke();
        else
            finishThisFrame = true;
    }

    void OnDestroy()
    {
        if (!IsOpen)
            return;

        IsOpen = false;
        Time.timeScale = 1f;
    }
}
