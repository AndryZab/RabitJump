using TMPro;
using UnityEngine;

public class RecordItem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textDate;
    [SerializeField] private TextMeshProUGUI textScore;

    public void SetTextDate(string value)
    {
        textDate.text = value;
    }
    public void SetTextScore(string value)
    {
        textScore.text = value;
    }
   
}
