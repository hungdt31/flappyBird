using UnityEngine;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;

    [ContextMenu("Increment Score")]
    public void IncrementScore(int amount = 1)
    {
        playerScore += amount;
        RenderScore();
    }
    public void RenderScore()
    {
        scoreText.text = playerScore.ToString();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RenderScore();
    }
}
