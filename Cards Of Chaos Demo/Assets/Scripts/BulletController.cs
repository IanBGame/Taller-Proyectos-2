using UnityEngine;


public class BulletController : MonoBehaviour
{
    public float bulletSpeed;
    public float bulletTimer;
    public GameObject shooter;

    public int playerNumber;
    private float closeUpMagicTimer;

    public bool bulletUp;
    public bool bulletDown;
    public bool bulletLeft;
    public bool bulletRight;

    public bool isIceBullet = false;
    public bool isPierce = false;
    public bool isExplodingRounds = false;
    private bool closeUpMagicBool = false;

    public bool useCustomDirection = false;
    public Vector2 customDirection;

    public int maxBounces = 3;
    private Vector2 moveDirection;

    void Start()
    {
        moveDirection = GetCurrentDirection();
        if (shooter != null)
        {
            PlayerController pc = shooter.GetComponent<PlayerController>();

            closeUpMagicTimer = pc.shootRange - 0.2f;
            if (pc != null)
            {
                if (pc.freeze)
                {
                    isIceBullet = true;
                }

                if (pc.hasExplodingRounds)
                {
                    isExplodingRounds = true;
                }
            }
        }

        if(shooter.GetComponent<PlayerController>().hasCloseUpMagic)
        {
            closeUpMagicBool = true;
        }
    }

    void Update()
    {
        Vector3 prevPos = transform.position;

        if (useCustomDirection)
        {
            transform.position += (Vector3)(customDirection.normalized * bulletSpeed * Time.deltaTime);
        }
        else
        {
            if (bulletUp)
            {
                this.transform.Translate(this.bulletSpeed * Time.deltaTime * Vector3.up);
            }
            else if (bulletDown)
            {
                this.transform.Translate(this.bulletSpeed * Time.deltaTime * Vector3.down);
            }
            else if (bulletLeft)
            {
                this.transform.Translate(this.bulletSpeed * Time.deltaTime * Vector3.left);
            }
            else if (bulletRight)
            {
                this.transform.Translate(this.bulletSpeed * Time.deltaTime * Vector3.right);
            }
        }

        Vector2 delta = (Vector2)(transform.position - prevPos);
        if (delta.sqrMagnitude > 0.00001f)
        {
            moveDirection = delta.normalized;
        }

        bulletTimer -= Time.deltaTime;

        if(closeUpMagicBool)
        {
            if (bulletTimer <= closeUpMagicTimer)
            {
                closeUpMagicBool = false;
            }
        }
        
        if (bulletTimer <= 0)
        {
            if (isExplodingRounds)
            {
                bulletSpeed = 0f;
                useCustomDirection = false;
                bulletUp = false;
                bulletDown = false;
                bulletLeft = false;
                bulletRight = false;

                Collider2D col = GetComponent<Collider2D>();
                if (col != null)
                {
                    col.isTrigger = true;
                }

                StartCoroutine(ExpandAndExplode(0.85f, 0.5f));
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<BulletController>() != null) return;

        PlayerController target = other.GetComponentInParent<PlayerController>();

        if (target == null)
        {
            PlayerController shooterController = shooter != null ? shooter.GetComponent<PlayerController>() : null;

            if (shooterController != null && shooterController.hasRubberRounds && maxBounces > 0)
            {
                maxBounces--;

                Vector2 currentDir = GetCurrentDirection();
                float randomAngle = Random.Range(-60f, 60f);
                customDirection = (Quaternion.Euler(0, 0, randomAngle) * (-currentDir)).normalized;
                useCustomDirection = true;
                moveDirection = customDirection;
                transform.position += (Vector3)(customDirection * 0.1f);
            }
            else
            {
                Destroy(gameObject);
            }
            return;
        }

        if (target.playerID == playerNumber)
        {
            return;
        }

        KnockbackController targetKnockback = target.GetComponent<KnockbackController>();
        if (targetKnockback != null)
        {
            targetKnockback.ApplyKnockback(moveDirection);
        }

        if (shooter != null)
        {
            target.TakeDamage(shooter, moveDirection, isIceBullet, closeUpMagicBool);
        }

        if (!isPierce)
        {
            Destroy(gameObject);
        }
    }

    private Vector2 GetCurrentDirection()
    {
        if (useCustomDirection) return customDirection.normalized;
        if (bulletUp) return Vector2.up;
        if (bulletDown) return Vector2.down;
        if (bulletLeft) return Vector2.left;
        if (bulletRight) return Vector2.right;
        return Vector2.right;
    }

    private System.Collections.IEnumerator ExpandAndExplode(float expandDuration, float delayAfterExpand)
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = new Vector3(2.5f, 2.5f, 1f);
        float elapsed = 0f;

        while (elapsed < expandDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / expandDuration);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }

        transform.localScale = targetScale;

        if (delayAfterExpand > 0f)
        {
            yield return new WaitForSeconds(delayAfterExpand);
        }

        Destroy(gameObject);
    }
}
