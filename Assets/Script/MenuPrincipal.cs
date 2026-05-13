using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public string niveauACharger;

    public GameObject settingsWindow;
   public void Commencer_le_Jeu()
    {
        SceneManager.LoadScene(niveauACharger);
    }

    public void Bouton_de_Parametres()
    {
        settingsWindow.SetActive(true);
    }

    public void Fermer_la_Fenetre_desParametres()
    {
        settingsWindow.SetActive(false); 
    }

    public void ChargerSceneCredits()
    {
        SceneManager.LoadScene("Credits");
    }
    public void Quitter_le_Jeu()
    {
        Application.Quit();
    }
}
