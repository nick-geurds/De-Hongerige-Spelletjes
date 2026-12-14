using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour, ICharacterSetup
{
    private float maxHealth;
    private float currentHealth;

    public UnityEvent onDeath;

    public void Setup(CharacterStats stats)
    {
        maxHealth = stats.maxHealth;
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if(currentHealth <= 0)
        {
            onDeath?.Invoke();
        }
    }

    public void AddHealing(float amount)
    {
        currentHealth = Mathf.Min(currentHealth += amount, amount);
    }
}
