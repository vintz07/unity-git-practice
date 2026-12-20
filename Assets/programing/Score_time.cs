

using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance { get; private set; }

    public TextMeshProUGUI scoreText;

    private float elapsedTime = 0f;
    private int timeScore = 0;
    private int bonusScore = 0;
    private int score = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        score = 0;
        timeScore = 0;
        bonusScore = 0;
        elapsedTime = 0f;

        if (scoreText != null)
            scoreText.text = "SCORE: 0";
    }

    public void AddScore(int amount)
    {
        if (amount <= 0)
            return;

        bonusScore += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        int totalScore = timeScore + bonusScore;

        if (totalScore != score)
        {
            score = totalScore;

            if (scoreText != null)
                scoreText.text = "SCORE: " + score;
        }
    }

    void Update()
    {
        elapsedTime += Time.unscaledDeltaTime;

        // 0.2초마다 1점씩 증가
        int newTimeScore = Mathf.FloorToInt(elapsedTime / 0.2f);

        if (newTimeScore != timeScore)
        {
            timeScore = newTimeScore;
            UpdateScoreUI();
        }
    }
}
