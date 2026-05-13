using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class Inventaire : MonoBehaviour
{
    public int coinsCount;
    public TMP_Text coinsCountText;

    public List<Item> content = new List<Item>();
    private int contentCurrentIndex = 0;
    public Image itemImageUi;
    public Sprite emptyitemImage;
    public TMP_Text itemNameUi;

    public PlayerEffects playerEffects;

    public static Inventaire instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il y a plus d'une instance d'inventaire dans la scene");
            return;
        }

        instance = this;
    }

    private void Start()
    {
        UpdateInventoryUI();
    }

    public void ConsumeItem()
    {
        if(content.Count == 0)
        {
            return;
        }
        Item currentItem = content[contentCurrentIndex];
        VieDuJoueur.instance.HealPlayer(currentItem.hpGiven);
        playerEffects.AjouterVitesse(currentItem.speedGiven, currentItem.speedDuration);
        content.Remove(currentItem);
        GetNextItem();
        UpdateInventoryUI();
    }

    public void GetNextItem()
    {
        contentCurrentIndex++;
        if( contentCurrentIndex > content.Count-1 )
        {
            contentCurrentIndex = 0;
        }
        UpdateInventoryUI();
    }

    public void GetPreviousItem()
    {
        if( content.Count == 0 )
        {
            return;
        }

        contentCurrentIndex--;
        if (contentCurrentIndex > content.Count - 1)
        {
            contentCurrentIndex = content.Count - 1;
        }
        UpdateInventoryUI();
    }

    public void UpdateInventoryUI()
    {
        if(content.Count>0)
        {
            itemImageUi.sprite = content[contentCurrentIndex].image;
            itemNameUi.text = content[contentCurrentIndex].name;
        }
        else
        {
            itemImageUi.sprite = emptyitemImage;
            itemNameUi.text = "";
        }
        
    }
    public void ajouterPieces(int count)
    {
        coinsCount += count;
        UpdateTextUI();
    }

    public void DiminuerPieces(int count)
    {
        coinsCount -= count;
        UpdateTextUI();
    }

    public void UpdateTextUI()
    {
        coinsCountText.text = coinsCount.ToString();
    }
}
