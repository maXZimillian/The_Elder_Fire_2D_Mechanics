using UnityEngine;

public class mainMenu : MonoBehaviour
{
    public GameObject newGamePanel;

    public GameObject menuPanel;

    public GameObject settingsPanel;

    void Start()
    {
        InitSaves();
        goMainMenuPanel();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
    }

    void InitSaves()
    {
    }

    public void NewGamePanel()
    {
        newGamePanel.SetActive(true);
        menuPanel.SetActive(false);
    }

    public void NewGameStart()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("1.2_Village-Main");
    }

    public void LoadSave()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("1.2_Village-Main");
    }

    public void SettingsPanel()
    {
        menuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void goMainMenuPanel()
    {
        menuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        newGamePanel.SetActive(false);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
