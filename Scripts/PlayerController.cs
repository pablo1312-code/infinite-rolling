using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private bool isGrounded = false;

    private float verticalSpeed = 0;

    private float horizontalSpeed = 0;
    private Animator animator;

   private InputSystemActions playerActions;

    private void Awake()
    {
        playerActions = new InputSystemActions();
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
        playerActions.Player.Jump.ReadValue<bool>();
    }
}
