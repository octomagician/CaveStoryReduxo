using UnityEngine;
using UnityEngine.SceneManagement;

public class Entity : MonoBehaviour {

    public int maxHealth = 6;
    private int health; // Vida actual

    public int Health { get { return health; } }
    public event System.Action OnHealthChanged;

    protected virtual void Awake()
    {
        health = maxHealth;
    }

    public void AddHealth(int m) { ModHealth(m); } // Curar

    public void SubtractHealth(int m) { ModHealth(-m); } // Recibir daño

    // La cápsula sube el tope y también la vida actual, en la misma cantidad.
    public void IncreaseMaxHealth(int amount)
    {
        if (amount <= 0)
            return;

        maxHealth += amount;
        health += amount;
        CapHealth();
    }

    // La computadora del corazón deja la vida actual en el máximo.
    public void RefillHealth()
    {
        health = maxHealth;
        OnHealthChanged?.Invoke();
    }

    // Al continuar, la vida guardada reemplaza la del prefab.
    public void Restore(int current, int maximum)
    {
        maxHealth = Mathf.Max(1, maximum);
        health = Mathf.Clamp(current, 1, maxHealth);
        OnHealthChanged?.Invoke();
    }

    protected virtual void Die()
    {
        Debug.Log(name + " died!");
        //descomentar una vez empecemos a moverle a la vida
        //SceneManager.LoadScene(1);
    }

    private void CapHealth()
    {
        if(health <= 0)
        {
            Die();
        } else if(health > maxHealth)
        {
            health = maxHealth;
        }

        OnHealthChanged?.Invoke();
    }

    private void ModHealth(int m)
    {
        health += m;
        CapHealth(); // Después de cambiar la vida, la ajusta
    }
}