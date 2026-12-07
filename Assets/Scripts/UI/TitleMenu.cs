using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Escena Titulo. El canvas, los textos y la manita ya están en la escena.
// Primero «continue» o «new game». Después file 1, file 2 o file 3.
// El salto confirma. Arriba y abajo mueven la manita.
public class TitleMenu : MonoBehaviour
{
    [Tooltip("Escena de una partida nueva. Igual que el archivo, sin .unity.")]
    public string newGameScene = "PrimeraCueva";

    public RectTransform hand;
    public TextMeshProUGUI continueLabel;
    public TextMeshProUGUI newGameLabel;
    public TextMeshProUGUI[] fileLabels;
    public TextMeshProUGUI backLabel;

    enum Page
    {
        Main,
        Files
    }

    struct Row
    {
        public TextMeshProUGUI label;
        public bool enabled;
        public int slot;
        public bool back;
    }

    static readonly Color EnabledColor = Color.white;
    static readonly Color DisabledColor = new Color(0.45f, 0.45f, 0.45f);

    readonly List<Row> rows = new List<Row>();
    Page page;
    bool pickingNew;
    int index;

    void Start()
    {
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
        SetActive(continueLabel, true);
        SetActive(newGameLabel, true);
        SetFilesActive(false);
        SetActive(backLabel, false);

        bool canContinue = SaveSlots.AnyUsed();
        rows.Clear();
        rows.Add(new Row { label = continueLabel, enabled = canContinue, slot = 0 });
        rows.Add(new Row { label = newGameLabel, enabled = true, slot = 1 });
        Paint();
        index = canContinue ? 0 : 1;
        PlaceHand();
    }

    void ShowFiles()
    {
        page = Page.Files;
        SetActive(continueLabel, false);
        SetActive(newGameLabel, false);
        SetActive(backLabel, true);

        rows.Clear();
        int first = -1;
        int count = fileLabels == null ? 0 : fileLabels.Length;
        for (int i = 0; i < SaveSlots.Count && i < count; i++)
        {
            SaveSlots.SlotInfo info = SaveSlots.Describe(i);
            bool enabled = pickingNew || info.used;
            string state = info.used ? info.scene : "empty";
            fileLabels[i].text = "file " + (i + 1) + "  -  " + state;
            SetActive(fileLabels[i], true);
            rows.Add(new Row { label = fileLabels[i], enabled = enabled, slot = i });
            if (enabled && first < 0)
                first = rows.Count - 1;
        }

        rows.Add(new Row { label = backLabel, enabled = true, back = true });
        Paint();
        index = first >= 0 ? first : rows.Count - 1;
        PlaceHand();
    }

    void Paint()
    {
        for (int i = 0; i < rows.Count; i++)
        {
            if (rows[i].label == null)
                continue;
            rows[i].label.color = rows[i].enabled ? EnabledColor : DisabledColor;
        }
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
        if (hand == null || index < 0 || index >= rows.Count || rows[index].label == null)
            return;

        TextMeshProUGUI option = rows[index].label;
        option.ForceMeshUpdate();
        float leftOfText = option.rectTransform.anchoredPosition.x;
        hand.anchoredPosition = new Vector2(leftOfText - hand.sizeDelta.x * 0.5f - 6f, option.rectTransform.anchoredPosition.y);
        hand.SetAsLastSibling();
    }

    static void SetFilesActive(bool active, TextMeshProUGUI[] labels)
    {
        if (labels == null)
            return;
        for (int i = 0; i < labels.Length; i++)
            SetActive(labels[i], active);
    }

    void SetFilesActive(bool active)
    {
        SetFilesActive(active, fileLabels);
    }

    static void SetActive(TextMeshProUGUI label, bool active)
    {
        if (label != null)
            label.gameObject.SetActive(active);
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
