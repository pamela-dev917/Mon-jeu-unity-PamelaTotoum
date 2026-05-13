using UnityEngine;

public class CurrentSceneManager : MonoBehaviour
{
    public int NombredePieceRamassedanscetteScene;
    public Vector3 respawnPoint;
    public int niveauADebloquer;

    public static CurrentSceneManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il y a plus d'une instance de CurrentSceneManager dans la scene");
            return;
        }

        instance = this;

        respawnPoint=GameObject.FindGameObjectWithTag("Player").transform.position;
    }
}
