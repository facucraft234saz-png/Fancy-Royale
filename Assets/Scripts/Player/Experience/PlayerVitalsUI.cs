
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerVitalsUI : MonoBehaviour
{
    [Header("PLAYER")]
    [SerializeField] private PlayerStats playerStats;

    [Header("HEALTH UI")]
    [SerializeField] private Image healthFill;
    [SerializeField] private TMP_Text healthText;

    [Header("SHIELD UI")]
    [SerializeField] private Image shieldFill;
    [SerializeField] private TMP_Text shieldText;

    private void OnEnable()
    {
        if (playerStats != null)
        {
            playerStats.OnVitalsChanged += UpdateVitalsUI;
            UpdateVitalsUI();
        }
    }

    private void OnDisable()
    {
        if (playerStats != null)
        {
            playerStats.OnVitalsChanged -= UpdateVitalsUI;
        }
    }

    public void UpdateVitalsUI()
    {
        if (playerStats == null)
            return;

        // VIDA
        int currentHealth = playerStats.CurrentHealth;
        int maxHealth = playerStats.MaxHealth;

        if (healthFill != null)
        {
            healthFill.fillAmount = maxHealth > 0
                ? (float)currentHealth / maxHealth
                : 0f;
        }

        if (healthText != null)
        {
            healthText.text =
                "VIDA " + currentHealth + " / " + maxHealth;
        }

        // ESCUDO
        int currentShield = playerStats.CurrentShield;
        int maxShield = playerStats.MaxShield;

        if (shieldFill != null)
        {
            shieldFill.fillAmount = maxShield > 0
                ? (float)currentShield / maxShield
                : 0f;
        }

        if (shieldText != null)
        {
            shieldText.text =
                "ESCUDO " + currentShield + " / " + maxShield;
        }
    }
}
