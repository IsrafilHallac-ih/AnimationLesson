using UnityEngine;
using UnityEngine.InputSystem;

public class BananaController : MonoBehaviour
{
    InputSystem_Actions ýnputActions;
    CharacterController characterController;
    Animator animator;
    [SerializeField] float walkSpeed = 1.5f;
    [SerializeField] float runSpeed = 3f;
    float currentSpeed;
    Vector2 moveInput;
    Vector3 movementDirection;

    bool isRunning;
    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        ýnputActions = new InputSystem_Actions();
        animator = GetComponentInChildren<Animator>();
        ýnputActions.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        ýnputActions.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        ýnputActions.Player.Sprint.performed += ctx =>
        {
            currentSpeed = runSpeed;
            isRunning = true;
        };
        ýnputActions.Player.Sprint.canceled += ctx =>
        {
            currentSpeed = walkSpeed;
            isRunning = false;
        };

    }
    private void Start()
    {
        currentSpeed = walkSpeed;
    }
    private void OnEnable()
    {
        ýnputActions.Enable();
    }
    private void OnDisable()
    {
        ýnputActions.Disable();
    }
    private void Update()
    {
        movementDirection = new Vector3(moveInput.x, 0, moveInput.y);
        if (movementDirection.magnitude>0)
        {
            characterController.Move(movementDirection * currentSpeed * Time.deltaTime);
        }
        CheckAnimation();
    }
    void CheckAnimation()
    {
        float xVelocity = Vector3.Dot(movementDirection.normalized, transform.right);
        float zVelocity = Vector3.Dot(movementDirection.normalized, transform.forward);

        animator.SetFloat("xVelocity", xVelocity,0.1f,Time.deltaTime);
        animator.SetFloat("zVelocity", zVelocity,0.1f,Time.deltaTime);

        bool playerRunAnim = isRunning && movementDirection.magnitude > 0;
        animator.SetBool("isRunning", playerRunAnim);
    }
   
}
