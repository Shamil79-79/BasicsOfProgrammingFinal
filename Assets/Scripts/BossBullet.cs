using UnityEngine;

public class BossBullet : MonoBehaviour
{
    public float moveSpeed = 8f;
    public int hitDamage = 15;
    public float destroyAfter = 4f;
    public GameObject impactEffect;

    private Rigidbody2D body;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();

        if (body != null)
        {
            body.linearVelocity = Vector2.left * moveSpeed;
        }

        Destroy(gameObject, destroyAfter);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.ReceiveDamage(hitDamage, transform.position.x);
            }

            if (impactEffect != null)
            {
                Instantiate(impactEffect, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}
