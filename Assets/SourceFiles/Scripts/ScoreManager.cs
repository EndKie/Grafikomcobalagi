using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ScoreManager : MonoBehaviour
{
    private const string HighScoreKey = "DigitDash_HighScore";

    [Header("UI")]
    [SerializeField] private Text scoreText;

    [Header("Poin Aktivitas")]
    [SerializeField] private int coinPoints = 50;
    [SerializeField] private int correctAnswerPoints = 3;
    [SerializeField] private int wrongAnswerPoints = 3;

    [Header("Bonus Checkpoint")]
    [SerializeField] private float fastestTime = 10f;
    [SerializeField] private float mediumTime = 15f;
    [SerializeField] private float slowTime = 20f;

    [SerializeField] private int fastestBonus = 500;
    [SerializeField] private int mediumBonus = 300;
    [SerializeField] private int slowBonus = 100;
    [SerializeField] private int lateBonus = 20;

    public int Score { get; private set; }
    public int TotalCoins { get; private set; }
    public int HighScore => PlayerPrefs.GetInt(HighScoreKey, 0);
    public bool IsNewHighScore { get; private set; }

    private float checkpointTimer;
    private bool runActive;

    private HashSet<int> claimedCheckpoints = new HashSet<int>();

    private void Start()
    {
        UpdateScoreUI();
    }

    private void Update()
    {
        if (runActive)
            checkpointTimer += Time.deltaTime;
    }

    public void StartRun()
    {
        Score = 0;
        TotalCoins = 0;
        checkpointTimer = 0f;
        IsNewHighScore = false;
        runActive = true;

        // Reset status bonus untuk permainan baru
        claimedCheckpoints.Clear();

        UpdateScoreUI();
    }

    public void AddCoin()
    {
        if (!runActive)
            return;

        TotalCoins++;
        AddPoints(coinPoints);
    }

    public void AddCorrectAnswer()
    {
        AddPoints(correctAnswerPoints);
    }

    public void AddWrongAnswer()
    {
        AddPoints(-wrongAnswerPoints);
    }

    public void RegisterCheckpoint(int checkpointID)
    {
        if (!runActive)
            return;

        // Jika bonus checkpoint sudah pernah diambil,
        // jangan berikan bonus lagi.
        if (!claimedCheckpoints.Add(checkpointID))
        {
            Debug.Log("Bonus checkpoint sudah pernah diklaim!");
            return;
        }

        int bonus;

        if (checkpointTimer <= fastestTime)
            bonus = fastestBonus;
        else if (checkpointTimer <= mediumTime)
            bonus = mediumBonus;
        else if (checkpointTimer <= slowTime)
            bonus = slowBonus;
        else
            bonus = lateBonus;

        AddPoints(bonus);

        // Reset timer hanya ketika bonus berhasil diklaim
        checkpointTimer = 0f;

        Debug.Log("Bonus checkpoint berhasil diklaim: " + bonus);
    }

    public void StopRun()
    {
        if (!runActive)
            return;

        runActive = false;

        IsNewHighScore = Score > HighScore;

        if (IsNewHighScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, Score);
            PlayerPrefs.Save();
        }
    }

    private void AddPoints(int amount)
    {
        if (!runActive)
            return;

        Score += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = Score.ToString();
    }
}
