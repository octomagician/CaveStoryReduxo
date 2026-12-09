using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

// Tres archivos en PlayerPrefs. El título elige cuál se juega.
// El disquete sobreescribe ese archivo: escena, lugar, vida, armas, lo recogido, la llave, la hora y VisitedSeptima.
// La partida en curso vive en memoria para cruzar puertas. El Holster viaja con ella.
// PlayerPrefs solo cambia al guardar: ahí entran vida, armas, experiencia y munición.
// Las armas de cofre viven en file.N.weapons. Sin ese nombre, GunController no las equipa.
// Cada llave vive en file.N.keys, por su keyId. Sin ese nombre, esa puerta no abre y el icono no sale.
// VisitedSeptima pasa a true la primera vez que carga SeptimaCueva.
public static class SaveSlots
{
    public const int Count = 3;

    public static int Active { get; private set; } = -1;

    static bool inRun;
    static bool hasBody;
    static int bodyHealth;
    static int bodyMax;
    static bool hasGuns;
    static int gunEquipped;
    static int[] gunLevels;
    static int[] gunXp;
    static float[] gunAmmo;
    static bool placeOnArrive;
    static bool sealing; // al morir no se copia el arma de esa vida encima del guardado
    static Vector2 continuePosition;
    static Player arriving;
    static GunController arrivingGuns;
    static readonly HashSet<string> taken = new HashSet<string>();
    static readonly HashSet<string> weapons = new HashSet<string>();
    static readonly HashSet<string> keys = new HashSet<string>();

    public static event System.Action WeaponUnlocked;
    public static event System.Action KeyGranted;

    public static bool HasKey => keys.Count > 0;

    public static bool VisitedSeptima { get; private set; }

    public struct SlotInfo
    {
        public bool used;
        public string scene;
        public int health;
        public int maxHealth;
        public string savedAt;
        public string weapons;
    }

    static readonly string[] WeaponOrder =
    {
        "Polar Star",
        "Missile Launcher",
        "Fireball",
        "Bubbler",
        "Machine Gun",
        "Nemesis",
        "Snake"
    };

    public static SlotInfo Describe(int slot)
    {
        MigrateLegacy();
        string scene = PlayerPrefs.GetString(Key(slot, "scene"), "");
        bool used = PlayerPrefs.GetInt(Key(slot, "used"), 0) == 1 && !string.IsNullOrEmpty(scene);
        int health = PlayerPrefs.GetInt(Key(slot, "health"), 1);
        int maxHealth = PlayerPrefs.GetInt(Key(slot, "maxHealth"), health);
        return new SlotInfo
        {
            used = used,
            scene = scene,
            health = health,
            maxHealth = maxHealth,
            savedAt = FormatSavedAt(PlayerPrefs.GetString(Key(slot, "savedAt"), "")),
            weapons = used ? WeaponSummary(slot) : ""
        };
    }

    public static bool AnyUsed()
    {
        for (int i = 0; i < Count; i++)
        {
            if (Describe(i).used)
                return true;
        }

        return false;
    }

    // Partida nueva en ese archivo. El disquete todavía no borra el guardado anterior.
    public static bool BeginNew(int slot, string scene)
    {
        if (!CanLoad(slot, scene))
            return false;

        Active = slot;
        inRun = true;
        hasBody = false;
        hasGuns = false;
        placeOnArrive = false;
        taken.Clear();
        weapons.Clear();
        keys.Clear();
        VisitedSeptima = false;
        sealing = true;
        GunController.Release();
        SceneManager.LoadScene(scene);
        return true;
    }

    // Carga el archivo y abre la escena en la que se guardó.
    public static bool BeginContinue(int slot)
    {
        SlotInfo info = Describe(slot);
        if (!info.used || !CanLoad(slot, info.scene))
            return false;

        Active = slot;
        inRun = true;
        hasBody = true;
        bodyHealth = PlayerPrefs.GetInt(Key(slot, "health"), 1);
        bodyMax = PlayerPrefs.GetInt(Key(slot, "maxHealth"), bodyHealth);
        LoadGuns(slot);
        LoadTaken(slot);
        LoadWeapons(slot);
        LoadKeys(slot);
        VisitedSeptima = PlayerPrefs.GetInt(Key(slot, "septima"), 0) == 1;
        continuePosition = new Vector2(
            PlayerPrefs.GetFloat(Key(slot, "x")),
            PlayerPrefs.GetFloat(Key(slot, "y")));
        placeOnArrive = true;
        sealing = true;
        GunController.Release();
        SceneManager.LoadScene(info.scene);
        return true;
    }

    // Yes de «try again?». Si ese archivo tiene guardado, lo carga.
    // Si no, empieza esa partida en startScene.
    public static bool ContinueActive(string startScene)
    {
        if (Active >= 0 && Describe(Active).used)
            return BeginContinue(Active);

        int slot = Active >= 0 ? Active : 0;
        return BeginNew(slot, startScene);
    }

    // El disquete. Si se abrió la cueva con Play, sin título, cae en el archivo 1.
    public static void WriteCurrent()
    {
        Player player = Player.instance;
        if (player == null)
            return;

        if (Active < 0)
            Active = 0;

        inRun = true;
        RememberHealth(player);
        RememberGuns(UnityEngine.Object.FindFirstObjectByType<GunController>());
        Flush(Active);
    }

    public static void Watch(Player player)
    {
        arriving = player;
        ApplyHealth(player);
    }

    public static void Unwatch(Player player)
    {
        if (arriving == player)
            arriving = null;
    }

    public static void RememberHealth(Player player)
    {
        if (!inRun || player == null)
            return;

        bodyHealth = player.Health;
        bodyMax = player.maxHealth;
        hasBody = true;

        if (arriving == null || arriving == player)
            return;

        ApplyHealth(arriving);
        arriving = null;
    }

    public static bool Watch(GunController guns)
    {
        arrivingGuns = guns;
        bool applied = ApplyGuns(guns);
        sealing = false;
        return applied;
    }

    public static void Unwatch(GunController guns)
    {
        if (arrivingGuns == guns)
            arrivingGuns = null;
    }

    public static void RememberGuns(GunController guns)
    {
        if (guns == null || sealing || Player.IsDead)
            return;

        guns.CaptureProgress(out int equipped, out int[] levels, out int[] xp, out float[] ammo);
        if (levels == null || levels.Length == 0)
            return;

        // Una cueva con menos armas no borra las que ya traía la partida.
        if (hasGuns && gunLevels != null && levels.Length < gunLevels.Length)
        {
            gunEquipped = Mathf.Clamp(equipped, 0, gunLevels.Length - 1);
            int count = levels.Length;
            for (int i = 0; i < count; i++)
            {
                gunLevels[i] = levels[i];
                if (gunXp != null && xp != null && i < gunXp.Length && i < xp.Length)
                    gunXp[i] = xp[i];
                if (gunAmmo != null && ammo != null && i < gunAmmo.Length && i < ammo.Length)
                    gunAmmo[i] = ammo[i];
            }
        }
        else
        {
            gunEquipped = equipped;
            gunLevels = levels;
            gunXp = xp;
            gunAmmo = ammo;
            hasGuns = true;
        }

        inRun = true;

        if (arrivingGuns == null || arrivingGuns == guns)
            return;

        ApplyGuns(arrivingGuns);
        arrivingGuns = null;
    }

    public static bool TakeContinuePosition(out Vector2 position)
    {
        position = continuePosition;
        if (!placeOnArrive)
            return false;

        placeOnArrive = false;
        return true;
    }

    public static bool IsTaken(string id)
    {
        return inRun && taken.Contains(id);
    }

    public static void MarkTaken(string id)
    {
        if (!string.IsNullOrEmpty(id))
            taken.Add(id);
    }

    public static bool HasWeapon(string gunName)
    {
        return !string.IsNullOrEmpty(gunName) && weapons.Contains(gunName);
    }

    // El cofre la entrega. Vale en esta partida al momento; el disquete la escribe en PlayerPrefs.
    public static void UnlockWeapon(string gunName)
    {
        if (string.IsNullOrEmpty(gunName) || !weapons.Add(gunName))
            return;

        WeaponUnlocked?.Invoke();
    }

    // La llave la entrega KeyItem. Vale en esta partida al momento; el disquete la escribe en PlayerPrefs.
    public static void GrantKey(string id)
    {
        if (string.IsNullOrEmpty(id) || !keys.Add(id))
            return;

        KeyGranted?.Invoke();
    }

    public static bool HoldsKey(string id)
    {
        return !string.IsNullOrEmpty(id) && keys.Contains(id);
    }

    // La puerta se queda con ella. El icono se apaga si no queda otra.
    public static void SpendKey(string id)
    {
        if (string.IsNullOrEmpty(id) || !keys.Remove(id))
            return;

        KeyGranted?.Invoke();
    }

    // Escena y ruta del objeto. Sirve para no volver a abrir el mismo cofre o cápsula.
    public static string WorldId(Component component)
    {
        string path = component.name;
        Transform parent = component.transform.parent;
        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }

        return SceneManager.GetActiveScene().name + ":" + path;
    }

    static void ApplyHealth(Player player)
    {
        if (!inRun || !hasBody || player == null)
            return;

        player.Restore(bodyHealth, bodyMax);
    }

    static bool ApplyGuns(GunController guns)
    {
        if (!hasGuns || guns == null)
            return false;

        return guns.ApplyProgress(gunEquipped, gunLevels, gunXp, gunAmmo);
    }

    static bool CanLoad(int slot, string scene)
    {
        return slot >= 0 && slot < Count && !string.IsNullOrEmpty(scene) && Application.CanStreamedLevelBeLoaded(scene);
    }

    static void Flush(int slot)
    {
        Player player = Player.instance;
        if (player == null)
            return;

        PlayerPrefs.SetInt(Key(slot, "used"), 1);
        PlayerPrefs.SetString(Key(slot, "scene"), SceneManager.GetActiveScene().name);
        Vector3 position = player.transform.position;
        PlayerPrefs.SetFloat(Key(slot, "x"), position.x);
        PlayerPrefs.SetFloat(Key(slot, "y"), position.y);
        PlayerPrefs.SetInt(Key(slot, "health"), hasBody ? bodyHealth : player.Health);
        PlayerPrefs.SetInt(Key(slot, "maxHealth"), hasBody ? bodyMax : player.maxHealth);

        if (hasGuns)
        {
            PlayerPrefs.SetInt(Key(slot, "gun"), gunEquipped);
            PlayerPrefs.SetString(Key(slot, "levels"), Join(gunLevels));
            PlayerPrefs.SetString(Key(slot, "xp"), Join(gunXp));
            PlayerPrefs.SetString(Key(slot, "ammo"), Join(gunAmmo));
        }

        PlayerPrefs.SetString(Key(slot, "taken"), JoinTaken());
        PlayerPrefs.SetString(Key(slot, "weapons"), JoinWeapons());
        PlayerPrefs.SetString(Key(slot, "keys"), JoinSet(keys));
        PlayerPrefs.SetInt(Key(slot, "key"), keys.Count > 0 ? 1 : 0);
        PlayerPrefs.SetString(Key(slot, "savedAt"), DateTime.Now.ToString("o", CultureInfo.InvariantCulture));
        PlayerPrefs.SetInt(Key(slot, "septima"), VisitedSeptima ? 1 : 0);
        PlayerPrefs.Save();
    }

    static void LoadGuns(int slot)
    {
        hasGuns = PlayerPrefs.HasKey(Key(slot, "levels"));
        if (!hasGuns)
            return;

        gunEquipped = PlayerPrefs.GetInt(Key(slot, "gun"), 0);
        gunLevels = ParseInts(PlayerPrefs.GetString(Key(slot, "levels"), ""));
        gunXp = ParseInts(PlayerPrefs.GetString(Key(slot, "xp"), ""));
        gunAmmo = ParseFloats(PlayerPrefs.GetString(Key(slot, "ammo"), ""));
        hasGuns = gunLevels != null && gunLevels.Length > 0;
    }

    static void LoadTaken(int slot)
    {
        taken.Clear();
        string text = PlayerPrefs.GetString(Key(slot, "taken"), "");
        if (string.IsNullOrEmpty(text))
            return;

        string[] ids = text.Split('\n');
        for (int i = 0; i < ids.Length; i++)
        {
            if (!string.IsNullOrEmpty(ids[i]))
                taken.Add(ids[i]);
        }
    }

    static void LoadWeapons(int slot)
    {
        ReadWeapons(slot, weapons);
    }

    static void LoadKeys(int slot)
    {
        keys.Clear();
        AddNames(keys, PlayerPrefs.GetString(Key(slot, "keys"), ""));
        // Un guardado de cuando solo había una llave, la de CuartaCueva.
        if (keys.Count == 0 && PlayerPrefs.GetInt(Key(slot, "key"), 0) == 1)
            keys.Add("CuartaCueva");
    }

    // La lista guardada, más el cofre que un archivo viejo ya abrió sin anotar el arma.
    static void ReadWeapons(int slot, HashSet<string> set)
    {
        set.Clear();
        AddNames(set, PlayerPrefs.GetString(Key(slot, "weapons"), ""));
        string takenText = PlayerPrefs.GetString(Key(slot, "taken"), "");
        if (TakenHas(takenText, "SegundaCueva:Cofre"))
            set.Add("Missile Launcher");
        if (TakenHas(takenText, "SextaCueva:Cofre"))
            set.Add("Fireball");
        if (TakenHas(takenText, "CuartaCueva:Cofre"))
            set.Add("Bubbler");
    }

    static bool TakenHas(string takenText, string id)
    {
        if (string.IsNullOrEmpty(takenText))
            return false;

        string[] ids = takenText.Split('\n');
        for (int i = 0; i < ids.Length; i++)
        {
            if (ids[i] == id)
                return true;
        }

        return false;
    }

    static string WeaponSummary(int slot)
    {
        HashSet<string> names = new HashSet<string>();
        ReadWeapons(slot, names);
        names.Add("Polar Star");
        return FormatWeapons(names);
    }

    static string FormatWeapons(HashSet<string> names)
    {
        string text = "";
        for (int i = 0; i < WeaponOrder.Length; i++)
        {
            if (names.Contains(WeaponOrder[i]))
                AppendWeapon(ref text, WeaponOrder[i]);
        }

        List<string> extras = new List<string>();
        foreach (string name in names)
        {
            if (Array.IndexOf(WeaponOrder, name) < 0)
                extras.Add(name);
        }

        extras.Sort(StringComparer.Ordinal);
        for (int i = 0; i < extras.Count; i++)
            AppendWeapon(ref text, extras[i]);
        return text;
    }

    static void AppendWeapon(ref string text, string name)
    {
        if (text.Length > 0)
            text += ", ";
        text += name;
    }

    static string FormatSavedAt(string raw)
    {
        if (string.IsNullOrEmpty(raw))
            return "";

        if (!DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime when))
            return "";

        return when.ToString("dd/MM/yy HH:mm", CultureInfo.InvariantCulture);
    }

    static void AddNames(HashSet<string> set, string text)
    {
        if (string.IsNullOrEmpty(text))
            return;

        string[] names = text.Split('\n');
        for (int i = 0; i < names.Length; i++)
        {
            if (!string.IsNullOrEmpty(names[i]))
                set.Add(names[i]);
        }
    }

    // El guardado viejo, de un solo hueco, pasa al archivo 1.
    static void MigrateLegacy()
    {
        if (PlayerPrefs.GetInt("file.migrated", 0) == 1)
            return;

        PlayerPrefs.SetInt("file.migrated", 1);
        if (PlayerPrefs.GetInt(Key(0, "used"), 0) != 1 && PlayerPrefs.HasKey("save.scene"))
        {
            string scene = PlayerPrefs.GetString("save.scene", "");
            if (!string.IsNullOrEmpty(scene))
            {
                PlayerPrefs.SetInt(Key(0, "used"), 1);
                PlayerPrefs.SetString(Key(0, "scene"), scene);
                PlayerPrefs.SetFloat(Key(0, "x"), PlayerPrefs.GetFloat("save.x"));
                PlayerPrefs.SetFloat(Key(0, "y"), PlayerPrefs.GetFloat("save.y"));
                PlayerPrefs.SetInt(Key(0, "health"), PlayerPrefs.GetInt("save.health"));
                PlayerPrefs.SetInt(Key(0, "maxHealth"), PlayerPrefs.GetInt("save.maxHealth", PlayerPrefs.GetInt("save.health", 1)));
            }
        }

        PlayerPrefs.Save();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSeptima()
    {
        VisitedSeptima = false;
        weapons.Clear();
        keys.Clear();
    }

    // La primera carga de SeptimaCueva deja la marca. Awake de esa escena ya corrió.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void WatchSeptima()
    {
        SceneManager.sceneLoaded -= NoteSeptima;
        SceneManager.sceneLoaded += NoteSeptima;
        NoteSeptima(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void NoteSeptima(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "SeptimaCueva")
            VisitedSeptima = true;
    }

    static string Key(int slot, string field)
    {
        return "file." + slot + "." + field;
    }

    static string Join(int[] values)
    {
        if (values == null || values.Length == 0)
            return "";

        string text = values[0].ToString(CultureInfo.InvariantCulture);
        for (int i = 1; i < values.Length; i++)
            text += "," + values[i].ToString(CultureInfo.InvariantCulture);
        return text;
    }

    static string Join(float[] values)
    {
        if (values == null || values.Length == 0)
            return "";

        string text = values[0].ToString(CultureInfo.InvariantCulture);
        for (int i = 1; i < values.Length; i++)
            text += "," + values[i].ToString(CultureInfo.InvariantCulture);
        return text;
    }

    static string JoinTaken()
    {
        return JoinSet(taken);
    }

    static string JoinWeapons()
    {
        return JoinSet(weapons);
    }

    static string JoinSet(HashSet<string> set)
    {
        if (set.Count == 0)
            return "";

        string text = "";
        foreach (string id in set)
        {
            if (text.Length > 0)
                text += "\n";
            text += id;
        }

        return text;
    }

    static int[] ParseInts(string text)
    {
        if (string.IsNullOrEmpty(text))
            return null;

        string[] parts = text.Split(',');
        int[] values = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
            int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out values[i]);
        return values;
    }

    static float[] ParseFloats(string text)
    {
        if (string.IsNullOrEmpty(text))
            return null;

        string[] parts = text.Split(',');
        float[] values = new float[parts.Length];
        for (int i = 0; i < parts.Length; i++)
            float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]);
        return values;
    }
}
