using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EntryPoint : MonoBehaviour
{
    [SerializeField] private string nextScene = "MainMenu";

    private void Awake()
    {
        if (LoadData.Instance == null)
        {
            new GameObject("LoadData").AddComponent<LoadData>();
        }

        if (SaveData.Instance == null)
        {
            new GameObject("SaveData").AddComponent<SaveData>();
        }

        DontDestroyOnLoad(this.gameObject);
        StartCoroutine(InitServices());
    }
    private IEnumerator InitServices()
    {
        yield return new WaitForSeconds(5f); // for loading animation
        SceneManager.LoadScene(nextScene);
        // Can be changed to WaitUntil for init services
    }
}