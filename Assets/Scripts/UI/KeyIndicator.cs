using UnityEngine;
using UnityEngine.UI;

// Icono de la llave, a la izquierda del arma equipada, en la misma fila.
// Aparece al recogerla y sigue en las otras cuevas, porque el estado vive en SaveSlots.
public class KeyIndicator : MonoBehaviour
{
    public Sprite keySprite;

    Image icon;
    WeaponInventoryUI weapons;
    bool placed;

    void Start()
    {
        weapons = GetComponent<WeaponInventoryUI>();
        Build();
        SaveSlots.KeyGranted += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        SaveSlots.KeyGranted -= Refresh;
    }

    void LateUpdate()
    {
        if (placed || weapons == null || weapons.container == null)
            return;

        // FitToHud deja el contenedor en el canvas y el arma equipada en su esquina.
        if (weapons.container.parent != transform)
            return;

        Place();
        placed = true;
    }

    void Build()
    {
        Transform parent = weapons != null && weapons.container != null ? weapons.container : transform;
        GameObject slot = new GameObject("Key", typeof(RectTransform), typeof(Image));
        slot.transform.SetParent(parent, false);

        icon = slot.GetComponent<Image>();
        icon.sprite = keySprite;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
    }

    // Mismo alto que el arma equipada, con el mismo aire que hay entre las otras.
    void Place()
    {
        float size = weapons.iconSize;
        float scale = size / 16f;
        RectTransform rect = (RectTransform)icon.transform;
        if (rect.parent != weapons.container)
            rect.SetParent(weapons.container, false);

        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.sizeDelta = new Vector2(size, size);
        rect.anchoredPosition = new Vector2(-(size + weapons.spacing * scale), 0f);
    }

    void Refresh()
    {
        if (icon == null)
            return;

        icon.gameObject.SetActive(keySprite != null && SaveSlots.HasKey);
    }
}
