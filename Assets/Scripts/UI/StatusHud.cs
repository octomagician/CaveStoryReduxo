using UnityEngine;
using UnityEngine.UI;

// Vida y experiencia del arma equipada. Las barras son sliders.
// Los números no son texto: cada cifra es un sprite numbers_0 .. numbers_9.
public class StatusHud : MonoBehaviour
{
    public Slider hpBar;
    public Slider xpBar;
    public Image levelDigit;
    public Image hpDigitLeft; // la decena, el sprite de más a la izquierda
    public Image hpDigitRight; // la unidad
    public Sprite[] digits; // numbers_0 a numbers_9

    Player player;
    GunController guns;
    Image hpFill;
    Image xpFill;
    Sprite hpSprite;
    Sprite xpSprite;
    Color hpColor = Color.white;
    Color xpColor = Color.white;
    static Sprite whiteSprite;
    int shownHealth = int.MinValue;
    int shownXp = int.MinValue;
    int shownGun = -1;
    Coroutine hpBlink;
    Coroutine xpBlink;

    const float BlinkStep = 0.06f;
    const int BlinkTimes = 3;

    void Awake()
    {
        if (hpBar == null) hpBar = FindNamed<Slider>("HP_bar");
        if (xpBar == null) xpBar = FindNamed<Slider>("XP_bar");
        if (levelDigit == null) levelDigit = FindNamed<Image>("lvl_count");
        if (hpDigitLeft == null) hpDigitLeft = FindNamed<Image>("hp_digit_2");
        if (hpDigitRight == null) hpDigitRight = FindNamed<Image>("hp_digit_1");
        OrderHpDigits();
        hpFill = FillOf(hpBar, ref hpColor, ref hpSprite);
        xpFill = FillOf(xpBar, ref xpColor, ref xpSprite);
    }

    // El rojo y el amarillo están en el sprite. El tinte del Image ya es blanco.
    Image FillOf(Slider bar, ref Color color, ref Sprite sprite)
    {
        Image fill = null;
        if (bar != null && bar.fillRect != null)
            fill = bar.fillRect.GetComponent<Image>();
        if (fill == null && bar != null)
        {
            foreach (Image image in bar.GetComponentsInChildren<Image>(true))
            {
                if (image.gameObject.name == "Fill")
                {
                    fill = image;
                    break;
                }
            }
        }

        if (fill == null)
            return null;

        color = fill.color;
        sprite = fill.sprite;
        return fill;
    }

    static Sprite White()
    {
        if (whiteSprite != null)
            return whiteSprite;

        Texture2D tex = Texture2D.whiteTexture;
        whiteSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        return whiteSprite;
    }

    void Start()
    {
        player = Player.instance;
        if (player != null)
            player.OnHealthChanged += RefreshHealth;

        BindGuns();
        RefreshHealth();
        RefreshWeapon();
    }

    // Misma razón que el inventario: el Holster que cuenta es el que viaja, no el que la escena tira.
    void Update()
    {
        if (guns == null)
        {
            BindGuns();
            RefreshWeapon();
        }
    }

    void BindGuns()
    {
        GunController found = GunController.Current;
        if (found == null || guns == found)
            return;

        guns = found;
        guns.OnGunChanged += RefreshWeapon;
        guns.OnExperienceChanged += RefreshWeapon;
    }

    void OnDestroy()
    {
        if (player != null)
            player.OnHealthChanged -= RefreshHealth;
        if (guns != null)
        {
            guns.OnGunChanged -= RefreshWeapon;
            guns.OnExperienceChanged -= RefreshWeapon;
        }
    }

    // hp_digit_2 quedó a la izquierda de hp_digit_1. El de menor x es la decena.
    void OrderHpDigits()
    {
        if (hpDigitLeft == null || hpDigitRight == null)
            return;

        float left = ((RectTransform)hpDigitLeft.transform).anchoredPosition.x;
        float right = ((RectTransform)hpDigitRight.transform).anchoredPosition.x;
        if (left <= right)
            return;

        Image swap = hpDigitLeft;
        hpDigitLeft = hpDigitRight;
        hpDigitRight = swap;
    }

    void RefreshHealth()
    {
        if (player == null)
            player = Player.instance;
        if (player == null)
            return;

        int current = Mathf.Max(0, player.Health);
        int maximum = Mathf.Max(1, player.maxHealth);
        bool changed = shownHealth != int.MinValue && current != shownHealth;
        shownHealth = current;
        if (hpBar != null)
        {
            if (current > 0)
                hpBar.gameObject.SetActive(true);
            hpBar.normalizedValue = (float)current / maximum;
            if (changed)
                hpBlink = Flash(hpBlink, hpFill, hpSprite, hpColor, hpBar, current == 0);
            else if (current == 0)
                hpBar.gameObject.SetActive(false);
        }

        current = Mathf.Min(current, 99);
        ShowDigit(hpDigitLeft, current / 10);
        ShowDigit(hpDigitRight, current % 10);
    }

    void RefreshWeapon()
    {
        if (guns == null)
            guns = FindFirstObjectByType<GunController>();
        if (guns == null || guns.gunsOwned == null || guns.gunsOwned.Count == 0)
            return;

        int index = guns.EquippedGunID;
        int level = guns.GetLevel(index);
        int xp = guns.GetXp(index);
        int need = Mathf.Max(1, guns.GetXpToNext(index));
        bool changed = shownGun == index && shownXp != int.MinValue && xp != shownXp;
        shownGun = index;
        shownXp = xp;
        if (xpBar != null)
        {
            if (xp > 0)
                xpBar.gameObject.SetActive(true);
            xpBar.normalizedValue = (float)xp / need;
            if (changed)
                xpBlink = Flash(xpBlink, xpFill, xpSprite, xpColor, xpBar, xp == 0);
            else if (xp == 0)
                xpBar.gameObject.SetActive(false);
        }

        ShowDigit(levelDigit, Mathf.Clamp(level, 0, 9));
    }

    Coroutine Flash(Coroutine running, Image fill, Sprite picture, Color original, Slider bar, bool hideAfter)
    {
        if (running != null)
            StopCoroutine(running);
        Restore(fill, picture, original);
        return StartCoroutine(Blink(fill, picture, original, bar, hideAfter));
    }

    System.Collections.IEnumerator Blink(Image fill, Sprite picture, Color original, Slider bar, bool hideAfter)
    {
        for (int i = 0; i < BlinkTimes; i++)
        {
            if (fill != null)
            {
                fill.sprite = White();
                fill.color = Color.white;
            }
            yield return new WaitForSeconds(BlinkStep);
            Restore(fill, picture, original);
            yield return new WaitForSeconds(BlinkStep);
        }

        Restore(fill, picture, original);
        if (hideAfter && bar != null)
            bar.gameObject.SetActive(false);
    }

    static void Restore(Image fill, Sprite picture, Color original)
    {
        if (fill == null)
            return;

        fill.sprite = picture;
        fill.color = original;
    }

    void ShowDigit(Image image, int digit)
    {
        if (image == null || digits == null || digit < 0 || digit >= digits.Length || digits[digit] == null)
            return;

        image.sprite = digits[digit];
    }

    T FindNamed<T>(string objectName) where T : Component
    {
        foreach (T item in GetComponentsInChildren<T>(true))
        {
            if (item.gameObject.name == objectName)
                return item;
        }

        return null;
    }
}
