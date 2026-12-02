using System;
using UnityEngine;
using UnityEngine.UI;

// Cuadro de la parte de abajo. Empieza apagado.
// Show lo enciende, pone el texto que trae el objeto y deja el juego quieto
// hasta que el salto recorra todas las líneas.
public class DialogueBox : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    public Text message;

    string[] lines;
    int index;
    Action onClosed;
    int openedFrame;
    bool finishThisFrame;

    public static DialogueBox FindBox()
    {
        return FindFirstObjectByType<DialogueBox>(FindObjectsInactive.Include);
    }

    void Awake()
    {
        if (message != null && message.font == null)
            message.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    // lines son las frases de ese objeto, en orden. onClosed corre al cerrar.
    // Devuelve false si no hay cuadro o no hay frases.
    public bool Show(string[] lines, Action onClosed)
    {
        if (lines == null || lines.Length == 0 || message == null)
            return false;

        this.lines = lines;
        this.onClosed = onClosed;
        index = 0;
        openedFrame = Time.frameCount;
        finishThisFrame = false;
        IsOpen = true;
        Time.timeScale = 0f;
        gameObject.SetActive(true);

        if (message.font == null)
            message.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        message.text = lines[0];
        return true;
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
            message.text = lines[index];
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
        lines = null;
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
