using UnityEngine;
using UnityEngine.InputSystem;

public class FpsMovementScript : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float walkSpeed = 5f;

    [Header("Fall")]
    [SerializeField] private float gravity = -12f;
    [SerializeField] private float jumpForce = 0f;
    [SerializeField] private float fallMultiplier = 4f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private InputActionReference moveAction;

    private CharacterController _characterController;
    public Vector2 _moveInput;
    private bool _isGrounded;
    private float _verticalVelocity;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        moveAction.action.performed += StoreMovementInput;
        moveAction.action.canceled += StoreMovementInput;
    }

    private void OnDisable()
    {
        moveAction.action.performed -= StoreMovementInput;
        moveAction.action.canceled -= StoreMovementInput;
    }

    private void Update()
    {
        _isGrounded = _characterController.isGrounded;
        HandleGravity();
        HandleMovement();
    }

    private void StoreMovementInput(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void HandleMovement()
    {
        var move = cameraTransform.TransformDirection(new Vector3(_moveInput.x, 0, _moveInput.y));
        move.y = 0f;
        move = move.normalized;
        var currentSpeed = walkSpeed;
        var finalMove = move * currentSpeed;
        finalMove.y = _verticalVelocity;

        //Footstep Sound
        //if (finalMove != Vector3.zero) AudioManager.instance.footStepOn();
        //else AudioManager.instance.footStepOff();

        _characterController.Move(finalMove * Time.deltaTime);
    }

    private void HandleGravity()
    {
        if(_isGrounded && _verticalVelocity < 0)
        {
            _verticalVelocity = -2;
        }

        _verticalVelocity += gravity * fallMultiplier * Time.deltaTime;
    }
}
