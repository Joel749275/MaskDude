using UnityEngine;

public class DustParticles : MonoBehaviour
{
    [SerializeField] private ParticleSystem dustParticles;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private BoxCollider2D coll;
    private ParticleSystem.VelocityOverLifetimeModule vel;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        vel = dustParticles.velocityOverLifetime;
        vel.enabled = true;
    }

    void Update()
    {
        bool isGrounded = Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, 0.1f, groundLayer);
        bool isRunning = isGrounded && Mathf.Abs(rb.linearVelocity.x) > 0.1f;

        if (isRunning)
        {
            // Flyger bakåt baserat på spelarens rörelseriktning
            float direction = Mathf.Sign(rb.linearVelocity.x);
            vel.x = new ParticleSystem.MinMaxCurve(-direction * 2f, -direction * 0.5f);

            if (!dustParticles.isPlaying)
                dustParticles.Play();
        }
        else
        {
            if (dustParticles.isPlaying)
                dustParticles.Stop();
        }
    }
}