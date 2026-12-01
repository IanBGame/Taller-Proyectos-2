using System.Collections;
using UnityEngine;

public class KnockbackController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D player;
    [SerializeField] private float knockbackForce = 12f;
    [SerializeField] private float stunDuration = 0.15f;

    public bool IsKnockedBack { get; private set; }

    private void Awake()
    {
        if (player == null)
        {
            player = GetComponent<Rigidbody2D>();
        }
    }

    public void ApplyKnockback(Vector2 bulletDirection)
    {
        if (player == null || IsKnockedBack) return;

        StartCoroutine(KnockbackRoutine(bulletDirection.normalized));
    }

    private IEnumerator KnockbackRoutine(Vector2 direction)
    {
        IsKnockedBack = true;

        player.linearVelocity = direction * knockbackForce;

        yield return new WaitForSeconds(stunDuration);

        player.linearVelocity = Vector2.zero;
        IsKnockedBack = false;
    }
}
