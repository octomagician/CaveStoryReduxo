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

    void Awake()
    {
        if (hpBar == null) hpBar = FindNamed<Slider>("HP_bar");
        if (xpBar == null) xpBar = FindNamed<Slider>("XP_bar");
        if (levelDigit == null) levelDigit = FindNamed<Image>("lvl_count");
        if (hpDigitLeft == null) hpDigitLeft = FindNamed<Image>("hp_digit_2");
        if (hpDigitRight == null) hpDigitRight = FindNamed<Image>("hp_digit_1");
        OrderHpDigits();
    }

    void Start()
    {
        player = Player.instance;
        guns = FindFirstObjectByType<GunController>();

        if (player != null)
            player.OnHealthChanged += RefreshHealth;
        if (guns != null)
        {
            guns.OnGunChanged += RefreshWeapon;
            guns.OnExperienceChanged += RefreshWeapon;
        }

        RefreshHealth();
        RefreshWeapon();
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
        if (hpBar != null)
            hpBar.normalizedValue = (float)current / maximum;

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
        if (xpBar != null)
            xpBar.normalizedValue = (float)xp / need;

        ShowDigit(levelDigit, Mathf.Clamp(level, 0, 9));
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
