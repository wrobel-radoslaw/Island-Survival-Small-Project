using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    // Statyczny dostęp, żebyś mógł z każdego miejsca napisać PlayerStats.instance...
    public static PlayerStats instance;

    [Header("Health Settings")]
    public int health = 50;
    public int maxHealth = 100;

    private void Awake()
    {
        // Ustawiamy instancję przy starcie gry
        instance = this;
    }

    // Uniwersalna funkcja do leczenia (i zadawania obrażeń, jeśli dasz ujemną liczbę)
    public void ChangeHealth(int amount)
    {
        health += amount;
        
        // Pilnujemy, żeby nie wyjść poza zakres 0 - maxHealth
        health = Mathf.Clamp(health, 0, maxHealth);
        
        Debug.Log("Aktualne zdrowie: " + health);

        if (health <= 0)
        {
            Debug.Log("Gracz nie żyje!");
            // Tu później dopiszemy logikę śmierci
        }
    }
}