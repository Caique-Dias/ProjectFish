using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public string currentTargetFish;
    public TextMeshProUGUI targetFishText;
    public string[ ] fishes;
    public TextMeshProUGUI timerText;
    public float timeLeft = 60f;
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public int winScore = 5;
    public GameObject winPanel;

    void Start()
    {
        Time.timeScale = 1;
        ChooseRandomFish();
    }

    private void Update()
    {
        timeLeft -= Time.deltaTime;
        timerText.text = "Tempo: " + Mathf.Ceil(timeLeft);

        if (timeLeft < 0)
        {
            timeLeft = 0;
            Debug.Log("Fim de jogo");
        } 
    
    }


    public void ChooseRandomFish()
    {
        int randomIndex = Random.Range(0, fishes.Length);
        currentTargetFish = fishes[randomIndex];
        targetFishText.text = "Peixe: " + currentTargetFish;
    }

    public void AddScore()
    {
        score++;
        scoreText.text = "Pontos: " + score;
        if (score >= winScore)
        {
            winPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }
}
