using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;

    public UnityEvent onDeath;

    private void Start()
    {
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
