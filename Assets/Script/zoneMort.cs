using UnityEngine;
using System.Collections;

public class zoneMort : MonoBehaviour
{
    private Animator fadeSystem;
    private void Awake()
    {
        fadeSystem= GameObject.FindGameObjectWithTag("FadeSystem").GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            StartCoroutine(RemplacerJoueur(collision));
        }
    }

    private IEnumerator RemplacerJoueur(Collider2D collision)
    {
        fadeSystem.SetTrigger("FadeIn");
        yield return new WaitForSeconds(1f);
        collision.transform.position =CurrentSceneManager.instance.respawnPoint;
    }
}
