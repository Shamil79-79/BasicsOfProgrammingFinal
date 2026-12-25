using UnityEngine;

public class MinionController : MonoBehaviour
{
    public int maxHp = 30;
    private int currentHp;

    public float moveSpeed = 2.5f;
    public float attackRange = 1.2f;
    public float attackCooldown = 1.5f;
    public int attackDamage = 10;

    public GameObject deathEffect;
    private Animator anim;
    private Transform playerTransform;
    private PlayerController player;
    private float nextAttackTime;
    private bool isDead = false;

    void Start()
    {
        anim = GetComponent<Animator>();

        currentHp = maxHp;

        player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (isDead || player == null || player.isDead) return;

        float distance = Vector2.Distance(transform.position, playerTransform.position);

        if (distance > attackRange)
        {
            if (anim != null) anim.SetBool("isRunning", true);
            Vector2 targetPos = new Vector2(playerTransform.position.x, transform.position.y);
            transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

            if (playerTransform.position.x > transform.position.x)
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
            {
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }
        else if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            player.ReceiveDamage(attackDamage, transform.position.x);

            if (anim != null)
            {
                anim.SetBool("isRunning", false);
                anim.SetTrigger("Attack");
            }
        }
    }

    public void ReceiveDamage(int amount)
    {
        if (isDead) return;

        currentHp -= amount;

        if (currentHp <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
