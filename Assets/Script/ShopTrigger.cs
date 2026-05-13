using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class ShopTrigger : MonoBehaviour
{

    private bool isInRange;

    private TMP_Text interactUI;

    public Item[] itemsAVendre;
    public string PNJNom;
    private void Awake()
    {
        interactUI = GameObject.FindGameObjectWithTag("InteractUi").GetComponent<TextMeshProUGUI>();
    }
    void Update()
    {
        if (isInRange && Input.GetKeyDown(KeyCode.E))
        {
           
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isInRange = true;
            interactUI.enabled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isInRange = false;
            interactUI.enabled = false;
            //DialogueManager.instance.ArreterDialogue();
        }
    }

}
