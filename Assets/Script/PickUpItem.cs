using UnityEngine;
using TMPro;

public class PickUpItem : MonoBehaviour
{
    private TMP_Text interactUI;
    private bool isInRange;

    public Item item;
    public AudioClip sonAJouer;

    void Awake()
    {
        interactUI = GameObject.FindGameObjectWithTag("InteractUi").GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && isInRange)
        {
            TakeItem();
        }
    }

    void TakeItem()
    {
        Inventaire.instance.content.Add(item);
        Inventaire.instance.UpdateInventoryUI();
        AudioManager.instance.JouerClip(sonAJouer, transform.position);
        interactUI.enabled = false;
        Destroy(gameObject);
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
            interactUI.enabled = false;
            isInRange = false;
        }
    }
}
