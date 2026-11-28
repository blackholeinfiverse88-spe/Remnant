
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    [Header("Health UI")]
    public GameObject healthBarRoot;
    public Slider healthSlider;
    public TMP_Text healthValueText;

    [Header("Death")]
    public GameObject deathPanel;
    public UnityEvent onPlayerDeath;

    private bool isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;

        if (healthSlider != null)
        {
            healthSlider.minValue = 0;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (healthValueText != null)
            healthValueText.text = currentHealth + " / " + maxHealth;

        if (healthBarRoot != null)
            healthBarRoot.SetActive(false);

        if (deathPanel != null)
            deathPanel.SetActive(false);
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        if (healthBarRoot != null)
            healthBarRoot.SetActive(true);

        currentHealth = Mathf.Clamp(
            currentHealth - damage, 0f, maxHealth);

        UpdateHealthUI();

        Debug.Log("PLAYER HIT! Health: " + currentHealth);

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Clamp(
            currentHealth + amount, 0f, maxHealth);

        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthSlider != null)
            healthSlider.value = currentHealth;

        if (healthValueText != null)
        {
            healthValueText.text =
                Mathf.CeilToInt(currentHealth) + " / " +
                Mathf.CeilToInt(maxHealth);
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("PLAYER DIED!");

        if (deathPanel != null)
            deathPanel.SetActive(true);

        onPlayerDeath?.Invoke();
    }

    public bool IsDead()
    {
        return isDead;
    }

    public void ResetHealth()
    {
        isDead = false;
        currentHealth = maxHealth;

        UpdateHealthUI();

        if (healthBarRoot != null)
            healthBarRoot.SetActive(false);

        if (deathPanel != null)
            deathPanel.SetActive(false);
    }
}
