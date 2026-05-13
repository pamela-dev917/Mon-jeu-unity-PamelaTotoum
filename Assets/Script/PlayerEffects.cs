using UnityEngine;
using System.Collections;

public class PlayerEffects : MonoBehaviour
{
    public void AjouterVitesse(int vitesseDonnee , float speedDuration)
    {
        MouvementJoueur.instance.vitesseDeplacement += vitesseDonnee;
        StartCoroutine(RetirerVitesse(vitesseDonnee, speedDuration));
    }

    private IEnumerator RetirerVitesse(int vitesseDonnee, float speedDuration)
    {
        yield return new WaitForSeconds(speedDuration);
        MouvementJoueur.instance.vitesseDeplacement -= vitesseDonnee;
    }
}
