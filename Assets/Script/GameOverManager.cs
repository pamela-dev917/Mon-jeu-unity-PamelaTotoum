using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverUI;

    public static GameOverManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il y a plus d'une instance de GameOverManager dans la scene");
            return;
        }

        instance = this;
    }
    public void LorsdelaMortduJoueur()
    {
        gameOverUI.SetActive(true); 
    }

    public void RetryButton()
    {
        Inventaire.instance.DiminuerPieces(CurrentSceneManager.instance.NombredePieceRamassedanscetteScene);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        VieDuJoueur.instance.Respawn();
        gameOverUI.SetActive(false);
    }

    public void MainMenuButton()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}
