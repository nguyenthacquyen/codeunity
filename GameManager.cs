
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game state")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private int score;
    [SerializeField] private int lives;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text livesText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;

    [Header("Audio")]
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;
    [SerializeField] private AudioSource backgroundMusic;

    private AudioSource audioSource;
    private bool isGameEnded = false;

    public int Score => score;
    public int Lives => lives;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        audioSource = GetComponent<AudioSource>();

        lives = startingLives;
        isGameEnded = false;

        Time.timeScale = 1f;

        RefreshUI();

        if (gameOverPanel)
            gameOverPanel.SetActive(false);

        if (winPanel)
            winPanel.SetActive(false);
    }

    public void AddScore(int amount)
    {
        if (isGameEnded) return;

        score += Mathf.Max(0, amount);
        RefreshUI();
    }

    public void LoseLife()
    {
        if (isGameEnded) return;

        lives = Mathf.Max(0, lives - 1);

        RefreshUI();

        if (lives <= 0)
            GameOver();
    }

    public void WinLevel()
    {
        if (isGameEnded) return;

        isGameEnded = true;

        // Dung nhac nen
        if (backgroundMusic != null)
            backgroundMusic.Stop();

        // Phat am thanh chien thang
        if (audioSource != null && winSound != null)
            audioSource.PlayOneShot(winSound);

        // Hien thi bang chien thang
        if (winPanel)
            winPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    private void GameOver()
    {
        if (isGameEnded) return;

        isGameEnded = true;

        // Dung nhac nen
        if (backgroundMusic != null)
            backgroundMusic.Stop();

        // Phat am thanh thua cuoc
        if (audioSource != null && loseSound != null)
            audioSource.PlayOneShot(loseSound);

        // Hien thi bang thua cuoc
        if (gameOverPanel)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    private void RefreshUI()
    {
        if (scoreText)
            scoreText.text = "Điểm: " + score;

        if (livesText)
            livesText.text = "Mạng: " + lives;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
