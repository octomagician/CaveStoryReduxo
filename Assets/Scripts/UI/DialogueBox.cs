using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Vive en el Canvas de la escena, apagado. El texto es el objeto msj.
// Show lo enciende, escribe la frase del objeto y deja el juego quieto
// hasta que el salto recorra todas las líneas. El detalle está en Docs/dialogo.md.
public class DialogueBox : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    public TMP_Text message;
    public Image itemPicture;

    string[] lines;
    int index;
    Action onClosed;
    Action<int> onLine;
    int openedFrame;
    bool finishThisFrame;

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
        index = 0;
        openedFrame = Time.frameCount;
        finishThisFrame = false;
        IsOpen = true;
        Time.timeScale = 0f;
        HideItem();
        message.text = lines[0];
        gameObject.SetActive(true);
        onLine?.Invoke(0);
        return true;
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

    void Update()
    {
        if (!IsOpen || finishThisFrame)
            return;

        // el mismo frame en que se abre no cuenta: el salto es para la frase siguiente
        if (Time.frameCount == openedFrame)
            return;

        if (!Input.GetButtonDown("Fire1"))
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
        IsOpen = false;
        Time.timeScale = 1f;

        Action done = onClosed;
        onClosed = null;
        onLine = null;
        lines = null;
        HideItem();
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
