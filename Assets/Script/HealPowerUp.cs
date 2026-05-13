using UnityEngine;

public class HealPowerUp : MonoBehaviour
{
    public int healthPoints;

    public AudioClip sonRamassage;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            if(VieDuJoueur.instance.currenthealth != VieDuJoueur.instance.maxHealth)
            {
                AudioManager.instance.JouerClip(sonRamassage, transform.position);
                VieDuJoueur.instance.HealPlayer(healthPoints);
                Destroy(gameObject);
            }

        }
    }
}
