using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Al entrar en OctavaCueva: Seal Chamber, el cuadro y después Last Battle.
// Al caer Balrog, silencio, explosiones y Toroko. Luego los créditos. Esc vuelve a Titulo.
public class OctavaFinale : MonoBehaviour
{
    public AudioClip sealChamber;
    public AudioClip lastBattle;
    public Sprite faceBalrog;
    public Sprite faceQuote;
    public Sprite faceDefeated;
    public Sprite faceToroko;
    public Sprite[] fallSprites;
    public GameObject experiencePrefab;
    public GameObject heartPrefab;
    public TMP_FontAsset creditFont;

    const string Names =
        "Basurto Saucedo Dante Raziel\n" +
        "Castro Saenz Jonathan Iván\n" +
        "De León Azpilcueta Ana Luisa\n" +
        "Rangel Vazquez Erick Israel";

    const string Inspired = "Inspirado en un mod LM de cave story";

    static readonly string[] OpeningLines =
    {
        "You don't give up, do you?",
        "Who ran away last time?",
        "Straight to the point, red cap.",
        "What do you want?",
        "I came for my emotional support pet.",
        "You came for the Mimiga?",
        "I'm sorry, my friend.",
        "The Doctor is already coming for her.",
        "The Doctor will have to keep wishing.",
        "You have no idea what you're saying.",
        "Turn around and get lost.",
        "I'll look the other way and let you leave, if you want to live.",
        "Unfortunately, that isn't going to happen.",
        "One of us is going to regret this."
    };

    static readonly string[] LastWords =
    {
        "You really are an idiot if you think you can handle him.",
        "He already has the red flowers.",
        "It's only a matter of time.",
        "Don't think this is the end, soldier from the surface."
    };

    static readonly string[] AfterFall =
    {
        "The Doctor is already coming, Quote.",
        "And backup is already on the way.",
        "Give me the silver locket.",
        "Are you sure?",
        "No.",
        "But we don't have another choice."
    };

    BalrogBehaviour balrog;
    SpriteRenderer body;
    Material normalMaterial;
    Material whiteMaterial;
    bool bursting;
    bool credits;

    void Start()
    {
        balrog = FindFirstObjectByType<BalrogBehaviour>();
        if (balrog == null)
            return;

        balrog.WaitForFight();
        balrog.ArmFinale();
        balrog.Fell += OnFell;
        if (experiencePrefab != null)
            balrog.experienceDropPrefab = experiencePrefab;
        if (heartPrefab != null)
            balrog.smallHeartPrefab = heartPrefab;

        StartCoroutine(Opening());
    }

    void OnDestroy()
    {
        if (balrog != null)
            balrog.Fell -= OnFell;
        if (whiteMaterial != null)
            Destroy(whiteMaterial);
    }

    void Update()
    {
        if (!credits || !Input.GetKeyDown(KeyCode.Escape))
            return;

        Time.timeScale = 1f;
        Player.Release();
        GunController.Release();
        SceneManager.LoadScene("Titulo");
    }

    IEnumerator Opening()
    {
        yield return null;
        yield return null;

        Player.Hold();
        if (Player.instance != null)
            balrog.FaceTowards(Player.instance.transform.position);

        if (Sound.instance != null)
            Sound.instance.PlayBoss(sealChamber);

        Talk(OpeningLines, Faces("BQBBQBBBQB" + "BBQB", faceBalrog), BeginBattle);
    }

    void BeginBattle()
    {
        int life = Mathf.Max(1, balrog.maxHealth * 4);
        balrog.Restore(life, life);
        balrog.chargeSpeed = 3.5f;
        balrog.jumpSpeed = 9f;
        balrog.hopSpeed = 1.2f;
        balrog.recoverTime = 1.2f;
        balrog.shotCooldown = 1.5f;
        balrog.chargesBeforeJump = 1;
        balrog.hitDrops = true;
        Player.Release();
        balrog.BeginFight(lastBattle);
    }

    void OnFell()
    {
        StartCoroutine(Defeat());
    }

    IEnumerator Defeat()
    {
        Player.Hold();
        if (Sound.instance != null)
            Sound.instance.StopMusic();

        body = balrog.GetComponent<SpriteRenderer>();
        PrepareFlash();
        bursting = true;
        StartCoroutine(Blink());
        StartCoroutine(Bursts());

        bool closed = false;
        Talk(LastWords, Faces("BBBB", faceDefeated), () => closed = true);
        while (!closed)
            yield return null;

        bursting = false;
        Paint(false);

        Vector3 at = body != null ? body.bounds.center : balrog.transform.position;
        for (int i = 0; i < 8; i++)
            Boom(at + (Vector3)Random.insideUnitCircle * 0.7f);

        balrog.SpillExperience(12, 5);
        balrog.gameObject.SetActive(false);
        yield return DropToroko();
    }

    IEnumerator Blink()
    {
        bool white = false;
        while (bursting)
        {
            white = !white;
            Paint(white);
            yield return new WaitForSecondsRealtime(0.08f);
        }

        Paint(false);
    }

    IEnumerator Bursts()
    {
        while (bursting)
        {
            Vector3 at = body != null ? body.bounds.center : balrog.transform.position;
            Boom(at + (Vector3)Random.insideUnitCircle * 0.45f);
            yield return new WaitForSecondsRealtime(0.28f);
        }
    }

    IEnumerator DropToroko()
    {
        yield return new WaitForSeconds(1.1f);

        Player player = Player.instance;
        Vector3 land = player != null ? player.transform.position : Vector3.zero;
        float side = 1f;
        if (player != null)
        {
            SpriteRenderer quote = player.GetComponent<SpriteRenderer>();
            if (quote != null)
                side = quote.flipX ? 1f : -1f;
            land.x += side * 1.15f;
            RaycastHit2D ground = Physics2D.Raycast(land + Vector3.up * 2f, Vector2.down, 8f, LayerMask.GetMask("Obstacles"));
            if (ground.collider != null)
                land.y = ground.point.y + 0.7f;
        }

        GameObject toroko = new GameObject("Toroko");
        SpriteRenderer sprite = toroko.AddComponent<SpriteRenderer>();
        if (body != null)
        {
            sprite.sortingLayerID = body.sortingLayerID;
            sprite.sortingOrder = body.sortingOrder;
        }
        sprite.flipX = side < 0f;

        Vector3 from = land + Vector3.up * 5.5f;
        float t = 0f;
        const float FallTime = 1.5f;
        while (t < FallTime)
        {
            t += Time.deltaTime;
            float along = Mathf.Clamp01(t / FallTime);
            toroko.transform.position = Vector3.Lerp(from, land, along * along);
            sprite.sprite = FallFrame(t);
            yield return null;
        }

        toroko.transform.position = land;
        if (fallSprites != null && fallSprites.Length > 0)
            sprite.sprite = fallSprites[0];

        Talk(AfterFall, Faces("TQQTQT", faceToroko), ShowCredits);
    }

    Sprite FallFrame(float time)
    {
        if (fallSprites == null || fallSprites.Length == 0)
            return faceToroko;

        int step = Mathf.FloorToInt(time / 0.1f);
        int index = fallSprites.Length - 1 - (step % fallSprites.Length);
        return fallSprites[index];
    }

    void ShowCredits()
    {
        credits = true;
        Time.timeScale = 0f;

        Canvas canvas = HudCanvas();
        if (canvas == null)
            canvas = MakeCanvas();

        GameObject veilObject = new GameObject("Credits");
        veilObject.transform.SetParent(canvas.transform, false);
        RectTransform veilRect = veilObject.AddComponent<RectTransform>();
        Stretch(veilRect);
        Image veil = veilObject.AddComponent<Image>();
        Texture2D tex = Texture2D.whiteTexture;
        veil.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        veil.color = new Color(0f, 0f, 0f, 0f);
        veil.raycastTarget = false;
        veilObject.transform.SetAsLastSibling();

        TextMeshProUGUI names = MakeText(veilObject.transform, Names, 22, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 24), new Vector2(760, 280));
        TextMeshProUGUI line = MakeText(veilObject.transform, Inspired + "\nesc", 16, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 18), new Vector2(760, 70));
        StartCoroutine(FadeIn(veil, names, line));
    }

    IEnumerator FadeIn(Image veil, TextMeshProUGUI names, TextMeshProUGUI line)
    {
        if (names != null)
            names.color = new Color(1f, 1f, 1f, 0f);
        if (line != null)
            line.color = new Color(1f, 1f, 1f, 0f);

        float t = 0f;
        while (t < 0.8f)
        {
            t += Time.unscaledDeltaTime;
            if (veil != null)
                veil.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t / 0.8f));
            yield return null;
        }

        if (veil != null)
            veil.color = Color.black;
        if (names != null)
            names.color = Color.white;
        if (line != null)
            line.color = Color.white;
    }

    Canvas HudCanvas()
    {
        if (BossHealthBar.Current != null)
        {
            Canvas canvas = BossHealthBar.Current.GetComponent<Canvas>();
            if (canvas != null)
                return canvas;
        }

        StatusHud hud = FindFirstObjectByType<StatusHud>();
        if (hud == null)
            return null;

        return hud.GetComponentInParent<Canvas>();
    }

    Canvas MakeCanvas()
    {
        GameObject go = new GameObject("CreditsCanvas");
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960f, 540f);
        scaler.matchWidthOrHeight = 1f;
        return canvas;
    }

    TextMeshProUGUI MakeText(Transform parent, string value, float size, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 box)
    {
        GameObject go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        if (creditFont != null)
            text.font = creditFont;
        text.text = value;
        text.fontSize = size;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(1f, 1f, 1f, 0f);
        text.raycastTarget = false;
        RectTransform rect = text.rectTransform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, anchorMin.y < 0.5f ? 0f : 0.5f);
        rect.sizeDelta = box;
        rect.anchoredPosition = pos;
        return text;
    }

    void Talk(string[] lines, Sprite[] faces, System.Action done)
    {
        DialogueBox box = DialogueBox.FindBox();
        if (box == null || !box.Show(lines, done, null, null, faces))
            done?.Invoke();
    }

    Sprite[] Faces(string who, Sprite other)
    {
        Sprite[] faces = new Sprite[who.Length];
        for (int i = 0; i < who.Length; i++)
        {
            if (who[i] == 'Q')
                faces[i] = faceQuote;
            else if (who[i] == 'T')
                faces[i] = faceToroko;
            else
                faces[i] = other;
        }
        return faces;
    }

    void PrepareFlash()
    {
        if (body == null || whiteMaterial != null)
            return;

        normalMaterial = body.sharedMaterial;
        Shader shader = Shader.Find("Cave/FlashWhite");
        if (shader != null)
            whiteMaterial = new Material(shader);
    }

    void Paint(bool white)
    {
        if (body == null)
            return;

        if (whiteMaterial != null)
        {
            body.material = white ? whiteMaterial : normalMaterial;
            body.enabled = true;
            return;
        }

        body.enabled = !white;
    }

    void Boom(Vector3 at)
    {
        if (ObjectPoolManager.instance == null)
            return;

        GameObject boom = ObjectPoolManager.instance.SpawnFromPool("particle_explosion", at, Quaternion.identity);
        if (boom == null)
            return;

        ParticleSystem[] systems = boom.GetComponentsInChildren<ParticleSystem>(true);
        for (int i = 0; i < systems.Length; i++)
        {
            ParticleSystem.MainModule main = systems[i].main;
            main.useUnscaledTime = true;
        }
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
