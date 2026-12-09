using System.Collections;
using UnityEngine;

// La primera pelea, en CuevaBalrogFinal.
// Quote entra y se queda quieto. La cámara va a Balrog y Toroko, con Balrog's Theme,
// y el secuestro queda en el primer cuadro hasta que cierran el diálogo.
// Luego Toroko se va, vuelve la cámara y Quote puede moverse.
// Al caer en este trigger, Balrog habla y empieza la pelea con Gravity.
public class BalrogIntro : MonoBehaviour
{
    const string IntroId = "CuevaBalrogFinal:intro";
    const string DefeatId = "CuevaBalrogFinal:balrog";

    public Sprite faceToroko;
    public Sprite faceBalrog;
    public Sprite faceBalrogHurt;
    public Sprite faceQuote;
    public AudioClip theme;
    public AudioClip gravity;
    public AudioClip victory;

    static readonly string[] IntroLines =
    {
        "You're the Mimiga the Doctor is looking for.",
        "You're Sue.",
        "What? You must be that monster.",
        "The monster who works with the Doctor.",
        "The lunchbox with legs.",
        "How funny. The Doctor is eager to see you.",
        "Wait. I'm not Sue.",
        "You'd better not resist."
    };

    static readonly string[] FightLines =
    {
        "I don't recognize you.",
        "Neither do I.",
        "Looking for trouble?",
        "Who is that Doctor?",
        "And why did you kidnap that rabbit?",
        "That's a Mimiga, battery pack.",
        "And it's none of your business.",
        "Doctor's orders?",
        "You know him?",
        "You mentioned his name.",
        "It's still none of your concern.",
        "Then step aside.",
        "You think you're tough with that junk?",
        "Want to see how tough it is?",
        "Get out of my way, tin can.",
        "Again with the lunchbox!"
    };

    BalrogBehaviour balrog;
    GameObject toroko;
    Animator torokoAnimator;
    Transform camParent;
    Vector3 camLocal;
    Camera cam;
    bool introDone;
    bool fightStarted;
    bool playerInside;

    void Awake()
    {
        if (SaveSlots.IsTaken(IntroId) || SaveSlots.IsTaken(DefeatId))
            return;

        GameObject found = GameObject.Find("Toroko_1");
        Animator anim = found != null ? found.GetComponent<Animator>() : null;
        if (anim != null)
            anim.speed = 0f;
    }

    void Start()
    {
        balrog = FindAnyObjectByType<BalrogBehaviour>();
        toroko = GameObject.Find("Toroko_1");
        if (toroko != null)
            torokoAnimator = toroko.GetComponent<Animator>();

        if (balrog != null)
        {
            balrog.ArmExit(
                "You'll pay for this, red cap.",
                faceBalrogHurt,
                "Guess this nigga wasn't that tough after all.",
                faceQuote,
                victory);
            balrog.Escaped += OnEscaped;
        }

        if (SaveSlots.IsTaken(DefeatId))
        {
            HideToroko();
            if (balrog != null)
                balrog.gameObject.SetActive(false);
            return;
        }

        if (balrog != null)
            balrog.WaitForFight();

        if (SaveSlots.IsTaken(IntroId))
        {
            HideToroko();
            introDone = true;
            TryConfront();
            return;
        }

        if (torokoAnimator != null)
            torokoAnimator.speed = 0f;
        Player.Hold();
        if (Sound.instance != null)
            Sound.instance.PlayBoss(theme);
        StartCoroutine(Opening());
    }

    void OnDestroy()
    {
        if (balrog != null)
            balrog.Escaped -= OnEscaped;
    }

    void OnEscaped()
    {
        SaveSlots.MarkTaken(DefeatId);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;
        TryConfront();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInside = false;
    }

    IEnumerator Opening()
    {
        if (balrog != null && toroko != null)
            balrog.FaceTowards(toroko.transform.position);

        Vector3 focus = transform.position;
        if (balrog != null && toroko != null)
            focus = (balrog.transform.position + toroko.transform.position) * 0.5f;
        else if (balrog != null)
            focus = balrog.transform.position;

        yield return FocusOn(focus);

        DialogueBox box = DialogueBox.FindBox();
        if (box != null && box.Show(IntroLines, null, null, null, IntroFaces()))
        {
            while (DialogueBox.IsOpen)
                yield return null;
        }

        if (torokoAnimator != null)
            torokoAnimator.speed = 1f;

        float left = 8f;
        while (left > 0f && toroko != null && toroko.activeInHierarchy && torokoAnimator != null)
        {
            left -= Time.deltaTime;
            if (torokoAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
                break;
            yield return null;
        }

        HideToroko();
        yield return ReturnCamera();
        SaveSlots.MarkTaken(IntroId);
        introDone = true;
        Player.Release();
        TryConfront();
    }

    void TryConfront()
    {
        if (!introDone || fightStarted || balrog == null || !playerInside)
            return;

        fightStarted = true;
        if (Player.instance != null)
            balrog.FaceTowards(Player.instance.transform.position);

        DialogueBox box = DialogueBox.FindBox();
        if (box == null || !box.Show(FightLines, StartBattle, null, null, FightFaces()))
            StartBattle();
    }

    void StartBattle()
    {
        if (balrog != null)
            balrog.BeginFight(gravity);
    }

    Sprite[] IntroFaces()
    {
        return new[]
        {
            faceBalrog, faceBalrog,
            faceToroko, faceToroko, faceToroko,
            faceBalrog,
            faceToroko,
            faceBalrog
        };
    }

    Sprite[] FightFaces()
    {
        return new[]
        {
            faceBalrog, faceQuote, faceBalrog, faceQuote, faceQuote,
            faceBalrog, faceBalrog, faceQuote, faceBalrog, faceQuote,
            faceBalrog, faceQuote, faceBalrog, faceQuote, faceQuote,
            faceBalrog
        };
    }

    IEnumerator FocusOn(Vector3 world)
    {
        cam = Camera.main;
        if (cam == null)
            yield break;

        Transform t = cam.transform;
        camParent = t.parent;
        camLocal = t.localPosition;
        Vector3 target = new Vector3(world.x, world.y, t.position.z);
        t.SetParent(null, true);
        float guard = 0f;
        while (Vector2.Distance(t.position, target) > 0.2f && guard < 3f)
        {
            guard += Time.deltaTime;
            Vector3 step = Vector3.MoveTowards(t.position, target, 8f * Time.deltaTime);
            step.z = target.z;
            t.position = step;
            yield return null;
        }

        t.position = target;
    }

    IEnumerator ReturnCamera()
    {
        if (cam == null)
            yield break;

        Transform t = cam.transform;
        Vector3 back = camParent != null ? camParent.TransformPoint(camLocal) : t.position;
        back.z = t.position.z;
        float guard = 0f;
        while (Vector2.Distance(t.position, back) > 0.2f && guard < 3f)
        {
            guard += Time.deltaTime;
            Vector3 step = Vector3.MoveTowards(t.position, back, 8f * Time.deltaTime);
            step.z = back.z;
            t.position = step;
            yield return null;
        }

        if (camParent != null)
        {
            t.SetParent(camParent, false);
            t.localPosition = camLocal;
        }
    }

    void HideToroko()
    {
        if (toroko != null)
            toroko.SetActive(false);
    }
}
