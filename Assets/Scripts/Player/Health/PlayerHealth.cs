using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int currentHealth;
    [SerializeField] private int maxHealth;

    [Header("Health Flash")]
    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private float flashTime;
    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int _damage)
    {
        currentHealth -= _damage;
        Debug.Log("Playing Taking Damage");

        playerSprite.color = Color.red;
        Invoke(nameof(ResetPlayerSpriteColor), flashTime);

        if (currentHealth <= 0) Die();
    }

    private void ResetPlayerSpriteColor() => playerSprite.color = Color.white;

    private void Die()
    {
        Debug.Log("Player's dead :(");
    }
}
