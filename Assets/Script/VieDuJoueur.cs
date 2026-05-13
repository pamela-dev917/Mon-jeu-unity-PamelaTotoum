using UnityEngine;
using System.Collections;
public class VieDuJoueur : MonoBehaviour
{
    public int maxHealth = 100;
    public int currenthealth;

    public float invincibilityFlashDelay=0.2f;
    public float tempsInvincibiliteApresBaston = 3f;

    public SpriteRenderer graphics;
    public bool estInvincible=false; 

    public healthBar barreVie;

    public AudioClip hitSound;

    public static VieDuJoueur instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il y a plus d'une instance de vie du joueur dans la scene");
            return;
        }

        instance = this;
    }

    void Start()
    {
        currenthealth = maxHealth;
        barreVie.SetMaxHealth(maxHealth);
    }

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            takeDamage(60);
        }
    }

    public void HealPlayer( int amount)
    {
        if ((currenthealth + amount) > maxHealth)
        {
            currenthealth = maxHealth;
        }
        else
        {
            currenthealth += amount;
        }

        barreVie.SetHealth(currenthealth);

    }
    public void takeDamage(int damage)
    {
        if(!estInvincible)
        {
            AudioManager.instance.JouerClip(hitSound, transform.position);
            currenthealth -= damage;
            barreVie.SetHealth(currenthealth);

            if(currenthealth <= 0)
            {
                Mort();
                return;
            }

            estInvincible=true;
            StartCoroutine(InvicibilityFlash());
            StartCoroutine(gererDelaiInvincibilite());
        }
    }

    public void Mort()
    {
        MouvementJoueur.instance.enabled = false;
        MouvementJoueur.instance.animateur.SetTrigger("Mort");
        MouvementJoueur.instance.rb.bodyType = RigidbodyType2D.Kinematic;
        MouvementJoueur.instance.rb.linearVelocity = Vector3.zero;
        MouvementJoueur.instance.joueurCollider.enabled= false;
        GameOverManager.instance.LorsdelaMortduJoueur();

    }

    public void Respawn()
    {
        MouvementJoueur.instance.enabled = true;
        MouvementJoueur.instance.animateur.SetTrigger("Respawn");
        MouvementJoueur.instance.rb.bodyType = RigidbodyType2D.Dynamic;
        MouvementJoueur.instance.joueurCollider.enabled = true;
        currenthealth = maxHealth;
        barreVie.SetHealth(currenthealth);
    }
    public IEnumerator InvicibilityFlash()
    {
        while(estInvincible)
        {
            graphics.color=new Color(1f,1f,1f,0f);
            yield return new WaitForSeconds(invincibilityFlashDelay);
            graphics.color = new Color(1f, 1f, 1f, 1f);
            yield return new WaitForSeconds(invincibilityFlashDelay);
        }
    }

    public IEnumerator gererDelaiInvincibilite()
    {
        yield return new WaitForSeconds(tempsInvincibiliteApresBaston);
        estInvincible= false;
    }
}
