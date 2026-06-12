using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy Health Options")]
    public float maxHealth = 20f;
    private float currentHealth;

    [Header("Score Reward")]
    public int scoreReward = 100;

    [Header("Health Bar")]
    public Slider healthBar;
    public GameObject healthBarCanvas;
    public float hideDelay = 3f;

    private bool isDead = false;
    private float hideTimer = 0f;

    void Awake()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.minValue = 0f;
            healthBar.maxValue = 1f;
            healthBar.value = 1f;
        }

        if (healthBarCanvas != null)
        {
            healthBarCanvas.SetActive(false);
        }
    }

    void Update()
    {
        if (healthBarCanvas != null && healthBarCanvas.activeSelf)
        {
            hideTimer -= Time.deltaTime;

            if (hideTimer <= 0f)
            {
                healthBarCanvas.SetActive(false);
            }
        }
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);



        Debug.Log($"[{gameObject.name}] 데미지 입음! 남은 체력: {currentHealth}/{maxHealth}");

        ShowHealthBar();

        if (healthBar != null)
        {
            healthBar.value = currentHealth / maxHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void ShowHealthBar()
    {
        if (healthBarCanvas != null)
        {
            healthBarCanvas.SetActive(true);
            hideTimer = hideDelay;
        }
    }

    private void Die()
    {
        isDead = true;

        Debug.Log($"[{gameObject.name}] 처치 완료! 점수 +{scoreReward}");

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(scoreReward);
            ScoreManager.Instance.AddDestroyCount();
        }

        Destroy(gameObject);
    }
}