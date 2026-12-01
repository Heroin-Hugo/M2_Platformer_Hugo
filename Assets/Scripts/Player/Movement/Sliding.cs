using UnityEngine;

public class Sliding : MonoBehaviour
{
    [SerializeField] private KeyCode slideKey;

    [Header("Sliding Stats")]
    [SerializeField] private float slideSpeed;
    [SerializeField] private float maxSlideTime;
    [SerializeField] private float slideDownwardsForce;

    [Header("References")]
    public ParticleSystem slideParticle; //referenced in playermovement

    //privates
    private float currentSlideTime;
    private bool canSlide = true; //bug fixing;
    private PlayerMovement movementScript;
    private int moveInputInt;

    private void Start()
    {
        movementScript = GameManager.instance.movement;
    }

    private void Update()
    {
        moveInputInt = RoundMoveInput(movementScript.moveInput); //round the movement input so slides always have the same momentum
        CheckSlideInput();
    }

    private void CheckSlideInput()
    {
        if (Input.GetKey(slideKey))
        {
            currentSlideTime += Time.deltaTime; //this is the only way i could find the curret slide time updates every frame

            if (canSlide && currentSlideTime < maxSlideTime && movementScript.movementState == PlayerMovement.MovementState.WALKING)
            {
                Slide();
            }
        }

        if (currentSlideTime >= maxSlideTime)
        {
            EndSlide();
        }


        if (Input.GetKeyUp(slideKey))
        {
            EndSlide();
            canSlide = true;
        }
    }

    private int RoundMoveInput(float _input)
    {
        if (_input < 0) return -1;
        else if (_input > 0) return 1;
        else return 0;
    }


    private void Slide()
    {
        slideParticle.Play();

        movementScript.rb.linearVelocity = new Vector2(slideSpeed * moveInputInt, -slideDownwardsForce);
        movementScript.movementState = PlayerMovement.MovementState.SLIDING;
    }

    public void EndSlide() //public cause referenced in PlayerMovement.cs
    {

        slideParticle.Stop();
        movementScript.movementState = PlayerMovement.MovementState.IDLE;

        canSlide = false;
        currentSlideTime = 0f;

    }
}
