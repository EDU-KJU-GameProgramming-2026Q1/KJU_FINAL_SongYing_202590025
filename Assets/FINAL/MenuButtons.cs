using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    // 重新开始
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("FINAL_Scene2");
    }

    // 返回主菜单
    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("FINAL_Scene1");
    }

    // 退出游戏
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}