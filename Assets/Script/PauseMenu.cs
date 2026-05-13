using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool jeu_enPause=false;

    public GameObject pauseMenuUI;

    public GameObject settingsWindow;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (jeu_enPause)
            {
                Resume();
            }
            else
            {
                Paused();
            }
        }
    }

    void Paused()
    {
        MouvementJoueur.instance.enabled = false;
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0;
        jeu_enPause=true;
     }

    public void Resume()
    {
        MouvementJoueur.instance.enabled = true;
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1;
        jeu_enPause = false;
    }

    public void OpenSettingswindow()
    {
        settingsWindow.SetActive(true);
    }

    public void CloseSettingswindow()
    {
        settingsWindow.SetActive(false);
    }
    public void ChargerMainMenu()
    { 
        Resume();
        SceneManager.LoadScene("MenuPrincipal");
    }
}


