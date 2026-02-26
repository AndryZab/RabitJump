using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public void SetTime(float value)
    {
        Time.timeScale = value;
    }
    public void LoadScene(string name)
    {
        SetTime(1f);
        SceneManager.LoadScene(name);
    }
}
