using UnityEngine;
using TMPro;
using System;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private TextMeshProUGUI scoreTextMainScreen;
    [SerializeField] private TextMeshProUGUI scoreTextGameOver;

    private int score;

    private void OnEnable()
    {
        EventManager.OnRabbitPlayerDead += SaveNewRecordHandler;
    }

    private void OnDisable()
    {
        EventManager.OnRabbitPlayerDead -= SaveNewRecordHandler;
    }

    private void Update()
    {
        if (playerTransform == null) return;

        int currentY = Mathf.FloorToInt(playerTransform.position.y);

        if (currentY > score)
        {
            score = currentY;
            UpdateScoreText();
        }
    }

    private void UpdateScoreText()
    {
        scoreTextMainScreen.text = "SCORE: " + score.ToString();
        scoreTextGameOver.text = "SCORE: " + score.ToString();

    }

    private void SaveNewRecordHandler(object sender, EventArgs e)
    {
        SaveNewRecord(score);
    }

    private void SaveNewRecord(int newScore)
    {
        if (newScore <= 0) return;

        int i = 1;
        while (LoadData.Instance.LoadInt("Score" + i, -1) > 0)
        {
            i++;
        }

        string dateNow = System.DateTime.Now.ToString("yyyy.dd.MM");

        SaveData.Instance.SaveInt("Score" + i, newScore);
        SaveData.Instance.SaveString("Date" + i, dateNow);
    }
}