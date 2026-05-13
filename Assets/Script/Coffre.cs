using UnityEngine;
using TMPro;

public class Coffre : MonoBehaviour
{
    private TMP_Text interactUI;
    private bool isInRange;
    public int piecesAajouter;
    public AudioClip sonAJouer;

    public Animator animator;
    void Awake()
    {
        interactUI = GameObject.FindGameObjectWithTag("InteractUi").GetComponent<TMP_Text>();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E) && isInRange)
        {
            OuvrirCoffre();
        }
    }

    void OuvrirCoffre()
    {
        animator.SetTrigger("OuvrirCoffre");
        Inventaire.instance.ajouterPieces(piecesAajouter);
        AudioManager.instance.JouerClip(sonAJouer, transform.position);
        GetComponent<BoxCollider2D>().enabled = false;
        interactUI.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            interactUI.enabled = true;
            isInRange=true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            interactUI.enabled = false;
            isInRange=false;
        }
    }
}
