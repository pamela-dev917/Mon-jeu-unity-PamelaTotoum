using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelector : MonoBehaviour
{
    public Button[] levelButtons;

   private void Start()
    {
        int niveauAtteint = PlayerPrefs.GetInt("niveauAtteint", 1);
        for (int i = 1; i < levelButtons.Length; i++) 
        {
            if(i+1 > niveauAtteint)
            {
                levelButtons[i].interactable = false;
            }
        }
    }
   public void LoadLevelPassed(string levelName)
    {
        SceneManager.LoadScene(levelName);
    }
}
