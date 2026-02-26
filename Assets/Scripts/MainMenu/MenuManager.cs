using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject recordsPanel;
    [SerializeField] private GameObject privacyPanel;

    private void Start()
    {
        OpenMainMenu();
    }

    public void OpenMainMenu()
    {
        SetAllPanelsInactive();
        mainMenuPanel.SetActive(true);
    }

    public void OpenRecords()
    {
        SetAllPanelsInactive();
        recordsPanel.SetActive(true);
    }

    public void OpenPrivacy()
    {
        SetAllPanelsInactive();
        privacyPanel.SetActive(true);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    private void SetAllPanelsInactive()
    {
        mainMenuPanel.SetActive(false);
        recordsPanel.SetActive(false);
        privacyPanel.SetActive(false);
    }
}