using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public int scoreGoal = 10;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start() { UpdateUI(); }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
        if (score >= scoreGoal) Win();
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = $"Score: {score}";
    }

    void Win()
    {
        Debug.Log("You Win!");
    }
}
