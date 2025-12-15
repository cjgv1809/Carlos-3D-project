using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private Image healthStats;
    [SerializeField] private Image staminaStats;

    public void DisplayHealthStats(float healthValue)
    {
        if (healthStats != null)
            healthStats.fillAmount = Mathf.Clamp01(healthValue / 100f);
    }

    public void DisplayStaminaStats(float staminaValue)
    {
        if (staminaStats != null)
            staminaStats.fillAmount = Mathf.Clamp01(staminaValue / 100f);
    }
}
