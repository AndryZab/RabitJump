using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class RecordsManager : MonoBehaviour
{
    [SerializeField] private GameObject recordPrefab;
    [SerializeField] private Transform recordParent;

    private void Start()
    {
        LoadRecords();
    }
    public void LoadRecords()
    {
        int i = 1;
        while (true)
        {
            string scoreKey = "Score" + i;
            string dateKey = "Date" + i;

            if (!PlayerPrefs.HasKey(scoreKey) || !PlayerPrefs.HasKey(dateKey))
                break;

            int score = LoadData.Instance.LoadInt(scoreKey, -1);
            string date = LoadData.Instance.LoadString(dateKey, "");

            if (score <= 0 || string.IsNullOrEmpty(date))
                break;

            SpawnRecord(date, score);
            i++;
        }
    }
 
    private void SpawnRecord(string date, int score)
    {
        GameObject recordObj = Instantiate(recordPrefab, recordParent);
        RecordItem recordItem = recordObj.GetComponent<RecordItem>();

        recordItem.SetTextDate(date);
        recordItem.SetTextScore(score.ToString());
    }
}