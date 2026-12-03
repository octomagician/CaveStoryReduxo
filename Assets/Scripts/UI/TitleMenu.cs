using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Escena Titulo. Primero «continue» o «new game». Después file 1, file 2 o file 3.
// El salto confirma. Arriba y abajo mueven la manita, la misma del guardado.
// Este lienzo no es el cuadro de diálogo.
public class TitleMenu : MonoBehaviour
{
    [Tooltip("Escena de una partida nueva. Igual que el archivo, sin .unity.")]
    public string newGameScene = "PrimeraCueva";

    [Tooltip("La manita del cuadro de guardado. Marca la opción elegida.")]
    public Sprite handSprite;

    enum Page
    {
        Main,
        Files
    }

    struct Row
    {
        public string label;
        public bool enabled;
        public int slot;
        public bool back;
    }

    TMP_FontAsset font;
    RectTransform canvas;
    RectTransform hand;
    readonly List<TMP_Text> labels = new List<TMP_Text>();
    readonly List<Row> rows = new List<Row>();
    Page page;
    bool pickingNew;
    int index;

    void Start()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
        }

        font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (font == null)
            font = TMP_Settings.defaultFontAsset;

        canvas = BuildCanvas();
        hand = BuildHand();
        ShowMain();
    }

    void Update()
    {
        if (rows.Count == 0)
            return;

        if (PressedUp())
            Move(-1);
        else if (PressedDown())
            Move(1);

        PlaceHand();

        if (!Input.GetButtonDown("Fire1"))
            return;

        Row row = rows[index];
        if (!row.enabled)
            return;

        if (page == Page.Main)
        {
            pickingNew = row.slot == 1;
            ShowFiles();
            return;
        }

        if (row.back)
        {
            ShowMain();
            return;
        }

        bool started = pickingNew
            ? SaveSlots.BeginNew(row.slot, newGameScene)
            : SaveSlots.BeginContinue(row.slot);

        if (!started)
            ShowFiles();
    }

    void ShowMain()
    {
        page = Page.Main;
        bool canContinue = SaveSlots.AnyUsed();
        rows.Clear();
        rows.Add(new Row { label = "continue", enabled = canContinue, slot = 0 });
        rows.Add(new Row { label = "new game", enabled = true, slot = 1 });
        index = canContinue ? 0 : 1;
        Draw();
    }

    void ShowFiles()
    {
        page = Page.Files;
        rows.Clear();
        int first = -1;
        for (int i = 0; i < SaveSlots.Count; i++)
        {
            SaveSlots.SlotInfo info = SaveSlots.Describe(i);
            bool enabled = pickingNew || info.used;
            string state = info.used ? info.scene : "empty";
            rows.Add(new Row
            {
                label = "file " + (i + 1) + "  -  " + state,
                enabled = enabled,
                slot = i
            });
            if (enabled && first < 0)
                first = i;
        }

        rows.Add(new Row { label = "back", enabled = true, back = true });
        index = first >= 0 ? first : rows.Count - 1;
        Draw();
    }

    void Draw()
    {
        for (int i = 0; i < labels.Count; i++)
            Destroy(labels[i].gameObject);
        labels.Clear();

        float step = 46f;
        float top = (rows.Count - 1) * step * 0.5f;
        for (int i = 0; i < rows.Count; i++)
        {
            TMP_Text text = BuildText(rows[i].label, -180f, top - i * step);
            text.color = rows[i].enabled ? Color.white : new Color(0.45f, 0.45f, 0.45f);
            labels.Add(text);
        }

        PlaceHand();
    }

    void Move(int direction)
    {
        if (rows.Count == 0)
            return;

        int next = index;
        for (int n = 0; n < rows.Count; n++)
        {
            next = (next + direction + rows.Count) % rows.Count;
            if (rows[next].enabled)
            {
                index = next;
                return;
            }
        }
    }

    void PlaceHand()
    {
        if (hand == null || index < 0 || index >= labels.Count)
            return;

        TMP_Text option = labels[index];
        option.ForceMeshUpdate();
        float leftOfText = option.rectTransform.anchoredPosition.x;
        hand.anchoredPosition = new Vector2(leftOfText - hand.sizeDelta.x * 0.5f - 6f, option.rectTransform.anchoredPosition.y);
        hand.SetAsLastSibling();
    }

    RectTransform BuildHand()
    {
        GameObject go = new GameObject("manita", typeof(RectTransform));
        go.transform.SetParent(canvas, false);

        Image image = go.AddComponent<Image>();
        image.sprite = handSprite;
        image.preserveAspect = true;
        image.raycastTarget = false;

        RectTransform rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(32f, 32f);
        return rect;
    }

    RectTransform BuildCanvas()
    {
        GameObject go = new GameObject("TitleCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Canvas canvasComponent = go.GetComponent<Canvas>();
        canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800f, 600f);
        scaler.matchWidthOrHeight = 0.5f;
        return go.GetComponent<RectTransform>();
    }

    TMP_Text BuildText(string label, float x, float y)
    {
        GameObject go = new GameObject(label, typeof(RectTransform));
        go.transform.SetParent(canvas, false);

        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = 32;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.text = label;
        text.raycastTarget = false;

        RectTransform rect = text.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.sizeDelta = new Vector2(560f, 40f);
        rect.anchoredPosition = new Vector2(x, y);
        return text;
    }

    bool PressedUp()
    {
        return Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
    }

    bool PressedDown()
    {
        return Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S);
    }
}
