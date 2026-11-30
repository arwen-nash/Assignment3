using UnityEngine;
using UnityEngine.SceneManagement;
//made with ai
public class GameOverLoader : MonoBehaviour
{
    public string gameOverScene = "GameOver";
    public float delaySeconds = 0f;

    void OnEnable() => GameManager.GameOver += OnGameOver;
    void OnDisable() => GameManager.GameOver -= OnGameOver;

    void OnGameOver()
    {
        if (ScoreManager.Instance != null) GameResult.FinalScore = ScoreManager.Instance.Score;
        GameResult.Round = GameManager.Instance != null ? GameManager.Instance.Round : 1;
        Debug.Log($"[GameOver] saving score {GameResult.FinalScore}, round {GameResult.Round}");

        if (delaySeconds <= 0f) SceneManager.LoadScene(gameOverScene);
        else Invoke(nameof(LoadGameOver), delaySeconds);
    }

    void LoadGameOver() => SceneManager.LoadScene(gameOverScene);
}