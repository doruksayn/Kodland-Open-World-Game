using UnityEngine;
using UnityEngine.UI;

public class healthBar : MonoBehaviour
{
    public Enemy enemy;
    public Image healthFill;

    void Update()
    {
        if (enemy != null && healthFill != null)
        {
            float ratio = (float)enemy.health / enemy.maxHealth;
            healthFill.fillAmount = Mathf.Clamp01(ratio);
        }
    }
}
