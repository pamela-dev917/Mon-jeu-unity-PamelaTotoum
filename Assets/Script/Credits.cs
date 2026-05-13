using UnityEngine;
using UnityEngine.SceneManagement;

public class Credits : MonoBehaviour
{
    public void ChargerMenuPrincipal()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ChargerMenuPrincipal();
        }
    }
}
