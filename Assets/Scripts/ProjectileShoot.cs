using UnityEngine;

public class ProjectileShoot : MonoBehaviour
{
    public float explosionSize = 0.5f;
    public float explosionImpulse = 10f;
    private Rigidbody2D rb;
    private int charge;
    private bool hasShoot = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Shoot(Vector2 velocity, int charge)
    {
        hasShoot = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        this.charge = charge;
        rb.linearVelocity = velocity;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        print("hi");

        if (!hasShoot) return;
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") || collision.gameObject.layer == gameObject.layer)
        {
            Explode();
        }
    }

    void Explode()
    {
        Vector2 explosionCenter = transform.position;
        float explosionRadius = (charge + 5f) * explosionSize;

        Collider2D[] overlappingColliders = Physics2D.OverlapCircleAll( explosionCenter, explosionRadius);

        foreach (Collider2D collider in overlappingColliders)
        {
            PlayerController player =
                collider.GetComponentInParent<PlayerController>();

            if (player == null)
            {
                continue;
            }

            Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();


            Vector2 direction = playerRb.position - explosionCenter;

            playerRb.AddForce(direction.normalized * explosionImpulse * charge, ForceMode2D.Impulse);
        }

        Destroy(gameObject);
    }
}
