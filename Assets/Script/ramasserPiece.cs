using UnityEngine;

public class ramasserPiece : MonoBehaviour
{
    public AudioClip son;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            AudioManager.instance.JouerClip(son, transform.position);
            Inventaire.instance.ajouterPieces(1);
            CurrentSceneManager.instance.NombredePieceRamassedanscetteScene++;

            Destroy(gameObject);
        }
    }
}
