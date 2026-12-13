
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject levelPanel;
    [SerializeField] private GameObject settingsPanel;

    private void Start()
    {
        Time.timeScale = 1f;

        if (levelPanel != null)
            levelPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // Choi game
    public void PlayGame()
    {
        SceneManager.LoadScene("Level1");
    }

    // Chon man choi
    public void OpenLevelPanel()
    {
        if (levelPanel != null)
            levelPanel.SetActive(true);
    }

    public void CloseLevelPanel()
    {
        if (levelPanel != null)
            levelPanel.SetActive(false);
    }

    // Cai dat
    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // Chuyen man choi
    public void LoadLevel(string levelName)
    {
        SceneManager.LoadScene(levelName);
    }

    // Thoat game
    public void QuitGame()
    {
        Debug.Log("Da thoat game");
        Application.Quit();
    }
}
