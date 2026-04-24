using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimationController : MonoBehaviour
{
    Animator animator;
    InputSystem_Actions ýnputActions;
    bool isMoving = false;
    bool isRunPressed = false;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        ýnputActions = new InputSystem_Actions();

        ýnputActions.Player.Move.performed += ctx => OnMove(ctx);
        ýnputActions.Player.Move.canceled += ctx => OnMove(ctx);

        ýnputActions.Player.Sprint.performed += ctx => isRunPressed = true;
        ýnputActions.Player.Sprint.canceled += ctx => isRunPressed = false;

    }

    private void OnEnable()
    {
        ýnputActions.Enable();


    }
    private void OnDisable()
    {
        ýnputActions.Disable();
    }
    private void OnMove(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        isMoving = input.y > 0;

    }
    private void Update()
    {
        bool isWalking = isMoving;
        bool isRunning = isMoving && isRunPressed;


        animator.SetBool("isWalking", isWalking);
        animator.SetBool("isRunning", isRunning);
    }
}
