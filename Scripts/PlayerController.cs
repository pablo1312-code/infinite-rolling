using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private bool isGrounded = false;

    private float verticalSpeed = 0;

    private float horizontalSpeed = 0;
    private Animator animator;

    private Rigidbody2D rb;

   private InputSystemActions playerActions;

    private void Awake()
    {
        playerActions = new InputSystemActions();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        //ACTIVATE THE INPUT READING 
        playerActions.Enable();
    }

    private void OnDisable()
    {
        Debug.Log("Zhen yi eliminated");
        playerActions.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("isGrounded", true);
        
    }

    // Update is called once per frame
    void Update()
    {
        bool jumpButtonPressed =
        playerActions.Player.Jump.IsPressed();
        Debug.Log("pressed = " + jumpButtonPressed);

        if (jumpButtonPressed)
        {
            rb.linearVelocityY = 5;
        }
    }
}
