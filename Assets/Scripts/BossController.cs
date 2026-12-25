using UnityEngine;
using UnityEngine.UI;

public class BossController : MonoBehaviour
{
    public Animator anim;
    public Slider hpSlider;
    public GameObject bulletPrefab;
    public Transform shootPoint;
    public GameObject flashEffect;
    public GameObject shieldAura;
    private PlayerController player;
    public GameObject minionPrefab;
    public Transform minionSpawnPoint;

    public int totalHpPhase1 = 100;
    public int totalHpPhase2 = 120;
    private int currentHp;

    private float nextMinionTime;
    public float minionSpawnInterval = 8f;
    public float phase1Cooldown = 3f;
    public float phase2Cooldown = 2f;
    public float shootDelay = 0.5f;
    private float nextAttackTime;
    public float phaseTransitionTime = 2.5f;

    private bool isPhase2 = false;
    private bool isTransitioning = false;
    private bool isDead = false;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();

        if (anim == null) anim = GetComponent<Animator>();


        currentHp = totalHpPhase1;

        if (hpSlider != null)
        {
            hpSlider.maxValue = totalHpPhase1;
            hpSlider.value = currentHp;
        }

        nextAttackTime = Time.time + phase1Cooldown;
    }

    void Update()
    {
        if (isDead || isTransitioning || (player != null && player.isDead)) return;

        if (Time.time >= nextAttackTime)
        {
            float currentCooldown = isPhase2 ? phase2Cooldown : phase1Cooldown;
            nextAttackTime = Time.time + currentCooldown;

            anim.SetTrigger("Attack");
            Invoke("FireBullet", shootDelay);
        }

        if (minionPrefab != null && Time.time >= nextMinionTime)
        {
            nextMinionTime = Time.time + minionSpawnInterval;
            Vector3 spawnPos = minionSpawnPoint != null ? minionSpawnPoint.position : shootPoint.position;
            Instantiate(minionPrefab, spawnPos, Quaternion.identity);
        }
    }

    void FireBullet()
    {
        if (isDead || isTransitioning || (player != null && player.isDead)) return;

        Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);

        if (flashEffect != null)
        {
            Instantiate(flashEffect, shootPoint.position, Quaternion.identity);
        }
    }

    public void ReceiveDamage(int amount)
    {
        if (isDead || isTransitioning) return;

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
            if (!isPhase2)
            {
                StartPhaseTransition();
            }
            else
            {
                TriggerFinalDeath();
            }
        }
    }

    void StartPhaseTransition()
    {
        isTransitioning = true;
        CancelInvoke("FireBullet");
        anim.SetTrigger("Death");
        if (shieldAura != null) shieldAura.SetActive(false);

        Invoke("EnterPhase2", phaseTransitionTime);
    }

    void EnterPhase2()
    {
        if (shieldAura != null) shieldAura.SetActive(true);
        isPhase2 = true;
        isTransitioning = false;

        anim.SetBool("IsPhase2", true);

        currentHp = totalHpPhase2;
        if (hpSlider != null)
        {
            hpSlider.maxValue = totalHpPhase2;
            hpSlider.value = currentHp;
        }

        nextAttackTime = Time.time + phase2Cooldown;
    }

    void TriggerFinalDeath()
    {
        isDead = true;
        CancelInvoke("FireBullet");

        anim.SetTrigger("Death2");
        if (shieldAura != null) shieldAura.SetActive(false);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.GameOver(true);
        }
    }
}
