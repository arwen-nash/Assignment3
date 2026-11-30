using UnityEngine;
using TMPro;
//made with ai
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public TMP_Text scoreLabel;
    public string prefix = "SCORE: ";
    public int Score { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
            Debug.LogWarning($"[Score] A second ScoreManager was found on '{name}'. Remove the extra Score Manager component.", this);
        Instance = this;
        GameResult.FinalScore = 0;   // a new game starts at 0
        Refresh();
    }

    public void Add(int points)
    {
        Score += points;
        GameResult.FinalScore = Score;   // saved immediately, so the game over screen always has it
        Debug.Log($"[Score] +{points} = {Score}");
        Refresh();
    }

    void Refresh()
    {
        if (scoreLabel != null) scoreLabel.text = prefix + Score;
        else Debug.LogWarning($"[Score] Score Label is empty on '{name}'", this);
    }
}