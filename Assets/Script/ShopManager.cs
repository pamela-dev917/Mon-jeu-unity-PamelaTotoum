using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public TMP_Text PNJnomText;

    public Animator animator;

    public static ShopManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il y a plus d'une instance de ShopManager dans la scene");
            return;
        }

        instance = this;
    }

    public void OpenShop (Item[] items, string pnjNom)
    {

    }

    public void ArreterDialogue()
    {
        animator.SetBool("EstOuvert", false);
    }

}
