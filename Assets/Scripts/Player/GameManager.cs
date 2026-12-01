using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerMovement movement;
    public Sliding sliding;
    public PlayerKnockback knockback;

    public static GameManager instance;

    private void Awake()
    {
        if (instance != null && instance != this) Destroy(this);
        else instance = this;
    }
}
