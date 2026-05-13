using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public TMP_Text nomText;
    public TMP_Text DialogueText;

    public Animator animator;

    private Queue<string> phrases;

    public static DialogueManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il y a plus d'une instance de DialogueManager dans la scene");
            return;
        }

        instance = this;

        phrases= new Queue<string>();
    }

    public void CommencerDialogue(Dialogue dialogue)
    {
        animator.SetBool("EstOuvert", true);

        nomText.text = dialogue.nom;

        phrases.Clear();

        foreach (string phrase in dialogue.phrases)
        {
            phrases.Enqueue(phrase);
        }

        AfficherPhraseSuivante();
    }

    public void AfficherPhraseSuivante()
    {
        if(phrases.Count == 0)
        {
            ArreterDialogue();
            return;
        }

        string phrase=phrases.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TaperPhrase(phrase));
    }

    IEnumerator TaperPhrase(string phrase)
    {
        DialogueText.text = "";
        foreach (char lettre in phrase.ToCharArray())
        {
            DialogueText.text += lettre;
            yield return new WaitForSeconds(0.05f);
        }
    }

     public void ArreterDialogue()
    {
        animator.SetBool("EstOuvert", false);
    }
}
