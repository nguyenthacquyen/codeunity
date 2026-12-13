
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;

    private bool isPaused = false;

    private void Start()
    {
        isPaused = false;
        pausePanel.SetActive(false);
    }

    private void Update()
    {
        // Khong tam dung khi da thang hoac thua
        if (winPanel != null && winPanel.activeSelf)
            return;

        if (gameOverPanel != null && gameOverPanel.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void RestartGame()
    {
        ResumeGame();
        GameManager.Instance.RestartLevel();
    }

    public void BackToMenu()
    {
        ResumeGame();
        GameManager.Instance.LoadScene("MainMenu");
    }

    private void OnDestroy()
    {
        AudioListener.pause = false;
    }
}
