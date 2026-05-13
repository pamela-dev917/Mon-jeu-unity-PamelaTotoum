using UnityEngine;

public class cameraSuivi : MonoBehaviour
{
    public GameObject joueur;
    public float decalagedansleTemps;
    public Vector3 posOffset;

    private Vector3 vitesse;
    void Update()
    {
        transform.position = Vector3.SmoothDamp(transform.position, joueur.transform.position+posOffset, ref vitesse, decalagedansleTemps);
    }
}
