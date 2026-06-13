using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score Settings")]
    public int currentScore = 0;
    public float currentHealth = 100f;
    public int currentDestroy = 0;

    [Header("UI Text")]
    public TMP_Text ScoreText;
    public TMP_Text PlayerHealthText;
    public TMP_Text EnemyDestroyedText;
    public TMP_Text CurrentItemText;

    [Header("UI Object")]
    public GameObject GameOverUI;
    public GameObject GameClearUI;
    public GameObject PlayerHealthBar;

    [Header("Pause UI")]
    public GameObject PauseUI;
    public string menuSceneName = "FINAL_Scene1";

    private bool isPaused = false;

    int NumOfEnemies;
    public bool isShowGameOverUI = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        NumOfEnemies = Object.FindObjectsByType<Actor_Enemy>(FindObjectsSortMode.None).Length;
    }

    void Start()
    {
        currentHealth = 100f;
        currentDestroy = 0;
        isPaused = false;
        Time.timeScale = 1f;

        if (ScoreText != null)
            ScoreText.text = "SCORE: " + currentScore.ToString("D4");

        if (PlayerHealthText != null)
            PlayerHealthText.text = "Player Health: " + currentHealth.ToString("F0");

        if (EnemyDestroyedText != null)
            EnemyDestroyedText.text = "Enemy Destroyed: " + currentDestroy.ToString("D2") + "/" + NumOfEnemies;

        UpdateCurrentItem("Empty");

        if (GameOverUI != null)
            GameOverUI.SetActive(false);

        if (GameClearUI != null)
            GameClearUI.SetActive(false);

        if (PauseUI != null)
            PauseUI.SetActive(false);

        ShowCursor(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    void OnEnable()
    {
        if (GameOverUI != null)
            GameOverUI.SetActive(false);

        if (GameClearUI != null)
            GameClearUI.SetActive(false);

        if (PauseUI != null)
            PauseUI.SetActive(false);
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        Debug.Log($"[ScoreManager] 점수 획득! 현재 점수: {currentScore}");

        if (ScoreText != null)
            ScoreText.text = "SCORE: " + currentScore.ToString("D4");
    }

    public void AddPlayerHealth(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, 100f);

        Debug.Log($"[ScoreManager] Player Health: {currentHealth}");

        if (PlayerHealthText != null)
            PlayerHealthText.text = "Player Health: " + currentHealth.ToString("F0");

        UpdatePlayerHealthBar();
    }

    public void AddDestroyCount()
    {
        currentDestroy++;

        Debug.Log($"[ScoreManager] Enemy Destroyed: {currentDestroy}");

        if (EnemyDestroyedText != null)
            EnemyDestroyedText.text =
                "Enemy Destroyed: "
                + currentDestroy.ToString("D2")
                + "/" + NumOfEnemies;

        if (currentDestroy >= NumOfEnemies)
        {
            ShowGameClearMenu(true);

            Invoke(nameof(LoadFinalScene), 3f);
        }
    }

    public void UpdateCurrentItem(string itemName)
    {
        if (CurrentItemText != null)
        {
            CurrentItemText.text = "Current Item : " + itemName;
        }
    }

    public void PauseGame()
    {
        isPaused = true;

        if (PauseUI != null)
            PauseUI.SetActive(true);

        Time.timeScale = 0f;

        ShowCursor(true);
    }

    public void ResumeGame()
    {
        isPaused = false;

        if (PauseUI != null)
            PauseUI.SetActive(false);

        Time.timeScale = 1f;

        ShowCursor(false);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    public void ShowGameOverMenu(bool isShow)
    {
        ShowCursor(isShow);

        if (GameOverUI != null)
            GameOverUI.SetActive(isShow);
    }

    public void ShowGameClearMenu(bool isShow)
    {
        ShowCursor(isShow);

        if (GameClearUI != null)
            GameClearUI.SetActive(isShow);

        if (PlayerManager.Instance != null)
            PlayerManager.Instance.CurrentInteractionState = PlayerInteractionState.Idle;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif

        if (PlayerHealthBar != null)
            PlayerHealthBar.GetComponent<Slider>().value = 0f;

        ShowGameOverMenu(false);
    }

    public void Continue()
    {
        currentHealth = 100;
        UpdatePlayerHealthBar();

        if (PlayerManager.Instance != null)
        {
            PlayerHealth playerHealth = PlayerManager.Instance.GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.Reset();
        }

        AddPlayerHealth(0);
        ShowGameOverMenu(false);
    }

    public void PlayAgain(string sceneName)
    {
        Time.timeScale = 1f;

        currentScore = 0;
        currentHealth = 100f;
        currentDestroy = 0;

        PlayerHealth.ResetDeathCount();

        ShowGameOverMenu(false);

        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }

    void ShowCursor(bool isShow)
    {
        Cursor.visible = isShow;

        if (isShow)
            Cursor.lockState = CursorLockMode.None;
        else
            Cursor.lockState = CursorLockMode.Locked;
    }

    void UpdatePlayerHealthBar()
    {
        Debug.Log($"UpdatePlayerHealthBar: {currentHealth}");

        if (PlayerHealthBar == null) return;

        Slider slider = PlayerHealthBar.GetComponent<Slider>();
        if (slider != null)
            slider.value = currentHealth / 100f;

        Transform fillArea = PlayerHealthBar.transform.Find("Fill Area");
        if (fillArea != null)
            fillArea.gameObject.SetActive(currentHealth > 0);
    }
    void LoadFinalScene()
    {
        Time.timeScale = 1f;

        if (GameClearUI != null)
            GameClearUI.SetActive(false);

        SceneManager.LoadScene("FINAL_Scene3");
    }
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}