using UnityEngine;
using UnityEngine.UI;

// La barra de abajo del sprite boss_hp. El relleno ocupa el hueco oscuro.
// Vive en el prefab del HUD, apagada. Balrog la enciende al empezar a pelear.
public class BossHealthBar : MonoBehaviour
{
    public static BossHealthBar Current { get; private set; }

    public GameObject bar;
    public Image fill;

    Entity boss;
    static Sprite pixel;

    void Awake()
    {
        Current = this;
        if (fill != null)
        {
            fill.sprite = Pixel();
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        }

        if (bar != null)
            bar.SetActive(false);
    }

    public void Show(Entity target)
    {
        if (boss != null)
            boss.OnHealthChanged -= Refresh;

        boss = target;
        if (boss != null)
            boss.OnHealthChanged += Refresh;
        if (bar != null)
            bar.SetActive(true);
        Refresh();
    }

    public void Hide()
    {
        if (boss != null)
            boss.OnHealthChanged -= Refresh;
        boss = null;
        if (bar != null)
            bar.SetActive(false);
    }

    void Refresh()
    {
        if (fill == null || boss == null || boss.maxHealth <= 0)
            return;

        fill.fillAmount = Mathf.Clamp01(boss.Health / (float)boss.maxHealth);
    }

    void OnDestroy()
    {
        if (boss != null)
            boss.OnHealthChanged -= Refresh;
        if (Current == this)
            Current = null;
    }

    static Sprite Pixel()
    {
        if (pixel != null)
            return pixel;

        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        pixel = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        return pixel;
    }
}
