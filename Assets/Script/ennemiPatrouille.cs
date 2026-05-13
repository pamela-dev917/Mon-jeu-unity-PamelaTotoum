using Unity.VisualScripting;
using UnityEngine;

public class ennemiPatrouille : MonoBehaviour
{
    public float vitesse;
    public Transform[] waypoints;

    public int damageOnCollision=20;

    public SpriteRenderer graphics;
    private Transform cibles;
    private int pointsDestination=0;

    void Start()
    {
        cibles = waypoints[0];
    }

    void Update()
    {
        Vector3 dir=cibles.position-transform.position;
        transform.Translate(dir.normalized*vitesse*Time.deltaTime, Space.World);

        if(Vector3.Distance(transform.position, cibles.position) <0.3f )
        {
            pointsDestination=(pointsDestination+1) % waypoints.Length;
            cibles = waypoints[pointsDestination];
            graphics.flipX = !graphics.flipX;
        }
    }

    private void OnCollisionEnter2D(Collision2D  collision)
    {
        if(collision.transform.CompareTag("Player"))
        {
            VieDuJoueur playerHealth = collision.transform.GetComponent<VieDuJoueur>();
            playerHealth.takeDamage(damageOnCollision);
        }
    }
}
