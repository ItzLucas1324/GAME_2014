using System.Collections;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f, ledgeCheckDistance = 0.5f, playerAgroDistance = 5f, stopDistance = 1f, hitStunTime = 0.5f, forceKnockbackSpeed = 6f, meleeCooldown = 1f, spriteFadeRate = 1f, verticalSightRange = 1f;
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] GameObject projectilePrefab, meleeHitBox, healthPickup, forcePickup;
    [SerializeField] Transform projectileSpawn;
    [SerializeField] string[] lightsaberImpactSounds, shootingSounds, deathSounds;
    private float direction = 1f, stopTimer, shootTimer, hitTimer, meleeTimer;
    private int currentHealth;
    private bool isPlayerInSight = false, wasGrounded = true, isDead = false;
    Rigidbody2D rb;
    Collider2D col;
    Animator an;
    PlayerController player;
    SpriteRenderer sr;
    ContactFilter2D groundFilter;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        an = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        player = FindAnyObjectByType<PlayerController>();
        groundFilter.SetNormalAngle(80f, 100f);

        currentHealth = maxHealth;
        meleeHitBox.SetActive(false);

        stopTimer = Random.Range(0.2f, 1f);
        shootTimer = Random.Range(2f, 4f);
    }

    private void Update()
    {
        float distanceX = Mathf.Abs(player.transform.position.x - transform.position.x);
        float distanceY = Mathf.Abs(player.transform.position.y - transform.position.y);

        isPlayerInSight = distanceX <= playerAgroDistance && distanceY <= verticalSightRange;

        an.SetBool("IsDead", isDead);
    }

    void FixedUpdate()
    {
        if (isDead)
            return;

        if (player.isDead)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            an.SetBool("IsShooting", false);
            an.SetBool("IsWalking", false);
            meleeHitBox.SetActive(false);
            return;
        }

        if (hitTimer > 0)
        {
            hitTimer -= Time.fixedDeltaTime;
        }

        if (meleeTimer > 0)
        {
            meleeTimer -= Time.fixedDeltaTime;
        }

        bool isGrounded = rb.IsTouching(groundFilter);
        bool inForcePull = an.GetCurrentAnimatorStateInfo(0).IsName("CloneForcePull");
        bool inForcePush = an.GetCurrentAnimatorStateInfo(0).IsName("CloneForcePush");
        bool inEnemyFall = an.GetCurrentAnimatorStateInfo(0).IsName("CloneFall");

        if (isGrounded && !wasGrounded)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (inForcePull)
            {
                an.Play("CloneIdle");
                inForcePull = false;
                hitTimer = hitStunTime;
            }

            if (inForcePush)
            {
                an.Play("CloneFall");
                inForcePush = false;
                hitTimer = hitStunTime;
            }
        }

        wasGrounded = isGrounded;

        bool isHit = hitTimer > 0 || inForcePull || inForcePush || inEnemyFall;

        float target = player.transform.position.x - transform.position.x;

        if (!isHit)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        if (isPlayerInSight)
        {
            bool inMelee = an.GetCurrentAnimatorStateInfo(0).IsName("CloneMelee");

            if (!inMelee)
            {
                direction = Mathf.Sign(target);
            }

            bool groundAhead = true;

            if (isGrounded)
            {
                Bounds b = col.bounds;
                Vector2 origin = new Vector2(b.center.x + direction * b.extents.x, b.min.y + 0.05f);

                groundAhead = Physics2D.Raycast(origin, Vector2.down, ledgeCheckDistance, groundLayer);
                Debug.DrawRay(origin, Vector2.down * ledgeCheckDistance, Color.red);
            }

            if (Mathf.Abs(target) <= stopDistance)
            {
                if (!isHit && !inMelee && meleeTimer <= 0)
                {
                    rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                    an.Play("CloneMelee");
                    meleeTimer = meleeCooldown;
                }
            }
            else if (stopTimer > 0)
            {
                bool inShoot = an.GetCurrentAnimatorStateInfo(0).IsName("CloneShooting");

                if (!inShoot && !inMelee && !isHit)
                {
                    stopTimer -= Time.fixedDeltaTime;

                    if (groundAhead)
                    {
                        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
                    }
                }
            }
            else
            {
                if (!isHit)
                {
                    an.SetBool("IsWalking", false);
                    an.SetBool("IsShooting", true);

                    shootTimer -= Time.fixedDeltaTime;

                    if (shootTimer <= 0)
                    {
                        an.SetBool("IsShooting", false);

                        stopTimer = Random.Range(0.2f, 1f);
                        shootTimer = Random.Range(2f, 4f);
                    }
                }
            }
        }

        an.SetBool("IsWalking", rb.linearVelocity.x != 0 && !isHit);
        an.SetBool("IsShooting", isPlayerInSight && stopTimer <= 0 && !isHit && Mathf.Abs(target) > stopDistance);

        if (direction < 0)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead)
            return;

        if (collision.gameObject.CompareTag("PlayerAttack"))
        {
            int index = Random.Range(0, lightsaberImpactSounds.Length);
            if (SoundManager.Instance != null)
                SoundManager.Instance.PlaySound(lightsaberImpactSounds[index], true);

            meleeHitBox.SetActive(false);
            hitTimer = hitStunTime;
            TakeDamage(player.currentDamage);

            var state = an.GetCurrentAnimatorStateInfo(0);
            bool knockedDown = state.IsName("CloneFall");

            if (!knockedDown)
            {
                an.Play("CloneIdle");
            }
        }

        if (collision.gameObject.CompareTag("PlayerForce"))
        {
            meleeHitBox.SetActive(false);

            ForceScript force = collision.gameObject.GetComponent<ForceScript>();

            float awayFromPlayer = Mathf.Sign(transform.position.x - player.transform.position.x);

            if (force.mode == ForceScript.ForceMode.ForcePush)
            {
                rb.linearVelocity = new Vector2(awayFromPlayer * forceKnockbackSpeed, 5f);
                an.Play("CloneForcePush");
            }
            else if (force.mode == ForceScript.ForceMode.ForcePull)
            {
                rb.linearVelocity = new Vector2(-awayFromPlayer * forceKnockbackSpeed, 5f);
                an.Play("CloneForcePull");
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                an.Play("CloneFall");
            }

            hitTimer = hitStunTime;
            TakeDamage(force.damage);
        }
    }

    public void TakeDamage(int amount)
    {
        meleeHitBox.SetActive(false);

        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            isDead = true;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    public void Shoot()
    {
        if (player.isDead)
            return;

        GameObject projectileInst = Instantiate(projectilePrefab, projectileSpawn.transform.position, Quaternion.identity);
        projectileInst.GetComponent<EnemyProjectileScript>().Init(direction);
    }

    public void Dead()
    {
        rb.simulated = false;

        player.SetScore(2);

        int randomNum;
        randomNum = Random.Range(0, 101);

        if (randomNum >= 0 && randomNum <= 25)
        {
            GameObject healthInst = Instantiate(healthPickup, transform.position, Quaternion.identity);
        }
        else if (randomNum > 25 && randomNum <= 50)
        {
            GameObject forceInst = Instantiate(forcePickup, transform.position, Quaternion.identity);
        }

        StartCoroutine(FadeOut());
    }

    public void PlayDeathSounds()
    {
        int index = Random.Range(0, deathSounds.Length);
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySound(deathSounds[index]);
    }

    private IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(1.5f);

        Color color = sr.color;

        while (color.a > 0f)
        {
            color.a = Mathf.MoveTowards(color.a, 0f, spriteFadeRate * Time.deltaTime);
            sr.color = color;
            yield return null;
        }

        Destroy(gameObject);
    }

    public void EnableMeleeCollider()
    {
        meleeHitBox.SetActive(true);
    }

    public void DisableMeleeCollider()
    {
        meleeHitBox.SetActive(false);
    }

    public void PlayShootingSound()
    {
        int index = Random.Range(0, shootingSounds.Length);
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySound(shootingSounds[index]);
    }
}
