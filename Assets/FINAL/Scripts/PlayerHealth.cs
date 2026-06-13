using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player Health Options")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Death Settings")]
    public int maxDeathCount = 2;
    public string finalSceneName = "FinalScene";

    private static int deathCount = 0;
    private bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;
        Time.timeScale = 1f;
    }

    void Start()
    {
        SyncHealthToUI();
    }

    void OnEnable()
    {
        Time.timeScale = 1f;
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log($"[Player] 피격! 남은 체력: {currentHealth}/{maxHealth}");

        SyncHealthToUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float healAmount)
    {
        if (isDead) return;

        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log($"[Player] 회복! 현재 체력: {currentHealth}/{maxHealth}");

        SyncHealthToUI();
    }

    private void SyncHealthToUI()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.currentHealth = currentHealth;
            ScoreManager.Instance.AddPlayerHealth(0);
        }
    }

    private void Die()
    {
        isDead = true;

        deathCount++;

        Debug.Log("玩家死亡次数: " + deathCount);

        // 第二次死亡直接跳转最终场景
        if (deathCount >= maxDeathCount)
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(finalSceneName);

            return;
        }

        // 第一次死亡显示GameOver菜单
        Time.timeScale = 0f;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ShowGameOverMenu(true);
        }
    }

    public void Reset()
    {
        currentHealth = maxHealth;

        isDead = false;

        Time.timeScale = 1f;

        SyncHealthToUI();

        Debug.Log("玩家已复活");
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetDeathCount()
    {
        return deathCount;
    }

    public static void ResetDeathCount()
    {
        deathCount = 0;
    }
}