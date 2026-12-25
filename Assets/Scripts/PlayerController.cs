using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D body;
    public Animator anim;
    public Slider hpSlider;
    public GameObject sparkEffect;

    public float moveSpeed = 5f;
    public float jumpPower = 8f;
    public int attackDamage = 10;

    public Transform hitCheckPoint;
    public float hitRadius = 0.8f;
    public LayerMask targetLayer;

    public int totalHp = 100;
    private int currentHp;

    public bool isDead;
    private float horizontalInput;
    private bool isLookingRight = true;
    private bool isOnGround;
    private bool isBlocking;
    private bool isBusy;

    void Start()
    {
        currentHp = totalHp;

        if (body == null) body = GetComponent<Rigidbody2D>();
        if (anim == null) anim = GetComponent<Animator>();

        if (hpSlider != null)
        {
            hpSlider.maxValue = totalHp;
            hpSlider.value = currentHp;
        }
    }

    void Update()
    {
        if (isDead) return;

        isOnGround = Mathf.Abs(body.linearVelocity.y) < 0.01f;
        horizontalInput = Input.GetAxisRaw("Horizontal");

        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
        bool cannotInterrupt = state.IsName("PlayerAttack") || state.IsName("PlayerHurt");

        isBlocking = Input.GetKey(KeyCode.E) && isOnGround && !cannotInterrupt && Mathf.Abs(horizontalInput) < 0.01f;
        anim.SetBool("IsBlocking", isBlocking);

        isBusy = isBlocking || cannotInterrupt || state.IsName("PlayerBlockStart") || state.IsName("PlayerBlockIdle") || state.IsName("PlayerBlockHit") || state.IsName("PlayerBlockEnd");

        if (!isBusy)
        {
            if (horizontalInput > 0 && !isLookingRight)
            {
                TurnCharacter();
            }
            else if (horizontalInput < 0 && isLookingRight)
            {
                TurnCharacter();
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) && isOnGround && !isBusy)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpPower);
        }

        if (Input.GetKeyDown(KeyCode.Q) && !isBusy)
        {
            PerformAttack();
        }

        bool moving = Mathf.Abs(horizontalInput) > 0.01f && !isBusy;
        anim.SetBool("IsRunning", moving);
        anim.SetBool("IsGrounded", isOnGround);
        anim.SetFloat("yVelocity", body.linearVelocity.y);
    }


    void FixedUpdate()
    {
        if (isDead || isBusy)
        {
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            return;
        }

        body.linearVelocity = new Vector2(horizontalInput * moveSpeed, body.linearVelocity.y);
    }

    private void TurnCharacter()
    {
        isLookingRight = !isLookingRight;
        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1f;
        transform.localScale = currentScale;
    }

    private void PerformAttack()
    {
        anim.SetTrigger("Attack");

        Collider2D[] detectedEnemies = Physics2D.OverlapCircleAll(hitCheckPoint.position, hitRadius, targetLayer);

        for (int i = 0; i < detectedEnemies.Length; i++)
        {
            BossController boss = detectedEnemies[i].GetComponent<BossController>();
            if (boss != null)
            {
                boss.ReceiveDamage(attackDamage);
            }

            MinionController minion = detectedEnemies[i].GetComponent<MinionController>();
            if (minion != null)
            {
                minion.ReceiveDamage(attackDamage);
            }

            if (sparkEffect != null)
            {
                Instantiate(sparkEffect, hitCheckPoint.position, Quaternion.identity);
            }
        }

    }

    public void ReceiveDamage(int amount, float attackerX)
    {
        if (isDead) return;

        bool isAttackFromFront = (isLookingRight && attackerX >= transform.position.x) || (!isLookingRight && attackerX <= transform.position.x);

        if (isBlocking && isAttackFromFront)
        {
            anim.SetTrigger("BlockHit");
            return;
        }

        currentHp -= amount;
        if (currentHp < 0) currentHp = 0;

        if (hpSlider != null)
        {
            hpSlider.value = currentHp;
        }

        if (currentHp > 0)
        {
            anim.SetTrigger("Hurt");
        }
        else
        {
            TriggerDeath();
        }
    }

    private void TriggerDeath()
    {
        isDead = true;
        isBlocking = false;
        body.linearVelocity = Vector2.zero;

        anim.SetBool("IsBlocking", false);
        anim.SetBool("IsDead", true);

        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.GameOver(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (hitCheckPoint == null) return;
        Gizmos.DrawWireSphere(hitCheckPoint.position, hitRadius);
    }
}
