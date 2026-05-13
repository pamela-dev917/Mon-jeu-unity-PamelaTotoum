using UnityEngine;

public class pointFaible : MonoBehaviour
{
    public GameObject ObjectaDetruire;

    public AudioClip son_deMort;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag ("Player"))
        {
            AudioManager.instance.JouerClip(son_deMort, transform.position);
            Destroy(ObjectaDetruire);
        }
    }
}
