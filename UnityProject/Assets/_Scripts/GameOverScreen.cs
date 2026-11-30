using TMPro;
using UnityEngine;
//made with ai
public class GameOverScreen : MonoBehaviour
{
    public TMP_Text scoreLabel;
    public TMP_Text roundLabel;

    void Start()
    {
        if (scoreLabel != null) scoreLabel.text = "SCORE: " + GameResult.FinalScore;
        if (roundLabel != null) roundLabel.text = "ROUND REACHED: " + GameResult.Round;
    }
}