using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth;

    public bool IsDead { get; private set; }

    // Optional hooks for later (UI, camera shake, sounds, etc.)
    public event Action<float> OnDamageTaken;
    public event Action OnDeath;

    public RectTransform healthBarRect;
    float initialWidth;
    void Awake()
    {
        currentHealth = maxHealth;

        if (healthBarRect != null)
        {
            initialWidth = healthBarRect.sizeDelta.x;
        }


        OnDeath += () =>
        {
            Debug.Log("You are dead");
            SceneManager.LoadScene("Game Menu");
        };
    }

    private void Update()
    {
        Debug.Log(currentHealth);
    }
    public void TakeDamage(float amount)
    {
        if (IsDead)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0f);

        UpdateHealthBar();

        OnDamageTaken?.Invoke(amount);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        if (healthBarRect != null)
        {
            float healthPercent = currentHealth / maxHealth;
            float newWidth = initialWidth * healthPercent;
            healthBarRect.sizeDelta = new Vector2(newWidth, healthBarRect.sizeDelta.y);
        }
    }
    void Die()
    {
        IsDead = true;
        OnDeath?.Invoke();

        Debug.Log("Player died");
        // NO movement logic here on purpose
    }
}