using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Cryptography;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;
using Debug = UnityEngine.Debug;

public class PlayerController : MonoBehaviour
{
    private Direction directionCase;
    private bool isInverted = false;
    private Rigidbody2D playerRigidBody;
    private Vector2 movementInput;
    [SerializeField] public float playerSpeed;
    [SerializeField] private GameObject bulletPrefab;
    private KnockbackController knockback;

    //Ice Rounds logic
    private int countCheck = 0;
    public bool freeze = false;

    [SerializeField] private float stasisWaitTime = 3f;
    [SerializeField] private float dashMultiplier = 1f;
    [SerializeField] private float sugarRushMultiplier = 1f;

    private Coroutine stasisCoroutine;
    private Coroutine dashCoroutine;
    private Coroutine sugarRushCoroutine;
    private Coroutine iceRoundCoroutine;
    public Coroutine booCoroutine;


    [SerializeField] private PlayerSkinManager skinManager;
    private Animator playerAnimator;

    public int playerID;
    public float currentHealth;
    [SerializeField] private float bulletAngle = 20f; //10-20-30-45

    private bool isInvulnerable = false;

    public float maxHealth;
    public float projectileSize;
    public float shootTime;
    public float shootRange;
    public float playerSize;

    public bool hasIceRounds;
    public bool hasSugarRush;
    public bool hasSnailTrail;
    public bool hasTiny;
    public bool hasBoo;
    public bool hasConfetti;
    public bool hasGambling;
    public bool hasWhereAmI;
    public bool hasDash;
    public bool hasBeam;
    public bool hasRubberRounds;
    public bool hasSpreadShot;
    public bool hasPierce;
    public bool hasCloseUpMagic;
    public bool hasExplodingRounds;
    public bool hasHeal;
    public bool hasStasis;
    public bool hasKaboom;

    private float shootWaitTime = 0f;
    private Coroutine corrutinaAtaque;

    private bool AttackPulsado = false;
    public bool isAlive = true;
    public bool canShoot = true;

    public Coroutine BooCoroutine { get => booCoroutine; set => booCoroutine = value; }
    [SerializeField] private float kaboomRadius = 3f;
    [SerializeField] private float kaboomCooldown = 2f;
    private float kaboomTimer = 0f;

    [SerializeField] private ParticleSystem confettiPrefab;
    [SerializeField] private float ConfettiInterval = 5f;

    private Coroutine confettiCoroutine;

    [SerializeField] private Sprite[] bulletSprites;

    public void LoadPlayerStats()
    {
        Debug.Log("1. Entrando en LoadPlayerStats");
        if (GameManager.instance == null)
        {
            return;
        }

        PlayerStats stats = GameManager.instance.GetPlayerStats(playerID);

        if (stats == null)
        {
            return;
        }

        playerSpeed = stats.playerSpeed;
        maxHealth = stats.Health;
        projectileSize = stats.projectileSize;
        shootRange = stats.shootRange;
        shootTime = stats.shootTime;
        currentHealth = maxHealth;
        playerSize = stats.playerSize;

        hasIceRounds = stats.hasIceRounds;
        hasSugarRush = stats.hasSugarRush;
        hasSnailTrail = stats.hasSnailTrail;
        hasTiny = stats.hasTiny;
        hasBoo = stats.hasBoo;
        hasConfetti = stats.hasConfetti;
        hasGambling = stats.hasGambling;
        hasWhereAmI = stats.hasWhereAmI;
        hasDash = stats.hasDash;
        hasBeam = stats.hasBeam;
        hasRubberRounds = stats.hasRubberRounds;
        hasSpreadShot = stats.hasSpreadShot;
        hasPierce = stats.hasPierce;
        hasCloseUpMagic = stats.hasCloseUpMagic;
        hasExplodingRounds = stats.hasExplodingRounds;
        hasHeal = stats.hasHeal;
        hasStasis = stats.hasStasis;
        hasKaboom = stats.hasKaboom;

        skinManager.SetSkin(stats.skinID);
        playerAnimator = skinManager.GetAnimator();

        if (hasTiny)
        {
            stats.ApplyTiny(this);
        }
    }
    public enum Direction
    {
        up, 
        down,
        left, 
        right
    }

    public void RefreshStats()
    {
        PlayerStats stats =
            GameManager.instance.GetPlayerStats(playerID);

        if (stats == null)
            return;

        playerSpeed = stats.playerSpeed;
        maxHealth = stats.Health;
        projectileSize = stats.projectileSize;
        shootRange = stats.shootRange;
        shootTime = stats.shootTime;
        playerSize = stats.playerSize;

        hasIceRounds = stats.hasIceRounds;
        hasSugarRush = stats.hasSugarRush;
        hasSnailTrail = stats.hasSnailTrail;
        hasTiny = stats.hasTiny;
        hasBoo = stats.hasBoo;
        hasConfetti = stats.hasConfetti;
        hasGambling = stats.hasGambling;
        hasWhereAmI = stats.hasWhereAmI;
        hasDash = stats.hasDash;
        hasBeam = stats.hasBeam;
        hasRubberRounds = stats.hasRubberRounds;
        hasSpreadShot = stats.hasSpreadShot;
        hasPierce = stats.hasPierce;
        hasCloseUpMagic = stats.hasCloseUpMagic;
        hasExplodingRounds = stats.hasExplodingRounds;
        hasHeal = stats.hasHeal;
        hasStasis = stats.hasStasis;
        hasKaboom = stats.hasKaboom;
    }

    private void Awake()
    {
        countCheck = 0;
        playerRigidBody = GetComponent<Rigidbody2D>();
        knockback = GetComponent<KnockbackController>();
    }

    private void Update()
    {
        if (playerAnimator != null)
        {
            playerAnimator.SetFloat("Speed", movementInput.magnitude);
        }

        if(hasStasis)
        {
            CheckStasis();
        }

        if (kaboomTimer > 0f)
        {
            kaboomTimer -= Time.deltaTime;
        }

    }

    private void FixedUpdate()
    {
        if (shootWaitTime > 0f)
        {
            shootWaitTime -= Time.fixedDeltaTime;
        }

        if (knockback != null && knockback.IsKnockedBack) return;

        playerRigidBody.linearVelocity = movementInput * playerSpeed * dashMultiplier * sugarRushMultiplier;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        movementInput = isInverted ? -movementInput : movementInput;

        if (movementInput != Vector2.zero)
        {
            Debug.Log("Jugador " + playerID + " recibe movimiento: " + movementInput);
        }
    }

    public void OnAttackUp(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            AttackPulsado = true;

            // Iniciamos la corrutina si no hay una ejecutándose ya
            if (corrutinaAtaque == null)
            {
                corrutinaAtaque = StartCoroutine(ShootBullet(1));
            }
        }

        // Se ejecuta exactamente cuando el jugador suelta la tecla
        if (context.canceled)
        {
            AttackPulsado = false;

            // Detenemos la corrutina de inmediato
            if (corrutinaAtaque != null)
            {
                StopCoroutine(corrutinaAtaque);
                corrutinaAtaque = null;
            }
        }

    }
    public void OnAttackDown(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            AttackPulsado = true;

            // Iniciamos la corrutina si no hay una ejecutándose ya
            if (corrutinaAtaque == null)
            {
                corrutinaAtaque = StartCoroutine(ShootBullet(2));
            }
        }

        // Se ejecuta exactamente cuando el jugador suelta la tecla
        if (context.canceled)
        {
            AttackPulsado = false;

            // Detenemos la corrutina de inmediato
            if (corrutinaAtaque != null)
            {
                StopCoroutine(corrutinaAtaque);
                corrutinaAtaque = null;
            }
        }

    }
    public void OnAttackLeft(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            AttackPulsado = true;

            // Iniciamos la corrutina si no hay una ejecutándose ya
            if (corrutinaAtaque == null)
            {
                corrutinaAtaque = StartCoroutine(ShootBullet(3));
            }
        }

        // Se ejecuta exactamente cuando el jugador suelta la tecla
        if (context.canceled)
        {
            AttackPulsado = false;

            // Detenemos la corrutina de inmediato
            if (corrutinaAtaque != null)
            {
                StopCoroutine(corrutinaAtaque);
                corrutinaAtaque = null;
            }
        }
    }
    public void OnAttackRight(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            AttackPulsado = true;

            // Iniciamos la corrutina si no hay una ejecutándose ya
            if (corrutinaAtaque == null)
            {
                corrutinaAtaque = StartCoroutine(ShootBullet(4));
            }
        }

        // Se ejecuta exactamente cuando el jugador suelta la tecla
        if (context.canceled)
        {
            AttackPulsado = false;

            // Detenemos la corrutina de inmediato
            if (corrutinaAtaque != null)
            {
                StopCoroutine(corrutinaAtaque);
                corrutinaAtaque = null;
            }
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.started && hasDash)
        {
            StartCoroutine(Dash());
        }
    }

    private GameObject InstantiateBullet()
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

        SpriteRenderer bulletRenderer = bullet.GetComponent<SpriteRenderer>();

        if(bulletRenderer != null && bulletSprites != null && playerID >= 0 && playerID <= bulletSprites.Length && bulletSprites[playerID] != null)
        {
            bulletRenderer.sprite = bulletSprites[playerID];
        }

        bullet.transform.localScale *= Mathf.Max(1f, projectileSize);

        BulletController bulletController = bullet.GetComponent<BulletController>();

        bulletController.bulletTimer = shootRange;
        bulletController.playerNumber = playerID;

        if (hasPierce)
        {
            bulletController.isPierce = true;
        }

        shootWaitTime = shootTime;
        return bullet;


    }

    private BulletController GetController(GameObject bullet)
    {
        return bullet.GetComponent<BulletController>();
    }

    public IEnumerator ShootBullet(int direction)
    { 
        while (AttackPulsado)
        {
            if (canShoot && shootWaitTime <= 0f)
            {
                if(hasIceRounds)
                {
                    freeze = true;
                }
                if (hasSpreadShot)
                {
                    SpreadShot(direction);
                }
                else
                {
                    GameObject bullet = InstantiateBullet();

                    BulletController bulletController = GetController(bullet);

                    if (bulletController != null)
                    {
                        bulletController.shooter = this.gameObject;

                        switch (direction)
                        {
                            case 1:
                                bulletController.bulletUp = true;
                                directionCase = Direction.up;
                                countCheck++;
                                break;
                            case 2:
                                bulletController.bulletDown = true;
                                directionCase = Direction.down;
                                countCheck++;
                                break;
                            case 3:
                                bulletController.bulletLeft = true;
                                directionCase = Direction.left;
                                countCheck++;
                                break;
                            case 4:
                                bulletController.bulletRight = true;
                                directionCase = Direction.right;
                                countCheck++;
                                break;
                        }

                        if(hasBoo && countCheck % 5 == 0)
                        {
                            BooCoroutine = StartCoroutine(GetComponent<BooController>().Boo(directionCase));
                        }
                    }
                }
                shootWaitTime = Mathf.Max(0.05f, shootTime);
            }
            yield return null;
        }
    }

    public void TakeDamage(GameObject shooter, Vector2 direction, bool ice, bool closeUpMagic)
    {
        if (!canShoot || !isAlive || isInvulnerable)
        {
            return;
        }

        knockback.ApplyKnockback(direction);

        if (hasWhereAmI)
        {
            WhereAmI();
        }

        if(closeUpMagic)
        {
            currentHealth--;
        }
        currentHealth--;

        currentHealth = Mathf.Max(0, currentHealth);

        if (hasKaboom && kaboomTimer <= 0f)
        {
            kaboomTimer = kaboomCooldown;
            Kaboom();
        }
        if (ice == true)
        {
            iceRoundCoroutine = StartCoroutine(AffectedWithIceRound());
            shooter.GetComponent<PlayerController>().freeze = false;
        }

        if (currentHealth <= 0)
        {
            PlayerDeath(shooter);
        }

    }

    private void PlayerDeath(GameObject shooter)
    {
        PlayerController player = shooter.GetComponent<PlayerController>();

        if (!isAlive)
        {
            return;
        }

        if (player.hasHeal)
        {
            player.ApplyHeal();
        }

        isAlive = false;

        AttackPulsado = false;
        movementInput = Vector2.zero;

        playerRigidBody.linearVelocity = Vector2.zero;
        playerRigidBody.simulated = false;

        skinManager.SetVisible(false);

        enabled = false;

        if (CombatManager.instance != null)
        {
            CombatManager.instance.PlayerDied(playerID);
        }

        CancelStasis();
        StopRoundAbilities();
    }

    public void ResetForNewRound()
    {
        currentHealth = maxHealth;
        isAlive = true;

        AttackPulsado = false;
        corrutinaAtaque = null;
        shootWaitTime = 0f;
        movementInput = Vector2.zero;

        skinManager.SetVisible(true);

        playerRigidBody.simulated = true;
        playerRigidBody.linearVelocity = Vector2.zero;
        playerRigidBody.angularVelocity = 0f;

        enabled = true;
        CancelStasis();
        StopRoundAbilities();
    }

    public void DisableShoot()
    {
        canShoot = false;

        AttackPulsado = false;
        shootWaitTime = 0f;
        movementInput = Vector2.zero;

        if (corrutinaAtaque != null)
        {
            StopCoroutine(corrutinaAtaque);
            corrutinaAtaque = null;
        }
        CancelStasis();
        StopRoundAbilities();
    }

    public void ApplyHeal()
    {
        currentHealth++;
    }

    private Vector2 GetShootDirection(int direction)
    {
        switch (direction)
        {
            case 1:
                return Vector2.up;

            case 2:
                return Vector2.down;

            case 3:
                return Vector2.left;

            case 4:
                return Vector2.right;

            default:
                return Vector2.zero;
        }
    }

    private void SpreadShot(int direction)
    {
        Vector2 shootDirection = GetShootDirection(direction);

        if (shootDirection == Vector2.zero)
        {
            return;
        }

        GameObject bullet1 = InstantiateBullet();
        GameObject bullet2 = InstantiateBullet();
        GameObject bullet3 = InstantiateBullet();

        // Obtener sus controladores
        BulletController controller1 = GetController(bullet1);
        BulletController controller2 = GetController(bullet2);
        BulletController controller3 = GetController(bullet3);

        Vector2 centerDirection = shootDirection;

        Vector2 leftDirection = Quaternion.Euler(0, 0, bulletAngle) * shootDirection;

        Vector2 rightDirection = Quaternion.Euler(0, 0, -bulletAngle) * shootDirection;

        bullet2.transform.rotation = Quaternion.Euler(0, 0, bulletAngle);

        bullet3.transform.rotation = Quaternion.Euler(0, 0, -bulletAngle);

        controller1.useCustomDirection = true;
        controller2.useCustomDirection = true;
        controller3.useCustomDirection = true;

        controller1.customDirection = centerDirection;
        controller2.customDirection = leftDirection;
        controller3.customDirection = rightDirection;

        controller1.shooter = gameObject;
        controller2.shooter = gameObject;
        controller3.shooter = gameObject;

        shootWaitTime = Mathf.Max(0.05f, shootTime);
    }

    private IEnumerator Dash()
    {
        if(hasDash)
        {
            dashMultiplier = 2f;
            yield return new WaitForSeconds(1f);

            dashMultiplier = 1f;
            dashCoroutine = null;
        }
    }

    private IEnumerator SugarRush()
    {
        sugarRushMultiplier = 2.5f;

        yield return new WaitForSeconds(10f);
        
        sugarRushMultiplier = 0.5f;

        yield return new WaitForSeconds(5f);

        sugarRushMultiplier = 1f;

        sugarRushCoroutine = null;
    }

    private IEnumerator AffectedWithIceRound()
    {
        playerSpeed = playerSpeed / 2;

        yield return new WaitForSeconds(2.0f);

        playerSpeed = playerSpeed * 2;
        iceRoundCoroutine = null;
    }

    public IEnumerator AffectedWithBoo()
    {
        isInverted = true;
        yield return new WaitForSeconds(3.0f);
        isInverted = false;

        StopCoroutine(booCoroutine);
        booCoroutine = null;
    }


    private IEnumerator Stasis()
    {
        yield return new WaitForSeconds(stasisWaitTime);

        isInvulnerable = true;

        stasisCoroutine = null;
    }

    private void CheckStasis()
    {
        if(!hasStasis || !canShoot || !isAlive)
        {
            CancelStasis();
            return;
        }

        bool isMoving = movementInput.sqrMagnitude > 0.01f;
        bool isAttacking = AttackPulsado;

        if(isMoving || isAttacking)
        {
            CancelStasis();
        }
        else if(!isInvulnerable && stasisCoroutine == null)
        {
            stasisCoroutine = StartCoroutine(Stasis());
        }
    }

    private void CancelStasis()
    {
        if(stasisCoroutine != null)
        {
            StopCoroutine(stasisCoroutine);
            stasisCoroutine = null;
        }

        isInvulnerable = false;
    }

    public void StartRoundAbilities()
    {
       StopRoundAbilities();

        if (hasSugarRush)
        {
            sugarRushCoroutine = StartCoroutine(SugarRush());
        }

        if (hasConfetti && confettiPrefab != null)
        {
            confettiCoroutine = StartCoroutine(Confetti());
        }
    }

    private void StopRoundAbilities()
    {
        if (dashCoroutine != null)
        {
            StopCoroutine(dashCoroutine);
            dashCoroutine = null;
        }

        if(sugarRushCoroutine != null)
        {
            StopCoroutine(sugarRushCoroutine);
            sugarRushCoroutine = null;
        }

        if (confettiCoroutine != null)
        {
            StopCoroutine(confettiCoroutine);
            confettiCoroutine = null;
        }

        dashMultiplier = 1f;
        sugarRushMultiplier = 1f;
    }


    private void WhereAmI()
    {
        GetComponent<TeleportController>().Teleport();
    }

    private void Kaboom()
    {
        Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(transform.position, kaboomRadius);
        HashSet<PlayerController> playersHit = new HashSet<PlayerController>();

        foreach (Collider2D collider in nearbyObjects)
        {
            PlayerController target = collider.GetComponentInParent<PlayerController>();

            if(target == null || target == this || !isAlive || playersHit.Contains(target))
            {
                continue;
            }

            playersHit.Add(target);

            target.TakeExplosionDamage(gameObject);
        }
    }

    public void TakeExplosionDamage(GameObject attacker)
    {
        if(!canShoot || !isAlive || isInvulnerable)
        {
            return;
        }

        currentHealth--;
        currentHealth = Mathf.Max(currentHealth, 0);

        if(currentHealth < 0)
        {
            PlayerDeath(attacker);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, kaboomRadius);
    }

    private IEnumerator Confetti()
    {
        while(hasConfetti && isAlive && canShoot)
        {
            yield return new WaitForSeconds(ConfettiInterval);

            if(!hasConfetti || !isAlive || !canShoot)
            {
                break;
            }

            ParticleSystem particles = Instantiate(confettiPrefab, transform.position, Quaternion.identity);

            particles.Play();

            Destroy(particles.gameObject, particles.main.duration + particles.main.startLifetime.constantMax + 0.5f);

            confettiCoroutine = null;
        }
    }

}

