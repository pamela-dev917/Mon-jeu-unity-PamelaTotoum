using UnityEngine;

public class ChargerSauvegarderDonnees : MonoBehaviour
{
    public static ChargerSauvegarderDonnees instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il y a plus d'une instance de ChargerSauvegarderDonnees dans la scene");
            return;
        }

        instance = this;
    }
    void Start()
    {
        Inventaire.instance.coinsCount = PlayerPrefs.GetInt("coinsCount", 0);
        Inventaire.instance.UpdateTextUI();

        int currentHealth = PlayerPrefs.GetInt("vieDuJoueur", VieDuJoueur.instance.maxHealth);
        VieDuJoueur.instance.currenthealth = currentHealth;
        VieDuJoueur.instance.barreVie.SetHealth(currentHealth);
    }

    public void SauvegarderDonnees()
    {
        PlayerPrefs.SetInt("coinsCount", Inventaire.instance.coinsCount);

        if(CurrentSceneManager.instance.niveauADebloquer > PlayerPrefs.GetInt("niveauAtteint", 1))
        {
            PlayerPrefs.SetInt("niveauAtteint", CurrentSceneManager.instance.niveauADebloquer);
        }

        PlayerPrefs.SetInt("vieDuJoueur", VieDuJoueur.instance.currenthealth);
    }
}