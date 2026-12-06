
using TMPro;
using UnityEngine;

public class SpeedrunTimer : MonoBehaviour
{
    private const int MaxRecords = 3;
    [SerializeField] private Transform finalIsland;
    private Transform finalIslandVisual;

    [Header("Leaderboard")]
    [SerializeField] private TMP_Text bestRecordText;
    [SerializeField] private TMP_Text previousRecord1Text;
    [SerializeField] private TMP_Text previousRecord2Text;

    [Header("Score System")]
    [SerializeField] private ScoreManager scoreManager;

    [Header("Victory Panel")]
    [SerializeField] private VictoryPanelController victoryPanelController;

    private float elapsedTime;
    private bool finished;
    private bool stopped;

    public string GetElapsedTimeText()
    {
        return FormatTime(elapsedTime);
    }

    public float ElapsedTime => elapsedTime;

    private void Start()
    {
    #if UNITY_EDITOR
        Debug.Assert(FormatTime(65.43f) == "01:05.43");
        Debug.Assert(FormatTime(59.999f) == "01:00.00");
    #endif

        if (finalIsland != null)
            finalIslandVisual = finalIsland.Find("Low_Poly_Island_Visual");

        if (scoreManager == null)
            scoreManager = FindFirstObjectByType<ScoreManager>();

        if (scoreManager != null)
            scoreManager.StartRun();

        UpdateBoard();
    }

    private void Update()
    {
        if (finished || stopped)
            return;

        elapsedTime += Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (finished || stopped)
            return;

        if (!other.CompareTag("Checkpoint"))
            return;

        if (scoreManager != null)
            scoreManager.RegisterCheckpoint(other.GetInstanceID());
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (finished || stopped || finalIsland == null || hit.moveDirection.y >= 0f || hit.normal.y < 0.5f)
            return;

        if (hit.transform != finalIsland && (finalIslandVisual == null || !hit.transform.IsChildOf(finalIslandVisual)))
            return;

        if (scoreManager != null)
            scoreManager.RegisterCheckpoint(finalIsland.GetInstanceID());

        Finish();
    }

    private void Finish()
    {
        finished = true;

        if (scoreManager != null)
            scoreManager.StopRun();

        SaveRecord();

        if (!PlayerPrefs.HasKey("BestSpeedrunTime") ||
            elapsedTime < PlayerPrefs.GetFloat("BestSpeedrunTime"))
        {
            PlayerPrefs.SetFloat("BestSpeedrunTime", elapsedTime);
        }

        PlayerPrefs.Save();
        UpdateBoard();

        if (victoryPanelController != null)
            victoryPanelController.ShowVictory();
    }

    public void StopTimer()
    {
        if (finished || stopped)
            return;

        stopped = true;

        if (scoreManager != null)
            scoreManager.StopRun();

        UpdateBoard();
    }

    private void SaveRecord()
    {
        int finalScore = scoreManager != null ? scoreManager.Score : 0;

        for (int i = 0; i < MaxRecords; i++)
        {
            string timeKey = "Leaderboard_Time_" + i;
            string scoreKey = "Leaderboard_Score_" + i;

            bool slotEmpty = !PlayerPrefs.HasKey(timeKey);

            if (slotEmpty || elapsedTime < PlayerPrefs.GetFloat(timeKey))
            {
                for (int j = MaxRecords - 1; j > i; j--)
                {
                    string oldTimeKey = "Leaderboard_Time_" + (j - 1);
                    string oldScoreKey = "Leaderboard_Score_" + (j - 1);
                    string newTimeKey = "Leaderboard_Time_" + j;
                    string newScoreKey = "Leaderboard_Score_" + j;

                    if (PlayerPrefs.HasKey(oldTimeKey))
                    {
                        PlayerPrefs.SetFloat(
                            newTimeKey,
                            PlayerPrefs.GetFloat(oldTimeKey)
                        );

                        PlayerPrefs.SetInt(
                            newScoreKey,
                            PlayerPrefs.GetInt(oldScoreKey, 0)
                        );
                    }
                    else
                    {
                        PlayerPrefs.DeleteKey(newTimeKey);
                        PlayerPrefs.DeleteKey(newScoreKey);
                    }
                }

                PlayerPrefs.SetFloat(timeKey, elapsedTime);
                PlayerPrefs.SetInt(scoreKey, finalScore);
                PlayerPrefs.Save();
                return;
            }
        }
    }

    private void UpdateBoard()
    {
        UpdateRecordText(bestRecordText, 0, true);
        UpdateRecordText(previousRecord1Text, 1, false);
        UpdateRecordText(previousRecord2Text, 2, false);
    }

    private void UpdateRecordText(TMP_Text target, int index, bool isBest)
    {
        if (target == null)
            return;

        string timeKey = "Leaderboard_Time_" + index;
        string scoreKey = "Leaderboard_Score_" + index;

        bool hasRecord = PlayerPrefs.HasKey(timeKey);

        target.gameObject.SetActive(isBest || hasRecord);

        if (!hasRecord)
        {
            target.text =
                "<b>LEADERBOARD</b>\n\nBEST RECORD\nWAKTU: --:--.--\nSCORE: ----";
            return;
        }

        string time = FormatTime(PlayerPrefs.GetFloat(timeKey));
        int score = PlayerPrefs.GetInt(scoreKey, 0);

        target.text = isBest
            ? $"<b>LEADERBOARD</b>\n\nBEST RECORD\nWAKTU: {time}\nSCORE: {score}"
            : $"#{index + 1}  {time}\n     SCORE: {score}";
    }

    internal static string FormatTime(float seconds)
    {
        int hundredths = Mathf.RoundToInt(Mathf.Max(0f, seconds) * 100f);
        int minutes = hundredths / 6000;
        int secondsPart = hundredths / 100 % 60;

        return $"{minutes:00}:{secondsPart:00}.{hundredths % 100:00}";
    }
}
