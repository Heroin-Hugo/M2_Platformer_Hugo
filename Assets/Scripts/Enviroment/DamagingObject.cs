using UnityEngine;

public class DamagingObject : MonoBehaviour
{
    [SerializeField] private int damage;

    [Header("Knockback")]
    [SerializeField] private bool doesKnockback;
    [SerializeField] private Vector2 knockbackAngle = Vector2.one;
    [SerializeField] private float knockbackForce;
    [SerializeField] private float movementDisableTime;

    private const float knockbackXMultiplier = 2.5f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var player = collision.gameObject.GetComponent<PlayerHealth>();
        if(player != null)
        {
            player.TakeDamage(damage);
            if (doesKnockback)
            {
                GameManager.instance.knockback.DealKnockback(knockbackAngle, knockbackForce, movementDisableTime);
            }
        }
    }
}
