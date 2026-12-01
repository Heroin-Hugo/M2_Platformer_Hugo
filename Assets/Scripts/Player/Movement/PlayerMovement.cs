using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public enum MovementState
    {
        IDLE, WALKING, AIR, SLIDING
    }
    public MovementState movementState;

    [Header("Stats")]
    [SerializeField] private float baseMoveSpeed = 5f;
    [SerializeField] private float airMoveSpeed = 5f;
    [Space]
    [SerializeField] private float jumpForce = 15f;


    [Header("References")]
    public Rigidbody2D rb; //gets referenced in multiple things
    [SerializeField] private Transform playerSprite; 
    [SerializeField] private BoxCollider2D collider;


    [Header("Double Jumping")]
    [SerializeField] private int extraJumps;
    private int extraJumpsLeft;



    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckPos;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private bool isGrounded;
    [Space]
    [SerializeField] private LayerMask layers;

    [Header("Juice")]
    [SerializeField] private GameObject jumpParticle;
    private float currentMoveSpeed;


    //read variables
    [HideInInspector] public float moveInput;

    private void Start()
    {
        currentMoveSpeed = baseMoveSpeed;
        extraJumpsLeft = extraJumps;
    }

    private void Update()
    {
        MovePlayer();
        GroundCheck();
        ScalePlayer();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if(isGrounded) Jump();
            else if(extraJumpsLeft > 0) Jump();
        }
    }

    private void MovePlayer()
    {
        if (movementState == MovementState.SLIDING) return; //don't allow player movement while sliding


        moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * currentMoveSpeed, rb.linearVelocity.y);

        if (moveInput != 0) movementState = MovementState.WALKING;
        else movementState = MovementState.IDLE;

    }

    private void ScalePlayer()
    {
        if(movementState == MovementState.SLIDING)
        {
            playerSprite.localScale = new Vector2(playerSprite.localScale.x, 1.5f);
            collider.size = new Vector2(0.64f, 1f);
        }
        else
        {
            playerSprite.localScale = new Vector2(playerSprite.localScale.x, 2f);
            collider.size = new Vector2(0.64f, 1.5f);
        }

        if (moveInput > 0)
        {
            playerSprite.localScale = new Vector2(2, playerSprite.localScale.y);
            GameManager.instance.sliding.slideParticle.transform.localScale = Vector3.one;
        }
        if (moveInput < 0)
        {
            playerSprite.localScale = new Vector2(-2, playerSprite.localScale.y);
            GameManager.instance.sliding.slideParticle.transform.localScale = -Vector3.one;
        }
    }

    private void GroundCheck()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheckPos.position, groundCheckRadius, layers);

        if (isGrounded)
        {
            currentMoveSpeed = baseMoveSpeed;
            extraJumpsLeft = extraJumps;
        }
        else
        {
            movementState = MovementState.AIR;
            currentMoveSpeed = airMoveSpeed;
        }
    }


    private void Jump()
    {
        GameManager.instance.sliding.EndSlide();
        extraJumpsLeft--;

        if(jumpParticle != null)
        {
            GameObject jumpPart = Instantiate(jumpParticle, groundCheckPos.position, Quaternion.identity);
            Destroy(jumpPart, 2f);
        }

        rb.linearVelocity = Vector2.zero;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

}
