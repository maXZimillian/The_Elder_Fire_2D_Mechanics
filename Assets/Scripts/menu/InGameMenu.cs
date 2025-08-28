using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InGameMenu : MonoBehaviour
{
    bool pause = false;

    // Start is called before the first frame update
    void Start()
    {
    }

    public void Pause()
    {
        if (!pause)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
        pause = !pause;
    }

    public void GoToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("0_MainMenu");
        Pause();
    }
}
