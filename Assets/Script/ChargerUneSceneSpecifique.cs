using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class ChargerUneSceneSpecifique : MonoBehaviour
{
    public string sceneNom;
    private Animator fadeSystem;

    private void Awake()
    {
        fadeSystem = GameObject.FindGameObjectWithTag("FadeSystem").GetComponent<Animator>();
    }
   private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            StartCoroutine(loadNextScene());
        }
    }

    public IEnumerator loadNextScene()
    {
        ChargerSauvegarderDonnees.instance.SauvegarderDonnees();
        fadeSystem.SetTrigger("FadeIn");
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(sceneNom);
    }
}
