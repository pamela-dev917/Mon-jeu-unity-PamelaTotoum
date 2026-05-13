
using UnityEngine;

public class MouvementJoueur : MonoBehaviour
{
    public float vitesseDeplacement = 250f;
    public float climbSpeed = 150f;
    public float forcedeSaut = 300f;

    private bool saute;
    private bool ausol;
    [HideInInspector]
    public bool grimpe;

    public Transform verificationSol;
    public float groundCheckRadius;
    public LayerMask collisionLayers;
    

    public Rigidbody2D rb;
    public Animator animateur;
    public SpriteRenderer spriteRenderer;
    public CapsuleCollider2D joueurCollider;

    private Vector3 velocity = Vector3.zero;
    private float mvtHorizontal;
    private float mvtVertical;

    public static MouvementJoueur instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il y a plus d'une instance de mouvement du joueur dans la scene");
            return;
        }

        instance = this;
    }

    void Update()
    {
        mvtHorizontal = Input.GetAxis("Horizontal")
                             * vitesseDeplacement
                             * Time.fixedDeltaTime;
        mvtVertical = Input.GetAxis("Vertical")
                            * climbSpeed
                            * Time.fixedDeltaTime;

        // On détecte le saut dans Update (meilleure pratique)
        if (Input.GetButtonDown("Jump") && ausol && !grimpe)
        {
            saute = true;
        }

        Flip(rb.linearVelocity.x);

        float characterVitesse = Mathf.Abs(rb.linearVelocity.x);
        animateur.SetFloat("Vitesse", characterVitesse);
        animateur.SetBool("Grimpe", grimpe);
    }

    void FixedUpdate()
    {
        ausol = Physics2D.OverlapCircle(verificationSol.position, groundCheckRadius, collisionLayers);
        MovePlayer(mvtHorizontal , mvtVertical);
    }

    void MovePlayer(float _mvtHorizontal, float _mvtVertical)
    {
        if (!grimpe)
        {
            Vector2 targetVelocity = new Vector2(_mvtHorizontal, rb.linearVelocity.y);
            rb.linearVelocity = Vector3.SmoothDamp(rb.linearVelocity, targetVelocity, ref velocity, .05f);

            if (saute)
            {
                rb.AddForce(new Vector2(0f, forcedeSaut));
                saute = false;
            }
        }
        else
        {
            // deplacement vertical
            Vector2 targetVelocity = new Vector2(0, _mvtVertical);
            rb.linearVelocity = Vector3.SmoothDamp(rb.linearVelocity, targetVelocity, ref velocity, .05f);

        }

    }

    void Flip(float _vitesse)
    {
        if (_vitesse > 0.1f)
        {
            spriteRenderer.flipX = false;
        }else if (_vitesse < -0.1f)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(verificationSol.position, groundCheckRadius);
    }
}