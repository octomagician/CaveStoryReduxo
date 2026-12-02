using UnityEngine;

public class Entity : MonoBehaviour {

    public int maxHealth = 5;
    private int health; // Vida actual

    public int Health { get { return health; } }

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
    }

    protected virtual void Die()
    {
        Debug.Log(name + " died!");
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
    }

    private void ModHealth(int m)
    {
        health += m;
        CapHealth(); // Después de cambiar la vida, la ajusta
    }
}