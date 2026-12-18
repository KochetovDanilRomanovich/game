using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI scoreText;
    private int score;

    void Awake()
    {
        Instance = this;
        if (scoreText == null)
            scoreText = FindFirstObjectByType<TextMeshProUGUI>();
    }

    public void AddScore(int amount)
    {
        score += amount;
        if (scoreText != null)
            scoreText.text = "Score: " + score;
        else
            Debug.Log("ScoreManager: scoreText не назначен!");
    }
}