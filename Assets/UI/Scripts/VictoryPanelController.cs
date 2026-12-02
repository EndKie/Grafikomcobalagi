
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryPanelController : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject victoryPanel;

    [Header("Result Text")]
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text totalScoreText;

    [Header("High Score")]
    [SerializeField] private GameObject highScoreBadge;

    [Header("Score System")]
    [SerializeField] private ScoreManager scoreManager;

    [Header("Timer")]
    [SerializeField] private SpeedrunTimer speedrunTimer;

    [Header("Victory Audio")]
    [SerializeField] private AudioSource gameplayBGM;
    [SerializeField] private AudioSource victoryBGM;

    private bool hasWon = false;

    private void Start()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    public void ShowVictory()
    {
        if (victoryPanel == null || hasWon)
            return;

        hasWon = true;

        // Hentikan musik gameplay
        if (gameplayBGM != null)
            gameplayBGM.Stop();

        // Mainkan musik Victory
        if (victoryBGM != null)
            victoryBGM.Play();

        victoryPanel.SetActive(true);

        if (scoreManager != null)
        {
            if (coinText != null)
                coinText.text = "KOIN: " + scoreManager.TotalCoins;

            if (totalScoreText != null)
                totalScoreText.text = "TOTAL SCORE: " + scoreManager.Score;

            if (highScoreBadge != null)
                highScoreBadge.SetActive(scoreManager.IsNewHighScore);
        }

        if (timeText != null && speedrunTimer != null)
            timeText.text = "WAKTU: " + speedrunTimer.GetElapsedTimeText();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
