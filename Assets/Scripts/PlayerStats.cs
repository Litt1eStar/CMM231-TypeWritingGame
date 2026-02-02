using System;
using System.Collections;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    public event Action<int, int> OnHealthChanged;
    public event Action OnPlayerDied;

    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.15f;

    private Color originalColor;
    private bool isInvincible = false;


    private void Awake()
    {
        Instance = this;
        currentHealth = maxHealth;

        if (sr == null)
            sr = GetComponent<SpriteRenderer>();

        originalColor = sr.color;

        UIManager.Instance?.InitHearts(maxHealth);
        UIManager.Instance?.UpdateHearts(currentHealth);
    }


    public void TakeDamage(int amount)
    {
        if (isInvincible) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Player HP: " + currentHealth);

        StartCoroutine(DamageFlash());
        UIManager.Instance?.UpdateHearts(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }

    }

    private IEnumerator DamageFlash()
    {
        isInvincible = true;

        float timer = 0f;

        while (timer < flashDuration)
        {
            sr.color = flashColor;
            yield return new WaitForSeconds(0.05f);

            sr.color = originalColor;
            yield return new WaitForSeconds(0.05f);

            timer += 0.1f;
        }

        isInvincible = false;
    }


    private void Die()
    {
        Debug.Log("Player died!");
        OnPlayerDied?.Invoke();
        SceneLoader.Instance?.LoadScene("LosingScene");
    }

}
