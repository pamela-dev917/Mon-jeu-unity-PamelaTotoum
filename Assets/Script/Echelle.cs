using TMPro;
using Unity.VisualScripting;    
using UnityEngine;

public class Echelle : MonoBehaviour
{
    private bool isInRange;
    private MouvementJoueur mvtJoueur;
    public BoxCollider2D topCollider;
    private TMP_Text interactUI;

    void Awake()
    {
        mvtJoueur=GameObject.FindGameObjectWithTag("Player").GetComponent<MouvementJoueur>();
        interactUI= GameObject.FindGameObjectWithTag("InteractUi").GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (!isInRange && mvtJoueur.grimpe && Input.GetKeyDown(KeyCode.E))
        {
            //descendre de l echelle
            mvtJoueur.grimpe = false;
            topCollider.isTrigger = false;
            return;
        }

        if(isInRange && Input.GetKeyDown(KeyCode.E))
        {
            mvtJoueur.grimpe=true;
            topCollider.isTrigger = true;
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            interactUI.enabled = true;
            isInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isInRange = false;
            mvtJoueur.grimpe = false;
            topCollider.isTrigger = false;
            interactUI.enabled = false;
        }
    }
}